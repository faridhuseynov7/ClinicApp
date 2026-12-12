CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

CREATE TABLE Specialties (
    SpecialtyId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Doctors (
    DoctorId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Fee DECIMAL(10,2) NOT NULL CHECK (Fee > 0),
    Experience INT NOT NULL DEFAULT 0,
    SpecialtyId INT NOT NULL FOREIGN KEY REFERENCES Specialties(SpecialtyId)
);
GO

INSERT INTO Specialties (Name) VALUES
(N'Kardioloq'),
(N'Nevropatoloq'),
(N'Terapevt');

INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId) VALUES
(N'Dr. Elçin Məmmədov', 60.00, 12, 1),
(N'Dr. Aynur Həsənova', 50.00, 8, 2),
(N'Dr. Rəşad Əliyev', 40.00, 5, 3),
(N'Dr. Nigar Quliyeva', 75.00, 15, 1),
(N'Dr. Kamran Babayev', 45.00, 6, 3);
GO
