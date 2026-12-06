using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization.Json;

namespace RsvApplication
{
    public partial class ReservationApp : Form
    {
        // Talks to the SQLite database; all saving and loading goes through this
        private readonly ReservationRepository _repo = new ReservationRepository();

        // holds the reservation info while the app is running
        // bindingList notifies the grid when something changes(added,removed,changed)
        private readonly BindingList<Reservation> _reservations =
        new BindingList<Reservation>();
        private int? _selectedId = null;
        // stores the id of the reservation selected in the grid
        // it's null when no reservation is selected
        private int _nextId = 1;
        // nextId gives each new rsv a unique id starting at 1 increasing by 1 each rsv added

        // Prevents the grid selection event from running while its rows are refreshed.
        private bool _refreshingGrid = false;
        // True when reservations changed since the last JSON save
        private bool _unsavedChanges = false;

        // True while the language switch restarts the app, so the warning is skipped then
        private bool _restarting = false;
        public ReservationApp()
        {
            InitializeComponent();
            ConfigureForm();
            LoadFromDatabase(); // fill the list with reservations saved from earlier sessions

            // Show the language the app is running in. We do this BEFORE connecting the
            // event; otherwise setting the index would trigger a restart on startup.
            _language.SelectedIndex = ChangeLanguage.CurrentIndex();

            // Connected in code so we don't touch the Designer file
            _language.SelectedIndexChanged += _language_SelectedIndexChanged;

            FormClosing += ReservationApp_FormClosing; // ask about unsaved changes on close
        }

        private void ConfigureForm()
        {
            _table.Items.Clear();
            // Table Items to dropDownList
            // Table text comes from Strings.resx so it follows the language
            // (the code only uses the position in the list, so this is safe)
            int[] seats = { 2, 2, 2, 4, 4, 4, 4, 6, 6, 6, 8, 8 }; // seats for tables 1-12
            for (int i = 0; i < seats.Length; i++)
            {
                _table.Items.Add(string.Format(Strings.table_item, i + 1, seats[i]));
            }

            _status.Items.Clear();
            // Status Items to dropDownList
            _status.Items.AddRange(new object[]
            {
        "Confirmed",
        "Seated",
        "Completed",
        "Cancelled",
        "No-show"
            });

            _sort.Items.Clear();
            // Sorting Items to dropDownList
            // Sort text comes from Strings.resx so it follows the language
            _sort.Items.Add(Strings.sort_0); // date and time
            _sort.Items.Add(Strings.sort_1); // guest name
            _sort.Items.Add(Strings.sort_2); // table number


            _date.Value = DateTime.Today;
            //set default time to 6pm
            _time.Value = DateTime.Today.AddHours(18);
            filterDatePicker.Value = DateTime.Today;

            _table.SelectedIndex = 0;
            _status.SelectedIndex = 0;
            _sort.SelectedIndex = 0;

            _search.Clear();
            _summary.Text = "Today: 0 reservations - 0 guests";
            _grid.DataSource = _reservations;
        }

        // Runs when staff pick a language. The course approach: save it in the config
        // file, then restart so the whole app (Designer text + Strings) loads in it.
        private void _language_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_language.SelectedIndex < 0)
            { return; }

            // Same language as the one already running: nothing to do
            if (_language.SelectedIndex == ChangeLanguage.CurrentIndex())
            { return; }

            string newCode = ChangeLanguage.Codes[_language.SelectedIndex];
            new ChangeLanguage().UpdateConfig("language", newCode); // save the choice
            _restarting = true;          // don't show the unsaved warning for this restart
            Application.Restart();       // reopen in that language
        }

        private void _add_Click(object sender, EventArgs e)
        {
            //removes the extra spaces before validating the input
            string name = _name.Text.Trim();
            string phone = _phone.Text.Trim();

            if (name == "" || phone == "")
            {
                msgLbl.Text = Strings.msg_name_phone;
                return;
            }

            if (_table.SelectedIndex < 0 || _status.SelectedItem == null)
            {
                msgLbl.Text = Strings.msg_table_status;
                return;
            }
            // combine selected date and time value into a single dateTime value for rsv start time
            DateTime start = _date.Value.Date.Add(_time.Value.TimeOfDay);

            // Don't allow new bookings in the past (not checked on Update, so staff
            // can still mark an earlier booking as Seated or Completed)
            if (start < DateTime.Now)
            {
                msgLbl.Text = Strings.msg_future;
                return;
            }

            if (start.TimeOfDay < TimeSpan.FromHours(11) ||
                start.TimeOfDay > TimeSpan.FromHours(20.5))
            {
                msgLbl.Text = Strings.msg_hours;
                return;
            }
            // cmbBox starts at 0 but table should start at 1 so add 1
            int tableNumber = _table.SelectedIndex + 1;
            int capacity = tableNumber <= 3 ? 2 :
                           tableNumber <= 7 ? 4 :
                           tableNumber <= 10 ? 6 : 8;

            if (_party.Value > capacity)
            // Checking seat limit compared to party size to make sure party can seat
            {
                msgLbl.Text = Strings.msg_seats;
                return;
            }


            // any checks weather theres an existing reservation that overlaps with this table's 90 minute booking time
            bool conflict = _reservations.Any(r =>
                r.TableNumber == tableNumber &&
                (r.Status == "Confirmed" || r.Status == "Seated") &&
                (_status.SelectedItem.ToString() == "Confirmed" ||
                 _status.SelectedItem.ToString() == "Seated") &&
                start < r.Start.AddMinutes(90) &&
                r.Start < start.AddMinutes(90));

            if (conflict)
            {
                msgLbl.Text = Strings.msg_conflict;
                return;
            }

            // creates the rsv and adds it to the list bound to the grid
            //the grid will automatically update to show the new rsv bc grid is bound to list
            Reservation created = new Reservation
            {
                Id = _nextId++,
                GuestName = name,
                Phone = phone,
                Start = start,
                PartySize = (int)_party.Value,
                TableNumber = tableNumber,
                Status = _status.SelectedItem.ToString(),
                Notes = _notes.Text.Trim()
            };

            _reservations.Add(created);  // show it in the app
            _repo.Insert(created);       // save it to the database
            _unsavedChanges = true;      // JSON file is now out of date

            msgLbl.Text = Strings.msg_added;
            RefreshGrid();
        }

        private void _grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_refreshingGrid || _grid.CurrentRow == null)
                return;
            // get the rsv presented by selected row in grid
            if (_grid.CurrentRow == null)
                return;

            Reservation selected =
                _grid.CurrentRow.DataBoundItem as Reservation;

            if (selected == null)
                return;
            // copy the selected rsv's info into the form controls so user can edit it
            // if needed
            _selectedId = selected.Id;
            _name.Text = selected.GuestName;
            _phone.Text = selected.Phone;
            _date.Value = selected.Start.Date;
            _time.Value = DateTime.Today.Add(selected.Start.TimeOfDay);
            _party.Value = selected.PartySize;
            _table.SelectedIndex = selected.TableNumber - 1;
            _status.SelectedItem = selected.Status;
            _notes.Text = selected.Notes;
        }

        private void _update_Click(object sender, EventArgs e)
        {
            // Updating requires a reservation to be selected in the grid.
            if (!_selectedId.HasValue)
            {
                msgLbl.Text = Strings.msg_select_first;
                return;
            }

            string name = _name.Text.Trim();
            string phone = _phone.Text.Trim();

            if (name == "" || phone == "")
            {
                msgLbl.Text = Strings.msg_name_phone;
                return;
            }

            if (_table.SelectedIndex < 0 || _status.SelectedItem == null)
            {
                msgLbl.Text = Strings.msg_table_status;
                return;
            }

            DateTime start = _date.Value.Date.Add(_time.Value.TimeOfDay);

            if (start.TimeOfDay < TimeSpan.FromHours(11) ||
                start.TimeOfDay > TimeSpan.FromHours(20.5))
            {
                msgLbl.Text = Strings.msg_hours;
                return;
            }

            int tableNumber = _table.SelectedIndex + 1;
            int capacity = tableNumber <= 3 ? 2 :
                           tableNumber <= 7 ? 4 :
                           tableNumber <= 10 ? 6 : 8;

            if (_party.Value > capacity)
            {
                msgLbl.Text = Strings.msg_seats;
                return;
            }

            Reservation existing = _reservations.FirstOrDefault(
                r => r.Id == _selectedId.Value);

            if (existing == null)
            {
                msgLbl.Text = Strings.msg_not_found;
                return;
            }

            string status = _status.SelectedItem.ToString();

            // Ignore the selected reservation itself when checking for conflicts.
            bool conflict = _reservations.Any(r =>
                r.Id != existing.Id &&
                r.TableNumber == tableNumber &&
                (r.Status == "Confirmed" || r.Status == "Seated") &&
                (status == "Confirmed" || status == "Seated") &&
                start < r.Start.AddMinutes(90) &&
                r.Start < start.AddMinutes(90));

            if (conflict)
            {
                msgLbl.Text = Strings.msg_conflict;
                return;
            }

            // Change the selected reservation but keep its existing ID.
            existing.GuestName = name;
            existing.Phone = phone;
            existing.Start = start;
            existing.PartySize = (int)_party.Value;
            existing.TableNumber = tableNumber;
            existing.Status = status;
            existing.Notes = _notes.Text.Trim();

            _repo.Update(existing); // save the edited reservation to the database
            _unsavedChanges = true;

            // Refresh because Reservation does not notify the grid about property edits.
            RefreshGrid();
            msgLbl.Text = Strings.msg_updated;
        }

        private void _delete_Click(object sender, EventArgs e)
        {
            if (!_selectedId.HasValue)
            {
                msgLbl.Text = Strings.msg_select_delete;
                return;
            }

            DialogResult answer = MessageBox.Show(
                Strings.dlg_delete_text,
                Strings.dlg_delete_title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            Reservation selected = _reservations.FirstOrDefault(
                r => r.Id == _selectedId.Value);

            if (selected == null)
            {
                msgLbl.Text = Strings.msg_not_found;
                return;
            }

            // Remove it from the BindingList; the grid updates automatically.
            _reservations.Remove(selected);  // remove it from the app's list
            _repo.Delete(selected.Id);       // remove it from the database too 
            _unsavedChanges = true;
            _selectedId = null;

            // Clear the fields after deleting the selected row.
            _name.Clear();
            _phone.Clear();
            _notes.Clear();
            _date.Value = DateTime.Today;
            _time.Value = DateTime.Today.AddHours(18);
            _party.Value = _party.Minimum;

            if (_table.Items.Count > 0) _table.SelectedIndex = 0;
            if (_status.Items.Count > 0) _status.SelectedIndex = 0;

            _grid.ClearSelection();
            RefreshGrid();
            msgLbl.Text = Strings.msg_deleted;
        }

        private void _clear_Click(object sender, EventArgs e)
        {
            // Clear the selected reservation ID so Update won't change a previous row.
            _selectedId = null;

            _name.Clear();
            _phone.Clear();
            _notes.Clear();
            _date.Value = DateTime.Today;
            _time.Value = DateTime.Today.AddHours(18);
            _party.Value = 2;

            if (_table.Items.Count > 0)
                _table.SelectedIndex = 0;

            if (_status.Items.Count > 0)
                _status.SelectedIndex = 0;

            _grid.ClearSelection();
            msgLbl.Text = Strings.msg_cleared;
            RefreshGrid();
        }
        private void RefreshGrid()
        {
            IEnumerable<Reservation> results = _reservations;

            string searchText = _search.Text.Trim();

            if (searchText != "")
            {
                results = results.Where(r =>
                    r.GuestName.IndexOf(
                        searchText,
                        StringComparison.CurrentCultureIgnoreCase) >= 0);
            }

            if (_filterDate.Checked)
            {
                results = results.Where(r =>
                    r.Start.Date == filterDatePicker.Value.Date);
            }

            if (_sort.SelectedItem != null)
            {
                string sortChoice = _sort.SelectedItem.ToString();

                if (sortChoice == Strings.sort_1) // guest name
                    results = results.OrderBy(r => r.GuestName);
                else if (sortChoice == Strings.sort_2) // table number
                    results = results.OrderBy(r => r.TableNumber)
                                     .ThenBy(r => r.Start);
                else
                    results = results.OrderBy(r => r.Start);
            }

            // Bind a filtered copy so the original reservation list stays intact.
            _refreshingGrid = true;
            _selectedId = null;
            _grid.DataSource = new BindingList<Reservation>(results.ToList());
            _grid.ClearSelection();
            _refreshingGrid = false;

            DateTime summaryDate = _filterDate.Checked
                ? filterDatePicker.Value.Date
                : DateTime.Today;

            List<Reservation> dayReservations = _reservations
                .Where(r => r.Start.Date == summaryDate &&
                            r.Status != "Cancelled" &&
                            r.Status != "No-show")
                .ToList();

            // Day and month names follow the language (the culture was set in Program.Main)
            _summary.Text = string.Format(Strings.summary,
                summaryDate.ToString("dddd, MMMM d"),
                dayReservations.Count,
                dayReservations.Sum(r => r.PartySize));
        }

        private void _search_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void _filterDate_CheckedChanged(object sender, EventArgs e)
        {
            RefreshGrid();

        }

        private void filterDatePicker_ValueChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void _sort_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }
        private string CsvValue(string value)
        {
            // Quoting each value keeps commas and quotes inside a field from breaking the CSV columns.
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }
        private void csvButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "reservations.csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                StringBuilder csv = new StringBuilder();
                csv.AppendLine("ID,Guest Name,Phone,Date,Time,Party Size,Table,Status,Notes");

                foreach (Reservation r in _reservations)
                {
                    csv.AppendLine(
                        r.Id + "," +
                        CsvValue(r.GuestName) + "," +
                        CsvValue(r.Phone) + "," +
                        r.Start.ToString("yyyy-MM-dd") + "," +
                        r.Start.ToString("h:mm tt") + "," +
                        r.PartySize + "," +
                        r.TableNumber + "," +
                        CsvValue(r.Status) + "," +
                        CsvValue(r.Notes));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(), Encoding.UTF8);
                msgLbl.Text = Strings.msg_csv_done;
            }
        }

        private void jsonButton_Click(object sender, EventArgs e)
        {
            DialogResult choice = MessageBox.Show(
    Strings.dlg_json_text,
    Strings.dlg_json_title,
    MessageBoxButtons.YesNoCancel,
    MessageBoxIcon.Question);

            if (choice == DialogResult.Yes)
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Filter = "JSON files (*.json)|*.json";

                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        DialogResult replace = MessageBox.Show(
                            Strings.dlg_replace_text,
                            Strings.dlg_replace_title,
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (replace == DialogResult.Yes)
                        {
                            try
                            {
                                DataContractJsonSerializer serializer =
                                    new DataContractJsonSerializer(typeof(List<Reservation>));

                                List<Reservation> loaded;

                                using (FileStream stream = File.OpenRead(dialog.FileName))
                                {
                                    loaded = serializer.ReadObject(stream) as List<Reservation>;
                                }

                                if (loaded != null)
                                {
                                    _reservations.Clear();

                                    foreach (Reservation reservation in loaded)
                                        _reservations.Add(reservation);

                                    _nextId = _reservations.Count == 0
                                        ? 1
                                        : _reservations.Max(r => r.Id) + 1;

                                    // Make the database match the loaded file so the data survives a restart
                                    _repo.ReplaceAll(_reservations.ToList());
                                    _unsavedChanges = false; // the app now matches the file that was just loaded

                                    RefreshGrid();
                                    msgLbl.Text = Strings.msg_loaded;
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(string.Format(Strings.err_load_file, ex.Message));
                            }
                        }
                    }
                }
            }
            else if (choice == DialogResult.No)
            {
                SaveToJsonFile(); // shared save routine; also clears the unsaved-changes flag
            }
        }
        // Loads saved reservations from the database when the app opens
        private void LoadFromDatabase()
        {
            try
            {
                foreach (Reservation r in _repo.LoadAll())
                    _reservations.Add(r);

                // Continue numbering after the highest saved ID so new IDs never repeat
                _nextId = _reservations.Count == 0 ? 1 : _reservations.Max(r => r.Id) + 1;
                RefreshGrid(); // update the list and the daily summary
            }
            catch (Exception ex)
            {
                // Show the problem instead of crashing if the database can't be read
                MessageBox.Show(string.Format(Strings.err_load_db, ex.Message));
            }
        }
        // Saves all reservations to a JSON file chosen by the user.
        // Returns true only if the file was actually written.
        private bool SaveToJsonFile()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "JSON files (*.json)|*.json";
                dialog.FileName = "reservations.json";

                // User closed the dialog without choosing a file
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return false;

                try
                {
                    DataContractJsonSerializer serializer =
                        new DataContractJsonSerializer(typeof(List<Reservation>));

                    using (FileStream stream = File.Create(dialog.FileName))
                    {
                        serializer.WriteObject(stream, _reservations.ToList());
                    }

                    msgLbl.Text = Strings.msg_saved;
                    _unsavedChanges = false; // everything is now saved
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format(Strings.err_save_file, ex.Message));
                    return false;
                }
            }
        }

        // Runs every time the window is about to close
        private void ReservationApp_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Nothing to warn about, or the app is only restarting for a language change
            if (!_unsavedChanges || _restarting)
                return;

            DialogResult answer = MessageBox.Show(
                Strings.dlg_unsaved_text,
                Strings.dlg_unsaved_title,
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel)
            {
                e.Cancel = true; // stay open
            }
            else if (answer == DialogResult.Yes)
            {
                // Try to save; if the user cancels the save dialog or it fails, stay open
                if (!SaveToJsonFile())
                    e.Cancel = true;
            }
            // No = close without saving (the data is still in the database)
        }

    }
}