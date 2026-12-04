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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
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
            ((System.ComponentModel.ISupportInitialize)(this._party)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // _name
            // 
            this._name.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._name.Location = new System.Drawing.Point(24, 119);
            this._name.Name = "_name";
            this._name.Size = new System.Drawing.Size(270, 25);
            this._name.TabIndex = 0;
            // 
            // _phone
            // 
            this._phone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._phone.Location = new System.Drawing.Point(322, 119);
            this._phone.Name = "_phone";
            this._phone.Size = new System.Drawing.Size(270, 25);
            this._phone.TabIndex = 1;
            // 
            // _notes
            // 
            this._notes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._notes.Location = new System.Drawing.Point(918, 189);
            this._notes.Name = "_notes";
            this._notes.Size = new System.Drawing.Size(270, 25);
            this._notes.TabIndex = 3;
            // 
            // rsvLbl
            // 
            this.rsvLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rsvLbl.ForeColor = System.Drawing.Color.DarkBlue;
            this.rsvLbl.Location = new System.Drawing.Point(24, 14);
            this.rsvLbl.Name = "rsvLbl";
            this.rsvLbl.Size = new System.Drawing.Size(400, 36);
            this.rsvLbl.TabIndex = 4;
            this.rsvLbl.Text = "Reservations";
            // 
            // underTitle
            // 
            this.underTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.underTitle.ForeColor = System.Drawing.Color.Gray;
            this.underTitle.Location = new System.Drawing.Point(26, 57);
            this.underTitle.Name = "underTitle";
            this.underTitle.Size = new System.Drawing.Size(450, 20);
            this.underTitle.TabIndex = 5;
            this.underTitle.Text = "Manage your restaurant\'s Bookings in one place";
            // 
            // guestlbl
            // 
            this.guestlbl.BackColor = System.Drawing.SystemColors.Control;
            this.guestlbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guestlbl.ForeColor = System.Drawing.Color.Gray;
            this.guestlbl.Location = new System.Drawing.Point(24, 96);
            this.guestlbl.Name = "guestlbl";
            this.guestlbl.Size = new System.Drawing.Size(79, 17);
            this.guestlbl.TabIndex = 6;
            this.guestlbl.Text = "Guest Name :";
            // 
            // phoneLbl
            // 
            this.phoneLbl.BackColor = System.Drawing.SystemColors.Control;
            this.phoneLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phoneLbl.ForeColor = System.Drawing.Color.Gray;
            this.phoneLbl.Location = new System.Drawing.Point(322, 96);
            this.phoneLbl.Name = "phoneLbl";
            this.phoneLbl.Size = new System.Drawing.Size(102, 17);
            this.phoneLbl.TabIndex = 7;
            this.phoneLbl.Text = "Phone Number  :";
            // 
            // rsvDateLbl
            // 
            this.rsvDateLbl.BackColor = System.Drawing.SystemColors.Control;
            this.rsvDateLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rsvDateLbl.ForeColor = System.Drawing.Color.Gray;
            this.rsvDateLbl.Location = new System.Drawing.Point(620, 96);
            this.rsvDateLbl.Name = "rsvDateLbl";
            this.rsvDateLbl.Size = new System.Drawing.Size(102, 17);
            this.rsvDateLbl.TabIndex = 8;
            this.rsvDateLbl.Text = "Reservation Date  :";
            // 
            // Timelbl
            // 
            this.Timelbl.BackColor = System.Drawing.SystemColors.Control;
            this.Timelbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Timelbl.ForeColor = System.Drawing.Color.Gray;
            this.Timelbl.Location = new System.Drawing.Point(918, 96);
            this.Timelbl.Name = "Timelbl";
            this.Timelbl.Size = new System.Drawing.Size(43, 17);
            this.Timelbl.TabIndex = 9;
            this.Timelbl.Text = "Time  :";
            // 
            // partySizeLbl
            // 
            this.partySizeLbl.BackColor = System.Drawing.SystemColors.Control;
            this.partySizeLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partySizeLbl.ForeColor = System.Drawing.Color.Gray;
            this.partySizeLbl.Location = new System.Drawing.Point(24, 166);
            this.partySizeLbl.Name = "partySizeLbl";
            this.partySizeLbl.Size = new System.Drawing.Size(79, 20);
            this.partySizeLbl.TabIndex = 10;
            this.partySizeLbl.Text = "Party Size  :";
            // 
            // tblLbl
            // 
            this.tblLbl.BackColor = System.Drawing.SystemColors.Control;
            this.tblLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tblLbl.ForeColor = System.Drawing.Color.Gray;
            this.tblLbl.Location = new System.Drawing.Point(322, 166);
            this.tblLbl.Name = "tblLbl";
            this.tblLbl.Size = new System.Drawing.Size(52, 20);
            this.tblLbl.TabIndex = 11;
            this.tblLbl.Text = "Table  :";
            // 
            // statusLbl
            // 
            this.statusLbl.BackColor = System.Drawing.SystemColors.Control;
            this.statusLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusLbl.ForeColor = System.Drawing.Color.Gray;
            this.statusLbl.Location = new System.Drawing.Point(620, 166);
            this.statusLbl.Name = "statusLbl";
            this.statusLbl.Size = new System.Drawing.Size(52, 20);
            this.statusLbl.TabIndex = 12;
            this.statusLbl.Text = "Status  :";
            // 
            // notesLbl
            // 
            this.notesLbl.BackColor = System.Drawing.SystemColors.Control;
            this.notesLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesLbl.ForeColor = System.Drawing.Color.Gray;
            this.notesLbl.Location = new System.Drawing.Point(918, 166);
            this.notesLbl.Name = "notesLbl";
            this.notesLbl.Size = new System.Drawing.Size(106, 20);
            this.notesLbl.TabIndex = 13;
            this.notesLbl.Text = "Notes(Optional)  :";
            // 
            // _date
            // 
            this._date.CustomFormat = "ddd, MMM d, yyyy";
            this._date.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._date.Location = new System.Drawing.Point(620, 119);
            this._date.Name = "_date";
            this._date.Size = new System.Drawing.Size(270, 25);
            this._date.TabIndex = 14;
            // 
            // _time
            // 
            this._time.CustomFormat = "h:mm tt";
            this._time.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._time.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._time.Location = new System.Drawing.Point(918, 119);
            this._time.Name = "_time";
            this._time.ShowUpDown = true;
            this._time.Size = new System.Drawing.Size(270, 25);
            this._time.TabIndex = 15;
            // 
            // _party
            // 
            this._party.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._party.Location = new System.Drawing.Point(24, 189);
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
            this._party.Size = new System.Drawing.Size(270, 25);
            this._party.TabIndex = 16;
            this._party.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this._party.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // _table
            // 
            this._table.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._table.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._table.FormattingEnabled = true;
            this._table.Location = new System.Drawing.Point(322, 189);
            this._table.Name = "_table";
            this._table.Size = new System.Drawing.Size(270, 25);
            this._table.TabIndex = 17;
            // 
            // _status
            // 
            this._status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._status.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._status.FormattingEnabled = true;
            this._status.Location = new System.Drawing.Point(620, 189);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(270, 25);
            this._status.TabIndex = 18;
            // 
            // _add
            // 
            this._add.BackColor = System.Drawing.Color.LimeGreen;
            this._add.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._add.ForeColor = System.Drawing.Color.White;
            this._add.Location = new System.Drawing.Point(24, 239);
            this._add.Name = "_add";
            this._add.Size = new System.Drawing.Size(150, 36);
            this._add.TabIndex = 19;
            this._add.Text = "Add Reservation";
            this._add.UseVisualStyleBackColor = false;
            this._add.Click += new System.EventHandler(this._add_Click);
            // 
            // msgLbl
            // 
            this.msgLbl.AutoSize = true;
            this.msgLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.msgLbl.ForeColor = System.Drawing.Color.Gray;
            this.msgLbl.Location = new System.Drawing.Point(24, 282);
            this.msgLbl.Name = "msgLbl";
            this.msgLbl.Size = new System.Drawing.Size(416, 15);
            this.msgLbl.TabIndex = 20;
            this.msgLbl.Text = "* Required · Reservations last 90 minutes · Opening hours: 11:00 AM–10:00 PM";
            // 
            // _update
            // 
            this._update.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._update.Location = new System.Drawing.Point(184, 239);
            this._update.Name = "_update";
            this._update.Size = new System.Drawing.Size(160, 36);
            this._update.TabIndex = 21;
            this._update.Text = "Update Selected";
            this._update.UseVisualStyleBackColor = true;
            this._update.Click += new System.EventHandler(this._update_Click);
            // 
            // _clear
            // 
            this._clear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._clear.Location = new System.Drawing.Point(464, 239);
            this._clear.Name = "_clear";
            this._clear.Size = new System.Drawing.Size(120, 36);
            this._clear.TabIndex = 22;
            this._clear.Text = "Clear Form";
            this._clear.UseVisualStyleBackColor = true;
            this._clear.Click += new System.EventHandler(this._clear_Click);
            // 
            // _delete
            // 
            this._delete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._delete.Location = new System.Drawing.Point(354, 239);
            this._delete.Name = "_delete";
            this._delete.Size = new System.Drawing.Size(100, 36);
            this._delete.TabIndex = 23;
            this._delete.Text = "Delete";
            this._delete.UseVisualStyleBackColor = true;
            this._delete.Click += new System.EventHandler(this._delete_Click);
            // 
            // findLbl
            // 
            this.findLbl.AutoSize = true;
            this.findLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.findLbl.Location = new System.Drawing.Point(24, 336);
            this.findLbl.Name = "findLbl";
            this.findLbl.Size = new System.Drawing.Size(36, 15);
            this.findLbl.TabIndex = 24;
            this.findLbl.Text = "Find :";
            // 
            // _search
            // 
            this._search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._search.Location = new System.Drawing.Point(70, 333);
            this._search.Name = "_search";
            this._search.Size = new System.Drawing.Size(210, 23);
            this._search.TabIndex = 25;
            this._search.TextChanged += new System.EventHandler(this._search_TextChanged);
            // 
            // _filterDate
            // 
            this._filterDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._filterDate.Location = new System.Drawing.Point(300, 336);
            this._filterDate.Name = "_filterDate";
            this._filterDate.Size = new System.Drawing.Size(132, 24);
            this._filterDate.TabIndex = 26;
            this._filterDate.Text = "Chosen date only";
            this._filterDate.UseVisualStyleBackColor = true;
            this._filterDate.CheckedChanged += new System.EventHandler(this._filterDate_CheckedChanged);
            // 
            // filterDatePicker
            // 
            this.filterDatePicker.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filterDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.filterDatePicker.Location = new System.Drawing.Point(440, 333);
            this.filterDatePicker.Name = "filterDatePicker";
            this.filterDatePicker.Size = new System.Drawing.Size(130, 23);
            this.filterDatePicker.TabIndex = 27;
            this.filterDatePicker.ValueChanged += new System.EventHandler(this.filterDatePicker_ValueChanged);
            // 
            // sortLbl
            // 
            this.sortLbl.AutoSize = true;
            this.sortLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sortLbl.Location = new System.Drawing.Point(590, 336);
            this.sortLbl.Name = "sortLbl";
            this.sortLbl.Size = new System.Drawing.Size(34, 15);
            this.sortLbl.TabIndex = 28;
            this.sortLbl.Text = "Sort :";
            // 
            // _sort
            // 
            this._sort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._sort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._sort.FormattingEnabled = true;
            this._sort.Location = new System.Drawing.Point(632, 333);
            this._sort.Name = "_sort";
            this._sort.Size = new System.Drawing.Size(155, 23);
            this._sort.TabIndex = 29;
            this._sort.SelectedIndexChanged += new System.EventHandler(this._sort_SelectedIndexChanged);
            // 
            // jsonButton
            // 
            this.jsonButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.jsonButton.Location = new System.Drawing.Point(810, 330);
            this.jsonButton.Name = "jsonButton";
            this.jsonButton.Size = new System.Drawing.Size(160, 36);
            this.jsonButton.TabIndex = 30;
            this.jsonButton.Text = "Save/Load JSON";
            this.jsonButton.UseVisualStyleBackColor = true;
            this.jsonButton.Click += new System.EventHandler(this.jsonButton_Click);
            // 
            // csvButton
            // 
            this.csvButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.csvButton.Location = new System.Drawing.Point(980, 330);
            this.csvButton.Name = "csvButton";
            this.csvButton.Size = new System.Drawing.Size(145, 36);
            this.csvButton.TabIndex = 31;
            this.csvButton.Text = "Export CSV";
            this.csvButton.UseVisualStyleBackColor = true;
            this.csvButton.Click += new System.EventHandler(this.csvButton_Click);
            // 
            // _summary
            // 
            this._summary.AutoSize = true;
            this._summary.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._summary.ForeColor = System.Drawing.Color.DarkBlue;
            this._summary.Location = new System.Drawing.Point(24, 378);
            this._summary.Name = "_summary";
            this._summary.Size = new System.Drawing.Size(199, 17);
            this._summary.TabIndex = 32;
            this._summary.Text = "Today: 0 reservations · 0 guests";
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
            this._grid.Location = new System.Drawing.Point(24, 412);
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(1192, 382);
            this._grid.TabIndex = 33;
            this._grid.SelectionChanged += new System.EventHandler(this._grid_SelectionChanged);
            // 
            // idColumn
            // 
            this.idColumn.DataPropertyName = "Id";
            this.idColumn.HeaderText = "ID";
            this.idColumn.Name = "idColumn";
            this.idColumn.ReadOnly = true;
            // 
            // GuestColumn
            // 
            this.GuestColumn.DataPropertyName = "GuestName";
            this.GuestColumn.HeaderText = "Guest";
            this.GuestColumn.Name = "GuestColumn";
            this.GuestColumn.ReadOnly = true;
            // 
            // PhoneColumn
            // 
            this.PhoneColumn.DataPropertyName = "Phone";
            this.PhoneColumn.HeaderText = "Phone";
            this.PhoneColumn.Name = "PhoneColumn";
            this.PhoneColumn.ReadOnly = true;
            // 
            // DateColumn
            // 
            this.DateColumn.DataPropertyName = "Start";
            dataGridViewCellStyle3.Format = "ddd, MMM d";
            this.DateColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.DateColumn.HeaderText = "Date";
            this.DateColumn.Name = "DateColumn";
            this.DateColumn.ReadOnly = true;
            // 
            // TimeColumn
            // 
            this.TimeColumn.DataPropertyName = "Start";
            dataGridViewCellStyle4.Format = "h:mm tt";
            this.TimeColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this.TimeColumn.HeaderText = "Time";
            this.TimeColumn.Name = "TimeColumn";
            this.TimeColumn.ReadOnly = true;
            // 
            // GuestsColumn
            // 
            this.GuestsColumn.DataPropertyName = "PartySize";
            this.GuestsColumn.HeaderText = "Guests";
            this.GuestsColumn.Name = "GuestsColumn";
            this.GuestsColumn.ReadOnly = true;
            // 
            // TableColumn
            // 
            this.TableColumn.DataPropertyName = "TableNumber";
            this.TableColumn.HeaderText = "Table";
            this.TableColumn.Name = "TableColumn";
            this.TableColumn.ReadOnly = true;
            // 
            // StatusColumn
            // 
            this.StatusColumn.DataPropertyName = "Status";
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            // 
            // NotesColumn
            // 
            this.NotesColumn.DataPropertyName = "Notes";
            this.NotesColumn.HeaderText = "Notes";
            this.NotesColumn.Name = "NotesColumn";
            this.NotesColumn.ReadOnly = true;
            // 
            // ReservationApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 781);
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
            this.Text = "Reservation Application";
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
    }
}

