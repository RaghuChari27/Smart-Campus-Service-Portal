CREATE DATABASE CampusFacilityDB;
GO
USE CampusFacilityDB;
GO
CREATE TABLE FacilityBookings (
 BookingId INT IDENTITY(1,1) PRIMARY KEY,
 StudentName NVARCHAR(100) NOT NULL,
 Department NVARCHAR(100) NOT NULL,
 Facility NVARCHAR(60) NOT NULL,
 BookingDate DATE NOT NULL,
 TimeSlot NVARCHAR(50) NOT NULL,
 Status NVARCHAR(20) NOT NULL DEFAULT 'Pending'
);
GO
INSERT INTO FacilityBookings(StudentName,Department,Facility,BookingDate,TimeSlot,Status) VALUES
('Kirdayan','Computer Engineering','Computer Lab','2026-12-04','09:00 AM - 10:00 AM','Pending'),
('Rahul','Information Technology','Seminar Hall','2026-12-05','10:00 AM - 11:00 AM','Approved');
GO
