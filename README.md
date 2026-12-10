# Restaurant Reservation App

A C# Windows Forms application for small restaurants to record and manage table reservations.

## The problem

Some small restaurants keep bookings in a paper notebook or take them by phone. Entries can be difficult to read, get lost, or result in the same table being promised to two parties.

This app gives staff one place to enter, find, and manage reservations.

## Features

- Add reservations with guest name, phone number, date, time, party size, table, status, and notes
- Assign each reservation a unique ID
- Check required fields, opening hours, table capacity, and overlapping bookings
- View reservations in a list and select one to edit
- Update or delete a reservation
- Search by guest name
- Filter by date and sort the list
- View the reservation and guest totals for a date
- Export reservations to CSV
- Save and load reservations as JSON
- Automatic storage in a local SQLite database
- Warning on close if there are unsaved changes
- Interface available in English, French (Canada), and Spanish

## Booking rules

- Reservations last 90 minutes.
- The restaurant is open from 11:00 AM to 10:00 PM. The latest start time is 8:30 PM.
- Tables 1–3 seat 2 people; tables 4–7 seat 4; tables 8–10 seat 6; tables 11–12 seat 8.
- Confirmed and Seated reservations block overlapping bookings for the same table.
- Cancelled, Completed, and No-show reservations do not block a table.

## Technology

- C#
- Windows Forms
- .NET Framework 4.8
- SQLite (System.Data.SQLite via NuGet)

## Open and run

1. Open `RsvApplication.slnx` in Visual Studio.
2. Set `RsvApplication` as the startup project if Visual Studio prompts you.
3. Build the solution (NuGet restores the SQLite package automatically), then run the app.

## Storage

Reservations are saved automatically to a SQLite database at `%AppData%\RsvApplication\reservations.db`. The file is created on first run and kept outside the project folder. JSON save/load is also available for manual backups, and a sample `reservations.json` is included for testing. Reservations can also be exported to CSV.

## Languages

The app supports English, French (Canada), and Spanish. The selected language is saved in the app's config file and applied after a restart.

## Project documents

`Extra Documents.zip` contains the user manual, the presentation, the revised proposal, and sample CSV and JSON files.

## Team

- Jesse Dong-Morin
- Richard Qing
- Shreeji Patel
