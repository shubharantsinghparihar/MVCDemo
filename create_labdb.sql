/*
Creates LabDB database, Student table and AddRecord stored procedure if they do not exist.
This file is intentionally commented out to avoid SQL validation errors during Visual Studio/MSBuild.

To enable and run this script manually:
1) Start LocalDB (if required):
   sqllocaldb start MSSQLLocalDB
2) Run with sqlcmd from the repo root:
   sqlcmd -S "(localdb)\\MSSQLLocalDB" -i create_labdb.sql
   (If you keep it commented, remove the comment markers first.)

SQL contents (uncomment to run):

IF DB_ID('LabDB') IS NULL
BEGIN
    PRINT 'Creating database LabDB...';
    CREATE DATABASE LabDB;
END
GO

USE LabDB;
GO

IF OBJECT_ID('dbo.Student', 'U') IS NULL
BEGIN
    PRINT 'Creating table dbo.Student...';
    CREATE TABLE dbo.Student (
        No INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Address NVARCHAR(200) NOT NULL,
        EMail NVARCHAR(200) NOT NULL,
        Age INT NOT NULL,
        IsEMailValidated BIT NOT NULL DEFAULT 0
    );
END
GO

IF OBJECT_ID('dbo.AddRecord', 'P') IS NULL
BEGIN
    PRINT 'Creating stored procedure dbo.AddRecord...';
    CREATE PROCEDURE dbo.AddRecord
        @Name NVARCHAR(100),
        @Address NVARCHAR(200),
        @Age INT,
        @EMail NVARCHAR(200)
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT INTO dbo.Student (Name, Address, Age, EMail, IsEMailValidated)
        VALUES (@Name, @Address, @Age, @EMail, 0);
    END
END
GO

PRINT 'Script completed.'
*/
