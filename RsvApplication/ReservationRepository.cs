using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace RsvApplication
{
    public class ReservationRepository
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm";
        private readonly string _connectionString;

        public ReservationRepository()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "RsvApplication");
            Directory.CreateDirectory(folder);

            _connectionString = "Data Source=" +
                Path.Combine(folder, "reservations.db") + ";Version=3;";

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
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

        public List<Reservation> LoadAll()
        {
            var list = new List<Reservation>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT * FROM Reservations", conn))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new Reservation
                        {
                            Id = Convert.ToInt32(rd["Id"]),
                            GuestName = rd["GuestName"].ToString(),
                            Phone = rd["Phone"].ToString(),
                            Start = DateTime.ParseExact(rd["Start"].ToString(),
                                DateFormat, CultureInfo.InvariantCulture),
                            PartySize = Convert.ToInt32(rd["PartySize"]),
                            TableNumber = Convert.ToInt32(rd["TableNumber"]),
                            Status = rd["Status"].ToString(),
                            Notes = rd["Notes"] == DBNull.Value ? "" : rd["Notes"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Insert(Reservation r)
        {
            Run(@"INSERT INTO Reservations
                  (Id, GuestName, Phone, Start, PartySize, TableNumber, Status, Notes)
                  VALUES (@id, @name, @phone, @start, @party, @table, @status, @notes)", r);
        }

        public void Update(Reservation r)
        {
            Run(@"UPDATE Reservations SET GuestName=@name, Phone=@phone, Start=@start,
                  PartySize=@party, TableNumber=@table, Status=@status, Notes=@notes
                  WHERE Id=@id", r);
        }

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

        // used after loading a JSON file, so the database matches the app
        public void ReplaceAll(IEnumerable<Reservation> reservations)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    using (var del = new SQLiteCommand("DELETE FROM Reservations", conn, tx))
                        del.ExecuteNonQuery();

                    foreach (var r in reservations)
                        Fill(new SQLiteCommand(@"INSERT INTO Reservations
                            (Id, GuestName, Phone, Start, PartySize, TableNumber, Status, Notes)
                            VALUES (@id, @name, @phone, @start, @party, @table, @status, @notes)",
                            conn, tx), r).ExecuteNonQuery();

                    tx.Commit();
                }
            }
        }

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