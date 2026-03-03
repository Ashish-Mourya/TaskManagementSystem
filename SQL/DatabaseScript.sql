-- =============================================
-- Task Management System - Database Script
-- =============================================

CREATE DATABASE TaskManagementDB;
GO

USE TaskManagementDB;
GO

-- Create Tasks Table
CREATE TABLE Tasks (
    TaskId          INT IDENTITY(1,1) PRIMARY KEY,
    TaskTitle       NVARCHAR(255) NOT NULL,
    TaskDescription NVARCHAR(MAX),
    TaskDueDate     DATE,
    TaskStatus      NVARCHAR(50),
    TaskRemarks     NVARCHAR(MAX),
    CreatedOn       DATETIME DEFAULT GETDATE(),
    UpdatedOn       DATETIME,
    CreatedBy       NVARCHAR(100),
    UpdatedBy       NVARCHAR(100)
);
GO

-- Create Indexes for Search & Filter Performance
CREATE NONCLUSTERED INDEX IX_Tasks_TaskStatus ON Tasks (TaskStatus);
CREATE NONCLUSTERED INDEX IX_Tasks_TaskDueDate ON Tasks (TaskDueDate);
CREATE NONCLUSTERED INDEX IX_Tasks_CreatedBy ON Tasks (CreatedBy);
CREATE NONCLUSTERED INDEX IX_Tasks_TaskTitle ON Tasks (TaskTitle);
GO
