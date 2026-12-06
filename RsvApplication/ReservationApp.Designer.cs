namespace RsvApplication
{
    partial class ReservationApp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservationApp));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this._name = new System.Windows.Forms.TextBox();
            this._phone = new System.Windows.Forms.TextBox();
            this._notes = new System.Windows.Forms.TextBox();
            this.rsvLbl = new System.Windows.Forms.Label();
            this.underTitle = new System.Windows.Forms.Label();
            this.guestlbl = new System.Windows.Forms.Label();
            this.phoneLbl = new System.Windows.Forms.Label();
            this.rsvDateLbl = new System.Windows.Forms.Label();
            this.Timelbl = new System.Windows.Forms.Label();
            this.partySizeLbl = new System.Windows.Forms.Label();
            this.tblLbl = new System.Windows.Forms.Label();
            this.statusLbl = new System.Windows.Forms.Label();
            this.notesLbl = new System.Windows.Forms.Label();
            this._date = new System.Windows.Forms.DateTimePicker();
            this._time = new System.Windows.Forms.DateTimePicker();
            this._party = new System.Windows.Forms.NumericUpDown();
            this._table = new System.Windows.Forms.ComboBox();
            this._status = new System.Windows.Forms.ComboBox();
            this._add = new System.Windows.Forms.Button();
            this.msgLbl = new System.Windows.Forms.Label();
            this._update = new System.Windows.Forms.Button();
            this._clear = new System.Windows.Forms.Button();
            this._delete = new System.Windows.Forms.Button();
            this.findLbl = new System.Windows.Forms.Label();
            this._search = new System.Windows.Forms.TextBox();
            this._filterDate = new System.Windows.Forms.CheckBox();
            this.filterDatePicker = new System.Windows.Forms.DateTimePicker();
            this.sortLbl = new System.Windows.Forms.Label();
            this._sort = new System.Windows.Forms.ComboBox();
            this.jsonButton = new System.Windows.Forms.Button();
            this.csvButton = new System.Windows.Forms.Button();
            this._summary = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            this.idColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GuestColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhoneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GuestsColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TableColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NotesColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.langLbl = new System.Windows.Forms.Label();
            this._language = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this._party)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // _name
            // 
            resources.ApplyResources(this._name, "_name");
            this._name.Name = "_name";
            // 
            // _phone
            // 
            resources.ApplyResources(this._phone, "_phone");
            this._phone.Name = "_phone";
            // 
            // _notes
            // 
            resources.ApplyResources(this._notes, "_notes");
            this._notes.Name = "_notes";
            // 
            // rsvLbl
            // 
            resources.ApplyResources(this.rsvLbl, "rsvLbl");
            this.rsvLbl.ForeColor = System.Drawing.Color.DarkBlue;
            this.rsvLbl.Name = "rsvLbl";
            // 
            // underTitle
            // 
            resources.ApplyResources(this.underTitle, "underTitle");
            this.underTitle.ForeColor = System.Drawing.Color.Gray;
            this.underTitle.Name = "underTitle";
            // 
            // guestlbl
            // 
            resources.ApplyResources(this.guestlbl, "guestlbl");
            this.guestlbl.BackColor = System.Drawing.SystemColors.Control;
            this.guestlbl.ForeColor = System.Drawing.Color.Gray;
            this.guestlbl.Name = "guestlbl";
            // 
            // phoneLbl
            // 
            resources.ApplyResources(this.phoneLbl, "phoneLbl");
            this.phoneLbl.BackColor = System.Drawing.SystemColors.Control;
            this.phoneLbl.ForeColor = System.Drawing.Color.Gray;
            this.phoneLbl.Name = "phoneLbl";
            // 
            // rsvDateLbl
            // 
            resources.ApplyResources(this.rsvDateLbl, "rsvDateLbl");
            this.rsvDateLbl.BackColor = System.Drawing.SystemColors.Control;
            this.rsvDateLbl.ForeColor = System.Drawing.Color.Gray;
            this.rsvDateLbl.Name = "rsvDateLbl";
            // 
            // Timelbl
            // 
            resources.ApplyResources(this.Timelbl, "Timelbl");
            this.Timelbl.BackColor = System.Drawing.SystemColors.Control;
            this.Timelbl.ForeColor = System.Drawing.Color.Gray;
            this.Timelbl.Name = "Timelbl";
            // 
            // partySizeLbl
            // 
            resources.ApplyResources(this.partySizeLbl, "partySizeLbl");
            this.partySizeLbl.BackColor = System.Drawing.SystemColors.Control;
            this.partySizeLbl.ForeColor = System.Drawing.Color.Gray;
            this.partySizeLbl.Name = "partySizeLbl";
            // 
            // tblLbl
            // 
            resources.ApplyResources(this.tblLbl, "tblLbl");
            this.tblLbl.BackColor = System.Drawing.SystemColors.Control;
            this.tblLbl.ForeColor = System.Drawing.Color.Gray;
            this.tblLbl.Name = "tblLbl";
            // 
            // statusLbl
            // 
            resources.ApplyResources(this.statusLbl, "statusLbl");
            this.statusLbl.BackColor = System.Drawing.SystemColors.Control;
            this.statusLbl.ForeColor = System.Drawing.Color.Gray;
            this.statusLbl.Name = "statusLbl";
            // 
            // notesLbl
            // 
            resources.ApplyResources(this.notesLbl, "notesLbl");
            this.notesLbl.BackColor = System.Drawing.SystemColors.Control;
            this.notesLbl.ForeColor = System.Drawing.Color.Gray;
            this.notesLbl.Name = "notesLbl";
            // 
            // _date
            // 
            resources.ApplyResources(this._date, "_date");
            this._date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._date.Name = "_date";
            // 
            // _time
            // 
            resources.ApplyResources(this._time, "_time");
            this._time.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._time.Name = "_time";
            this._time.ShowUpDown = true;
            // 
            // _party
            // 
            resources.ApplyResources(this._party, "_party");
            this._party.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this._party.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._party.Name = "_party";
            this._party.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // _table
            // 
            this._table.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this._table, "_table");
            this._table.FormattingEnabled = true;
            this._table.Name = "_table";
            // 
            // _status
            // 
            this._status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this._status, "_status");
            this._status.FormattingEnabled = true;
            this._status.Name = "_status";
            // 
            // _add
            // 
            this._add.BackColor = System.Drawing.Color.LimeGreen;
            resources.ApplyResources(this._add, "_add");
            this._add.ForeColor = System.Drawing.Color.White;
            this._add.Name = "_add";
            this._add.UseVisualStyleBackColor = false;
            this._add.Click += new System.EventHandler(this._add_Click);
            // 
            // msgLbl
            // 
            resources.ApplyResources(this.msgLbl, "msgLbl");
            this.msgLbl.ForeColor = System.Drawing.Color.Gray;
            this.msgLbl.Name = "msgLbl";
            // 
            // _update
            // 
            resources.ApplyResources(this._update, "_update");
            this._update.Name = "_update";
            this._update.UseVisualStyleBackColor = true;
            this._update.Click += new System.EventHandler(this._update_Click);
            // 
            // _clear
            // 
            resources.ApplyResources(this._clear, "_clear");
            this._clear.Name = "_clear";
            this._clear.UseVisualStyleBackColor = true;
            this._clear.Click += new System.EventHandler(this._clear_Click);
            // 
            // _delete
            // 
            resources.ApplyResources(this._delete, "_delete");
            this._delete.Name = "_delete";
            this._delete.UseVisualStyleBackColor = true;
            this._delete.Click += new System.EventHandler(this._delete_Click);
            // 
            // findLbl
            // 
            resources.ApplyResources(this.findLbl, "findLbl");
            this.findLbl.Name = "findLbl";
            // 
            // _search
            // 
            resources.ApplyResources(this._search, "_search");
            this._search.Name = "_search";
            this._search.TextChanged += new System.EventHandler(this._search_TextChanged);
            // 
            // _filterDate
            // 
            resources.ApplyResources(this._filterDate, "_filterDate");
            this._filterDate.Name = "_filterDate";
            this._filterDate.UseVisualStyleBackColor = true;
            this._filterDate.CheckedChanged += new System.EventHandler(this._filterDate_CheckedChanged);
            // 
            // filterDatePicker
            // 
            resources.ApplyResources(this.filterDatePicker, "filterDatePicker");
            this.filterDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.filterDatePicker.Name = "filterDatePicker";
            this.filterDatePicker.ValueChanged += new System.EventHandler(this.filterDatePicker_ValueChanged);
            // 
            // sortLbl
            // 
            resources.ApplyResources(this.sortLbl, "sortLbl");
            this.sortLbl.Name = "sortLbl";
            // 
            // _sort
            // 
            this._sort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this._sort, "_sort");
            this._sort.FormattingEnabled = true;
            this._sort.Name = "_sort";
            this._sort.SelectedIndexChanged += new System.EventHandler(this._sort_SelectedIndexChanged);
            // 
            // jsonButton
            // 
            resources.ApplyResources(this.jsonButton, "jsonButton");
            this.jsonButton.Name = "jsonButton";
            this.jsonButton.UseVisualStyleBackColor = true;
            this.jsonButton.Click += new System.EventHandler(this.jsonButton_Click);
            // 
            // csvButton
            // 
            resources.ApplyResources(this.csvButton, "csvButton");
            this.csvButton.Name = "csvButton";
            this.csvButton.UseVisualStyleBackColor = true;
            this.csvButton.Click += new System.EventHandler(this.csvButton_Click);
            // 
            // _summary
            // 
            resources.ApplyResources(this._summary, "_summary");
            this._summary.ForeColor = System.Drawing.Color.DarkBlue;
            this._summary.Name = "_summary";
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idColumn,
            this.GuestColumn,
            this.PhoneColumn,
            this.DateColumn,
            this.TimeColumn,
            this.GuestsColumn,
            this.TableColumn,
            this.StatusColumn,
            this.NotesColumn});
            resources.ApplyResources(this._grid, "_grid");
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.SelectionChanged += new System.EventHandler(this._grid_SelectionChanged);
            // 
            // idColumn
            // 
            this.idColumn.DataPropertyName = "Id";
            resources.ApplyResources(this.idColumn, "idColumn");
            this.idColumn.Name = "idColumn";
            this.idColumn.ReadOnly = true;
            // 
            // GuestColumn
            // 
            this.GuestColumn.DataPropertyName = "GuestName";
            resources.ApplyResources(this.GuestColumn, "GuestColumn");
            this.GuestColumn.Name = "GuestColumn";
            this.GuestColumn.ReadOnly = true;
            // 
            // PhoneColumn
            // 
            this.PhoneColumn.DataPropertyName = "Phone";
            resources.ApplyResources(this.PhoneColumn, "PhoneColumn");
            this.PhoneColumn.Name = "PhoneColumn";
            this.PhoneColumn.ReadOnly = true;
            // 
            // DateColumn
            // 
            this.DateColumn.DataPropertyName = "Start";
            dataGridViewCellStyle5.Format = "ddd, MMM d";
            this.DateColumn.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.DateColumn, "DateColumn");
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            // 
            // TimeColumn
            // 
            this.TimeColumn.DataPropertyName = "Start";
            dataGridViewCellStyle6.Format = "h:mm tt";
            this.TimeColumn.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.TimeColumn, "TimeColumn");
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            // 
            // GuestsColumn
            // 
            this.GuestsColumn.DataPropertyName = "PartySize";
            resources.ApplyResources(this.GuestsColumn, "GuestsColumn");
            this.GuestsColumn.Name = "GuestsColumn";
            this.GuestsColumn.ReadOnly = true;
            // 
            // TableColumn
            // 
            this.TableColumn.DataPropertyName = "TableNumber";
            resources.ApplyResources(this.TableColumn, "TableColumn");
            this.TableColumn.Name = "TableColumn";
            this.TableColumn.ReadOnly = true;
            // 
            // StatusColumn
            // 
            this.StatusColumn.DataPropertyName = "Status";
            resources.ApplyResources(this.StatusColumn, "StatusColumn");
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            // 
            // NotesColumn
            // 
            this.NotesColumn.DataPropertyName = "Notes";
            resources.ApplyResources(this.NotesColumn, "NotesColumn");
            this.NotesColumn.Name = "NotesColumn";
            this.NotesColumn.ReadOnly = true;
            // 
            // langLbl
            // 
            resources.ApplyResources(this.langLbl, "langLbl");
            this.langLbl.ForeColor = System.Drawing.Color.Gray;
            this.langLbl.Name = "langLbl";
            // 
            // _language
            // 
            this._language.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this._language, "_language");
            this._language.FormattingEnabled = true;
            this._language.Items.AddRange(new object[] {
            resources.GetString("_language.Items"),
            resources.GetString("_language.Items1"),
            resources.GetString("_language.Items2")});
            this._language.Name = "_language";
            // 
            // ReservationApp
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._language);
            this.Controls.Add(this.langLbl);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._summary);
            this.Controls.Add(this.csvButton);
            this.Controls.Add(this.jsonButton);
            this.Controls.Add(this._sort);
            this.Controls.Add(this.sortLbl);
            this.Controls.Add(this.filterDatePicker);
            this.Controls.Add(this._filterDate);
            this.Controls.Add(this._search);
            this.Controls.Add(this.findLbl);
            this.Controls.Add(this._delete);
            this.Controls.Add(this._clear);
            this.Controls.Add(this._update);
            this.Controls.Add(this.msgLbl);
            this.Controls.Add(this._add);
            this.Controls.Add(this._status);
            this.Controls.Add(this._table);
            this.Controls.Add(this._party);
            this.Controls.Add(this._time);
            this.Controls.Add(this._date);
            this.Controls.Add(this.notesLbl);
            this.Controls.Add(this.statusLbl);
            this.Controls.Add(this.tblLbl);
            this.Controls.Add(this.partySizeLbl);
            this.Controls.Add(this.Timelbl);
            this.Controls.Add(this.rsvDateLbl);
            this.Controls.Add(this.phoneLbl);
            this.Controls.Add(this.guestlbl);
            this.Controls.Add(this.underTitle);
            this.Controls.Add(this.rsvLbl);
            this.Controls.Add(this._notes);
            this.Controls.Add(this._phone);
            this.Controls.Add(this._name);
            this.Name = "ReservationApp";
            ((System.ComponentModel.ISupportInitialize)(this._party)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox _name;
        private System.Windows.Forms.TextBox _phone;
        private System.Windows.Forms.TextBox _notes;
        private System.Windows.Forms.Label rsvLbl;
        private System.Windows.Forms.Label underTitle;
        private System.Windows.Forms.Label guestlbl;
        private System.Windows.Forms.Label phoneLbl;
        private System.Windows.Forms.Label rsvDateLbl;
        private System.Windows.Forms.Label Timelbl;
        private System.Windows.Forms.Label partySizeLbl;
        private System.Windows.Forms.Label tblLbl;
        private System.Windows.Forms.Label statusLbl;
        private System.Windows.Forms.Label notesLbl;
        private System.Windows.Forms.DateTimePicker _date;
        private System.Windows.Forms.DateTimePicker _time;
        private System.Windows.Forms.NumericUpDown _party;
        private System.Windows.Forms.ComboBox _table;
        private System.Windows.Forms.ComboBox _status;
        private System.Windows.Forms.Button _add;
        private System.Windows.Forms.Label msgLbl;
        private System.Windows.Forms.Button _update;
        private System.Windows.Forms.Button _clear;
        private System.Windows.Forms.Button _delete;
        private System.Windows.Forms.Label findLbl;
        private System.Windows.Forms.TextBox _search;
        private System.Windows.Forms.CheckBox _filterDate;
        private System.Windows.Forms.DateTimePicker filterDatePicker;
        private System.Windows.Forms.Label sortLbl;
        private System.Windows.Forms.ComboBox _sort;
        private System.Windows.Forms.Button jsonButton;
        private System.Windows.Forms.Button csvButton;
        private System.Windows.Forms.Label _summary;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn idColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GuestColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhoneColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GuestsColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TableColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn NotesColumn;
        private System.Windows.Forms.Label langLbl;
        private System.Windows.Forms.ComboBox _language;
    }
}

