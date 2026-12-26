# Hotel Room Management System

C# Windows Forms (.NET 8) CRUD application with an MSSQL database
managed in SSMS. It has Sign-Up / Sign-In authentication with
SHA-256 password hashing, logout, and full Create, Read, Update and
Delete operations on hotel rooms using a DataGridView, including
search by room number, room type or status.

**Student:** Misbah Uddin Ahmed (25-61769-1), Section L

## How to run

1. Open `database_setup.sql` in SSMS, select the whole script and
   execute it. It creates the `HotelRoomDB` database with the
   `Users` and `Rooms` tables and sample data. Running it again
   recreates the database from the beginning.
2. Open `HotelRoomManagementSystem_Assignment/HotelRoomManagementSystem_Assignment.csproj`
   in Visual Studio and press F5.
3. Sign in with a sample account, or register a new account first:
   - Email: `admin@hotel.com` — Password: `1234`
   - Email: `reception@hotel.com` — Password: `1234`

The connection string in each form is:

```text
Data Source=.\SQLEXPRESS;Initial Catalog=HotelRoomDB;Integrated Security=True;TrustServerCertificate=True
```

If SQL Server on your machine uses a different instance name,
change `.\SQLEXPRESS` in the three form files to that instance.

## Features

- Registration with empty-field and email validation, duplicate
  email/phone rejection, and SHA-256 password hashing.
- Login that compares the hash of the entered password with the
  hash stored in the `Users` table.
- Logout button that returns to the Login form.
- Create, Read, Update and Delete for rooms (7 columns including
  the `RoomID` IDENTITY primary key), with row selection filling
  the input boxes.
- Search/filter by room number, room type or status.
- Delete confirmation with a MessageBox.
- Parameterized queries (`SqlParameter` through
  `Parameters.AddWithValue`) for every query, so user input cannot
  change the SQL command.
- Input validation and try/catch error handling around every
  database operation.

## Database

- `Users` — UserID (IDENTITY primary key), FullName, PhoneNumber
  (unique), Email (unique), Password (SHA-256 hash), Role.
- `Rooms` — RoomID (IDENTITY primary key), RoomNumber (unique),
  RoomType, FloorNo, Capacity, PricePerNight, Status
  (Available / Occupied / Maintenance).

## Screenshots

### Login
![Login](screenshots/login.png)

### Registration
![Registration](screenshots/registration.png)

### Manage Rooms (CRUD, Search, Logout)
![Manage Rooms](screenshots/manage_rooms.png)

### Delete Confirmation
![Delete Confirmation](screenshots/delete_confirm.png)
