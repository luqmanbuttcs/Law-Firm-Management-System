-- ============================================================
-- Law Firm Management System — Database Schema
-- SQL Server 2019+
-- Created: 2026-05-28
-- ============================================================

-- Create the database (run once, then switch context)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LawFirmDB')
BEGIN
    CREATE DATABASE [LawFirmDB];
END
GO

USE [LawFirmDB];
GO

-- ============================================================
-- 1. USERS
-- Central identity table for all system users
-- (Admins, Lawyers, Clients, Staff)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Users]
    (
        [UserID]        INT              IDENTITY(1,1)  NOT NULL,
        [Name]          NVARCHAR(100)                   NOT NULL,
        [Username]      NVARCHAR(50)                    NOT NULL,
        [PasswordHash]  NVARCHAR(256)                   NOT NULL,
        [Email]         NVARCHAR(100)                   NOT NULL,
        [Phone]         NVARCHAR(20)                    NULL,
        [CNIC]          NVARCHAR(15)                    NULL,       -- Pakistani CNIC: XXXXX-XXXXXXX-X
        [Role]          NVARCHAR(20)                    NOT NULL,   -- 'Admin', 'Lawyer', 'Client', 'Staff'
        [IsActive]      BIT                             NOT NULL    DEFAULT 1,
        [CreatedAt]     DATETIME2                       NOT NULL    DEFAULT SYSDATETIME(),

        CONSTRAINT [PK_Users]           PRIMARY KEY CLUSTERED ([UserID]),
        CONSTRAINT [UQ_Users_Username]  UNIQUE ([Username]),
        CONSTRAINT [UQ_Users_Email]     UNIQUE ([Email]),
        CONSTRAINT [CK_Users_Role]      CHECK  ([Role] IN ('Admin', 'Lawyer', 'Client', 'Staff'))
    );
END
GO

-- ============================================================
-- 2. CLIENTS
-- Extends Users with client-specific data
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Clients]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Clients]
    (
        [ClientID]      INT              IDENTITY(1,1)  NOT NULL,
        [UserID]        INT                             NOT NULL,
        [Address]       NVARCHAR(300)                   NULL,
        [Notes]         NVARCHAR(MAX)                   NULL,

        CONSTRAINT [PK_Clients]             PRIMARY KEY CLUSTERED ([ClientID]),
        CONSTRAINT [FK_Clients_Users]       FOREIGN KEY ([UserID])
                                            REFERENCES [dbo].[Users]([UserID])
                                            ON DELETE CASCADE,
        CONSTRAINT [UQ_Clients_UserID]      UNIQUE ([UserID])   -- 1-to-1 with Users
    );
END
GO

-- ============================================================
-- 3. LAWYERS
-- Extends Users with lawyer-specific data
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Lawyers]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Lawyers]
    (
        [LawyerID]       INT              IDENTITY(1,1)  NOT NULL,
        [UserID]         INT                             NOT NULL,
        [Specialization] NVARCHAR(100)                   NULL,
        [BarNumber]      NVARCHAR(50)                    NOT NULL,
        [HourlyRate]     DECIMAL(10,2)                   NOT NULL    DEFAULT 0.00,

        CONSTRAINT [PK_Lawyers]             PRIMARY KEY CLUSTERED ([LawyerID]),
        CONSTRAINT [FK_Lawyers_Users]       FOREIGN KEY ([UserID])
                                            REFERENCES [dbo].[Users]([UserID])
                                            ON DELETE CASCADE,
        CONSTRAINT [UQ_Lawyers_UserID]      UNIQUE ([UserID]),          -- 1-to-1 with Users
        CONSTRAINT [UQ_Lawyers_BarNumber]   UNIQUE ([BarNumber]),
        CONSTRAINT [CK_Lawyers_HourlyRate]  CHECK  ([HourlyRate] >= 0)
    );
END
GO

-- ============================================================
-- 4. CASES
-- Core case management table
-- CaseNumber format: LF-YYYY-NNNN (auto-generated via trigger)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cases]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Cases]
    (
        [CaseID]        INT              IDENTITY(1,1)  NOT NULL,
        [CaseNumber]    NVARCHAR(20)                    NOT NULL,   -- LF-YYYY-NNNN
        [Title]         NVARCHAR(200)                   NOT NULL,
        [Description]   NVARCHAR(MAX)                   NULL,
        [Status]        NVARCHAR(20)                    NOT NULL    DEFAULT 'Open',
        [OpenedDate]    DATE                            NOT NULL    DEFAULT CAST(SYSDATETIME() AS DATE),
        [ClosedDate]    DATE                            NULL,
        [ClientID]      INT                             NOT NULL,
        [LawyerID]      INT                             NOT NULL,

        CONSTRAINT [PK_Cases]               PRIMARY KEY CLUSTERED ([CaseID]),
        CONSTRAINT [UQ_Cases_CaseNumber]    UNIQUE ([CaseNumber]),
        CONSTRAINT [FK_Cases_Clients]       FOREIGN KEY ([ClientID])
                                            REFERENCES [dbo].[Clients]([ClientID]),
        CONSTRAINT [FK_Cases_Lawyers]       FOREIGN KEY ([LawyerID])
                                            REFERENCES [dbo].[Lawyers]([LawyerID]),
        CONSTRAINT [CK_Cases_Status]        CHECK  ([Status] IN ('Open', 'In Progress', 'Closed', 'On Hold', 'Dismissed')),
        CONSTRAINT [CK_Cases_Dates]         CHECK  ([ClosedDate] IS NULL OR [ClosedDate] >= [OpenedDate])
    );
END
GO

-- ============================================================
-- 4a. TRIGGER — Auto-generate CaseNumber (LF-YYYY-NNNN)
-- ============================================================
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'TR_Cases_GenerateCaseNumber')
    DROP TRIGGER [dbo].[TR_Cases_GenerateCaseNumber];
GO

CREATE TRIGGER [dbo].[TR_Cases_GenerateCaseNumber]
ON [dbo].[Cases]
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Year      INT  = YEAR(SYSDATETIME());
    DECLARE @Prefix    NVARCHAR(10) = CONCAT('LF-', @Year, '-');

    -- Find the highest existing sequence number for this year
    DECLARE @MaxSeq INT;
    SELECT @MaxSeq = ISNULL(MAX(
        CAST(SUBSTRING([CaseNumber], LEN(@Prefix) + 1, 4) AS INT)
    ), 0)
    FROM [dbo].[Cases]
    WHERE [CaseNumber] LIKE @Prefix + '%';

    -- Insert rows with generated CaseNumbers
    INSERT INTO [dbo].[Cases]
        ([CaseNumber], [Title], [Description], [Status], [OpenedDate], [ClosedDate], [ClientID], [LawyerID])
    SELECT
        CONCAT(@Prefix, FORMAT(@MaxSeq + ROW_NUMBER() OVER (ORDER BY (SELECT NULL)), '0000')),
        i.[Title],
        i.[Description],
        i.[Status],
        i.[OpenedDate],
        i.[ClosedDate],
        i.[ClientID],
        i.[LawyerID]
    FROM inserted i;
END
GO

-- ============================================================
-- 5. HEARINGS
-- Court hearing records linked to Cases
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Hearings]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Hearings]
    (
        [HearingID]     INT              IDENTITY(1,1)  NOT NULL,
        [CaseID]        INT                             NOT NULL,
        [HearingDate]   DATETIME2                       NOT NULL,
        [Location]      NVARCHAR(200)                   NOT NULL,
        [Notes]         NVARCHAR(MAX)                   NULL,
        [Outcome]       NVARCHAR(500)                   NULL,

        CONSTRAINT [PK_Hearings]            PRIMARY KEY CLUSTERED ([HearingID]),
        CONSTRAINT [FK_Hearings_Cases]      FOREIGN KEY ([CaseID])
                                            REFERENCES [dbo].[Cases]([CaseID])
                                            ON DELETE CASCADE
    );
END
GO

-- ============================================================
-- 6. DOCUMENTS
-- File metadata linked to Cases; physical files stored on disk
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Documents]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Documents]
    (
        [DocumentID]    INT              IDENTITY(1,1)  NOT NULL,
        [CaseID]        INT                             NOT NULL,
        [FileName]      NVARCHAR(260)                   NOT NULL,
        [FilePath]      NVARCHAR(500)                   NOT NULL,
        [UploadedBy]    INT                             NOT NULL,   -- FK → Users
        [UploadedAt]    DATETIME2                       NOT NULL    DEFAULT SYSDATETIME(),
        [Category]      NVARCHAR(50)                    NULL,       -- 'Contract', 'Evidence', 'Court Order', etc.

        CONSTRAINT [PK_Documents]           PRIMARY KEY CLUSTERED ([DocumentID]),
        CONSTRAINT [FK_Documents_Cases]     FOREIGN KEY ([CaseID])
                                            REFERENCES [dbo].[Cases]([CaseID])
                                            ON DELETE CASCADE,
        CONSTRAINT [FK_Documents_Users]     FOREIGN KEY ([UploadedBy])
                                            REFERENCES [dbo].[Users]([UserID])
    );
END
GO

-- ============================================================
-- 7. INVOICES
-- Billing records linked to Cases and Clients
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Invoices]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Invoices]
    (
        [InvoiceID]     INT              IDENTITY(1,1)  NOT NULL,
        [CaseID]        INT                             NOT NULL,
        [ClientID]      INT                             NOT NULL,
        [Amount]        DECIMAL(12,2)                   NOT NULL,
        [IssuedDate]    DATE                            NOT NULL    DEFAULT CAST(SYSDATETIME() AS DATE),
        [DueDate]       DATE                            NOT NULL,
        [Status]        NVARCHAR(20)                    NOT NULL    DEFAULT 'Pending',
        [Notes]         NVARCHAR(MAX)                   NULL,

        CONSTRAINT [PK_Invoices]            PRIMARY KEY CLUSTERED ([InvoiceID]),
        CONSTRAINT [FK_Invoices_Cases]      FOREIGN KEY ([CaseID])
                                            REFERENCES [dbo].[Cases]([CaseID]),
        CONSTRAINT [FK_Invoices_Clients]    FOREIGN KEY ([ClientID])
                                            REFERENCES [dbo].[Clients]([ClientID]),
        CONSTRAINT [CK_Invoices_Amount]     CHECK  ([Amount] >= 0),
        CONSTRAINT [CK_Invoices_Status]     CHECK  ([Status] IN ('Pending', 'Paid', 'Overdue', 'Cancelled')),
        CONSTRAINT [CK_Invoices_Dates]      CHECK  ([DueDate] >= [IssuedDate])
    );
END
GO

-- ============================================================
-- INDEXES — Optimize frequent queries
-- ============================================================

-- Fast login lookup
CREATE NONCLUSTERED INDEX [IX_Users_Username]
    ON [dbo].[Users]([Username])
    WHERE [IsActive] = 1;
GO

-- Cases by status (dashboard filters)
CREATE NONCLUSTERED INDEX [IX_Cases_Status]
    ON [dbo].[Cases]([Status])
    INCLUDE ([CaseNumber], [Title], [ClientID], [LawyerID]);
GO

-- Upcoming hearings
CREATE NONCLUSTERED INDEX [IX_Hearings_Date]
    ON [dbo].[Hearings]([HearingDate])
    INCLUDE ([CaseID], [Location]);
GO

-- Invoices by status (billing dashboard)
CREATE NONCLUSTERED INDEX [IX_Invoices_Status]
    ON [dbo].[Invoices]([Status])
    INCLUDE ([CaseID], [ClientID], [Amount], [DueDate]);
GO

-- ============================================================
-- SEED DATA — Default admin account
-- Password: "Admin@123" (you will hash this in C# before inserting)
-- This is a placeholder; replace the hash with a real BCrypt hash at runtime
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Username] = 'admin')
BEGIN
    INSERT INTO [dbo].[Users] ([Name], [Username], [PasswordHash], [Email], [Role])
    VALUES (N'System Administrator', N'admin', N'REPLACE_WITH_BCRYPT_HASH', N'admin@lawfirm.local', N'Admin');
END
GO

PRINT '✅ LawFirmDB schema created successfully.';
GO
