-- Books Management System (SMT Lab 7)
-- Safe to run again: database and table are created only if they do not exist.
IF DB_ID(N'BMS_Db1') IS NULL
    CREATE DATABASE BMS_Db1;
GO

USE BMS_Db1;
GO

IF OBJECT_ID(N'dbo.books', N'U') IS NULL
CREATE TABLE dbo.books
(
    Id INT NOT NULL PRIMARY KEY IDENTITY,
    title NVARCHAR(50) NULL,
    author NVARCHAR(50) NULL,
    description NVARCHAR(50) NULL,
    publisher NVARCHAR(50) NULL,
    status NVARCHAR(50) NULL,
    category NVARCHAR(50) NULL
);
GO

-- Optional sample data (uncomment to insert):
-- INSERT INTO dbo.books (title, author, description, publisher, status, category) VALUES
-- (N'Clean Code', N'Robert C. Martin', N'Handbook of agile software craftsmanship', N'Prentice Hall', N'Available', N'Programming'),
-- (N'Database System Concepts', N'Silberschatz', N'Introduction to database systems', N'McGraw Hill', N'Issued', N'Databases');
