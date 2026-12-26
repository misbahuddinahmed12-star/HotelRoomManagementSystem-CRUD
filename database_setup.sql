-- Hotel Room Management System
-- OOP2 Individual Assignment: C# WinForms CRUD App (MSSQL / SSMS)
-- Database: HotelRoomDB | Tables: 2 (Users, Rooms)
-- Run the WHOLE script in SSMS. Running it again deletes the old
-- database and recreates it with the sample data below.

USE master;
GO

IF DB_ID('HotelRoomDB') IS NOT NULL
BEGIN
    ALTER DATABASE HotelRoomDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelRoomDB;
END
GO

CREATE DATABASE HotelRoomDB;
GO

USE HotelRoomDB;
GO

-- 1. Users: login accounts created from the Registration form.
--    Password stores the SHA-256 hash, never the plain password.
CREATE TABLE Users (
    UserID      INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20)  NOT NULL UNIQUE,
    Email       NVARCHAR(100) NOT NULL UNIQUE,
    Password    NVARCHAR(100) NOT NULL,
    Role        NVARCHAR(20)  NOT NULL DEFAULT 'Receptionist'
);
GO

-- 2. Rooms: the entity shown and edited in the DataGridView (7 columns).
CREATE TABLE Rooms (
    RoomID        INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber    NVARCHAR(20)  NOT NULL UNIQUE,
    RoomType      NVARCHAR(30)  NOT NULL,
    FloorNo       INT           NOT NULL,
    Capacity      INT           NOT NULL,
    PricePerNight DECIMAL(10,2) NOT NULL,
    Status        NVARCHAR(20)  NOT NULL DEFAULT 'Available'
        CHECK (Status IN ('Available', 'Occupied', 'Maintenance'))
);
GO

-- Sample login accounts. The plain password of both accounts is 1234;
-- the value stored below is its SHA-256 hash.
INSERT INTO Users (FullName, PhoneNumber, Email, Password, Role)
VALUES ('Hotel Admin',   '01711111111', 'admin@hotel.com',
        '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'Admin'),
       ('Receptionist',  '01722222222', 'reception@hotel.com',
        '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'Receptionist');
GO

-- Sample rooms shown in the grid
INSERT INTO Rooms (RoomNumber, RoomType, FloorNo, Capacity, PricePerNight, Status)
VALUES ('101', 'Single', 1, 1, 2500,  'Available'),
       ('102', 'Double', 1, 2, 4000,  'Available'),
       ('201', 'Deluxe', 2, 3, 6500,  'Occupied'),
       ('202', 'Family', 2, 4, 8000,  'Available'),
       ('301', 'Suite',  3, 4, 12000, 'Maintenance');
GO

SELECT name AS TableName FROM sys.tables ORDER BY name;
SELECT * FROM Users;
SELECT * FROM Rooms;
PRINT 'SUCCESS: HotelRoomDB created with 2 tables and sample data.';
GO
