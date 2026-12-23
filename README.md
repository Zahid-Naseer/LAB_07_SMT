# LAB_07_SMT - Books Management System

**Student:** Zahid Bin Naseer (25-ST-072), Section B, 3rd Semester Software Engineering Technology
**Course:** Software Modeling Technologies (Lab) - Lab 7
**Teacher:** Sir Umar Hayat

## Objective
Design a web-based Books Management System in Visual Studio using the
ASP.NET Core Web App (Razor Pages) framework, where a user can add, view,
edit and delete book details in a table. Book data is stored in SQL Server.

## What is inside
- `Models/Book.cs` - Book class with validation (Title, Author, Description,
  Publisher, Status, Category).
- `Data/BookRepository.cs` - ADO.NET (`Microsoft.Data.SqlClient`) CRUD:
  `GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`.
- `Pages/Books/` - Razor Pages: Index (list), Create, Details, Edit, Delete.
- `SQLQuery1.sql` - creates database `BMS_Db1` and table `dbo.books`
  (safe to run again; sample inserts are commented at the end).

## How to run
1. Open SQL Server Management Studio (SSMS), open `SQLQuery1.sql` and Execute
   it. This creates database `BMS_Db1` and table `dbo.books`.
2. Check the connection string in `appsettings.json`
   (`DefaultConnection`). It uses LocalDB by default; change the server name
   if your SQL Server instance is different, for example
   `Data Source=localhost\SQLEXPRESS;Initial Catalog=BMS_Db1;Integrated Security=True;Encrypt=False`.
3. Open `Book_Management_System.csproj` in Visual Studio and press F5,
   or run `dotnet run` in this folder.
4. Open the Books page, click **Add New Book**, save a book, then try
   Details, Edit and Delete. Refresh the page - data stays because it is in
   SQL Server.
