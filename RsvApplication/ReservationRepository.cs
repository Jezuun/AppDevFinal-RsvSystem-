using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace RsvApplication
{
    // Handles all reading and writing of reservations in the SQLite database.
    // The form calls these methods so it never needs to contain SQL itself.
    public class ReservationRepository
    {
        // One fixed text format for dates, so they are saved and read back the same way
        private const string DateFormat = "yyyy-MM-dd HH:mm";

        // Tells SQLite which database file to open
        private readonly string _connectionString;

        // Runs once when the app starts: finds or creates the database file and table
        public ReservationRepository()
        {
            // Store the database in the user's AppData folder, not the project folder,
            // so it is never committed to Git
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "RsvApplication");
            Directory.CreateDirectory(folder); // does nothing if it already exists

            _connectionString = "Data Source=" +
                Path.Combine(folder, "reservations.db") + ";Version=3;";

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // Create the table only if it doesn't exist yet (first run)
                using (var cmd = new SQLiteCommand(
                    @"CREATE TABLE IF NOT EXISTS Reservations (
                        Id INTEGER PRIMARY KEY,
                        GuestName TEXT NOT NULL,
                        Phone TEXT NOT NULL,
                        Start TEXT NOT NULL,
                        PartySize INTEGER NOT NULL,
                        TableNumber INTEGER NOT NULL,
                        Status TEXT NOT NULL,
                        Notes TEXT)", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Reads every saved reservation; called once when the app opens
        public List<Reservation> LoadAll()
        {
            var list = new List<Reservation>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT * FROM Reservations", conn))
                using (var rd = cmd.ExecuteReader())
                {
                    // Turn each database row into a Reservation object
                    while (rd.Read())
                    {
                        list.Add(new Reservation
                        {
                            Id = Convert.ToInt32(rd["Id"]),
                            GuestName = rd["GuestName"].ToString(),
                            Phone = rd["Phone"].ToString(),
                            // Dates are stored as text, so convert back to DateTime
                            Start = DateTime.ParseExact(rd["Start"].ToString(),
                                DateFormat, CultureInfo.InvariantCulture),
                            PartySize = Convert.ToInt32(rd["PartySize"]),
                            TableNumber = Convert.ToInt32(rd["TableNumber"]),
                            Status = rd["Status"].ToString(),
                            // Notes are optional, so the column may be empty
                            Notes = rd["Notes"] == DBNull.Value ? "" : rd["Notes"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Saves a new reservation; called when staff press Add
        public void Insert(Reservation r)
        {
            Run(@"INSERT INTO Reservations
                  (Id, GuestName, Phone, Start, PartySize, TableNumber, Status, Notes)
                  VALUES (@id, @name, @phone, @start, @party, @table, @status, @notes)", r);
        }

        // Saves changes to an existing reservation, found by its Id
        public void Update(Reservation r)
        {
            Run(@"UPDATE Reservations SET GuestName=@name, Phone=@phone, Start=@start,
                  PartySize=@party, TableNumber=@table, Status=@status, Notes=@notes
                  WHERE Id=@id", r);
        }

        // Removes the reservation with this Id from the database
        public void Delete(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DELETE FROM Reservations WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Wipes the table and saves the given list instead; used after loading a
        // JSON file so the database matches what is shown in the app
        public void ReplaceAll(IEnumerable<Reservation> reservations)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // A transaction means either everything succeeds or nothing changes,
                // so a failure halfway can't leave the database half-empty
                using (var tx = conn.BeginTransaction())
                {
                    using (var del = new SQLiteCommand("DELETE FROM Reservations", conn, tx))
                        del.ExecuteNonQuery();

                    foreach (var r in reservations)
                        Fill(new SQLiteCommand(@"INSERT INTO Reservations
                            (Id, GuestName, Phone, Start, PartySize, TableNumber, Status, Notes)
                            VALUES (@id, @name, @phone, @start, @party, @table, @status, @notes)",
                            conn, tx), r).ExecuteNonQuery();

                    tx.Commit(); // make all the changes permanent
                }
            }
        }

        // Shared helper: opens a connection, fills in the values and runs the SQL
        private void Run(string sql, Reservation r)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    Fill(cmd, r).ExecuteNonQuery();
                }
            }
        }

        // Copies a Reservation's values into the @placeholders in the SQL.
        // Using parameters (instead of joining text) keeps names with quotes,
        // like O'Brien, from breaking the query
        private SQLiteCommand Fill(SQLiteCommand cmd, Reservation r)
        {
            cmd.Parameters.AddWithValue("@id", r.Id);
            cmd.Parameters.AddWithValue("@name", r.GuestName);
            cmd.Parameters.AddWithValue("@phone", r.Phone);
            cmd.Parameters.AddWithValue("@start",
                r.Start.ToString(DateFormat, CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@party", r.PartySize);
            cmd.Parameters.AddWithValue("@table", r.TableNumber);
            cmd.Parameters.AddWithValue("@status", r.Status);
            cmd.Parameters.AddWithValue("@notes", r.Notes ?? "");
            return cmd;
        }
    }
}