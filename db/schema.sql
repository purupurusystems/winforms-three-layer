-- Three-layer WinForms sample (lite) : database setup
-- Run against SQL Server 2016+ / LocalDB. Creates the database, one table, and a few dummy rows.
-- All data below is invented. ".example" is a reserved domain.

IF DB_ID('ThreeLayerSample') IS NULL
    CREATE DATABASE ThreeLayerSample;
GO

USE ThreeLayerSample;
GO

IF OBJECT_ID('dbo.Customers') IS NOT NULL
    DROP TABLE dbo.Customers;
GO

CREATE TABLE dbo.Customers
(
    Id    int           NOT NULL IDENTITY(1,1) CONSTRAINT PK_Customers PRIMARY KEY,
    Code  varchar(10)   NOT NULL CONSTRAINT UQ_Customers_Code UNIQUE,
    Name  nvarchar(60)  NOT NULL,
    Email varchar(100)  NULL
);
GO

INSERT INTO dbo.Customers (Code, Name, Email) VALUES
    ('C0001', N'Blue Harbor Trading',        'orders@blueharbor.example'),
    ('C0002', N'Maple Street Bakery',        'hello@maplestreet.example'),
    ('C0003', N'Orion Tools Ltd',            'sales@oriontools.example'),
    ('C0004', N'Riverside Dental Clinic',    'front@riversidedental.example'),
    ('C0005', N'Summit Outdoor Supply',      'info@summitoutdoor.example'),
    ('C0006', N'Pinecrest Books',            'shop@pinecrestbooks.example'),
    ('C0007', N'Harlow & Finch Accountants', 'office@harlowfinch.example'),
    ('C0008', N'Cedar Valley Farm Co-op',    'coop@cedarvalley.example');
GO

SELECT Id, Code, Name, Email FROM dbo.Customers ORDER BY Name;
GO
