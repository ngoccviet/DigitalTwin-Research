-- 1. Kiem tra va tao Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DigitalTwinDB')
BEGIN
    CREATE DATABASE DigitalTwinDB;
END
GO

USE DigitalTwinDB;
GO

-- 2. Kiem tra va tao Bang
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductionLogs')
BEGIN
    CREATE TABLE ProductionLogs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Timestamp DATETIME2 NOT NULL DEFAULT GETDATE(),
        Classification NVARCHAR(50) NOT NULL
    );
END
GO

-- 3. Kiem tra va tao Index
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ProductionLogs_Timestamp' AND object_id = OBJECT_ID('ProductionLogs'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_ProductionLogs_Timestamp ON ProductionLogs(Timestamp DESC);
END
GO