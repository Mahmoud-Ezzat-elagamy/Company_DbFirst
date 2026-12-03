CREATE DATABASE CompanyDbF;
GO

USE CompanyDbF;
GO

CREATE TABLE Departments (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);

CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Salary DECIMAL CHECK (Salary > 0),
    DeparmentId INT FOREIGN KEY REFERENCES Departments(Id)
);

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Admin', 'User'))
);

ALTER TABLE Employees
ADD Email NVARCHAR(100) UNIQUE;

INSERT INTO Departments (Name, Description)
VALUES
    (N'Engineering', N'Software development, infrastructure, and product engineering'),
    (N'Human Resources', N'Talent acquisition, onboarding, and employee relations'),
    (N'Finance', N'Accounting, budgeting, and financial planning'),
    (N'Marketing', N'Brand strategy, campaigns, and market research');

INSERT INTO Employees (Name, Salary, DeparmentId, Email)
VALUES
    (N'Nadia Mansour', 42000, 1, N'nadia.mansour@companydbf.example.com'),
    (N'Omar Hassan', 38500, 1, N'omar.hassan@companydbf.example.com'),
    (N'Salma El-Sayed', 29000, 2, N'salma.elsayed@companydbf.example.com'),
    (N'Karim Ibrahim', 35000, 3, N'karim.ibrahim@companydbf.example.com'),
    (N'Mona Adel', 31500, 4, N'mona.adel@companydbf.example.com');

INSERT INTO Users (Username, PasswordHash, Role)
VALUES
    (N'admin', N'AQAAAAEAAYagAAAAEIPEEdARpqmg3171Sm5GeDL/TP2aYlCcB4dx81Ple2GD79yf0LaV/7rDLsH4Vfbf0Q==', N'Admin'),
    (N'user',  N'AQAAAAEAAYagAAAAEDOekK8AsksL7aSbTW2DgP8qHKH6exmRzD7NHVnn2c8fig2kedM8E9TcJ9bmYp7m1Q==', N'User');
GO
