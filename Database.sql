USE [TinyHouseDb]
GO

-- Enable ANSI_NULLS and QUOTED_IDENTIFIER for all objects
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

-- Create Users Table
CREATE TABLE [dbo].[Users] (
    [UserID] [int] IDENTITY(1,1) NOT NULL,
    [Username] [nvarchar](50) NOT NULL,
    [Email] [nvarchar](100) NOT NULL,
    [PasswordHash] [nvarchar](256) NOT NULL,
    [Fullname] [nvarchar](50) NULL,
    [IsActive] [bit] NOT NULL DEFAULT (1),
    [Role] [nvarchar](10) NOT NULL,
    [CreatedAt] [datetime] NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserID] ASC),
    CONSTRAINT [UQ_Users_Username] UNIQUE NONCLUSTERED ([Username] ASC),
    CONSTRAINT [UQ_Users_Email] UNIQUE NONCLUSTERED ([Email] ASC),
    CONSTRAINT [CK_Users_Role] CHECK ([Role] IN ('Tenant', 'Host', 'Admin'))
)
GO

-- Create TinyHouses Table
CREATE TABLE [dbo].[TinyHouses] (
    [TinyHouseID] [int] IDENTITY(1,1) NOT NULL,
    [OwnerID] [int] NOT NULL,
    [Name] [nvarchar](100) NOT NULL,
    [Location] [nvarchar](100) NOT NULL,
    [PricePerNight] [decimal](10, 2) NULL,
    [IsAvailable] [bit] NOT NULL DEFAULT (1),
    [IsPopular] [bit] NOT NULL DEFAULT (0),
    [ImageUrl] [nvarchar](255) NULL,
    [CreatedAt] [datetime] NOT NULL DEFAULT (GETDATE()),
    [Description] [nvarchar](max) NOT NULL DEFAULT (''),
    [City] [nvarchar](100) NOT NULL DEFAULT (''),
    [Region] [nvarchar](100) NOT NULL DEFAULT (''),
    [MaxGuests] [int] NOT NULL DEFAULT (2),
    [SizeSqm] [decimal](10, 2) NOT NULL DEFAULT (0),
    [BedCount] [int] NOT NULL DEFAULT (1),
    [BathroomCount] [int] NOT NULL DEFAULT (1),
    [HasKitchen] [bit] NOT NULL DEFAULT (0),
    [HasWifi] [bit] NOT NULL DEFAULT (0),
    [HasAirConditioner] [bit] NOT NULL DEFAULT (0),
    [HasGarden] [bit] NOT NULL DEFAULT (0),
    [Rating] [decimal](3, 2) NOT NULL DEFAULT (0),
    CONSTRAINT [PK_TinyHouses] PRIMARY KEY CLUSTERED ([TinyHouseID] ASC),
    CONSTRAINT [FK_TinyHouses_Users] FOREIGN KEY ([OwnerID]) REFERENCES [dbo].[Users] ([UserID]),
    CONSTRAINT [CK_TinyHouses_PricePerNight] CHECK ([PricePerNight] > 0)
)
GO

-- Create Reviews Table
CREATE TABLE [dbo].[Reviews] (
    [ReviewID] [int] IDENTITY(1,1) NOT NULL,
    [TinyHouseID] [int] NOT NULL,
    [UserID] [int] NOT NULL,
    [Rating] [int] NOT NULL,
    [CreatedAt] [datetime] NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Reviews] PRIMARY KEY CLUSTERED ([ReviewID] ASC),
    CONSTRAINT [FK_Reviews_TinyHouses] FOREIGN KEY ([TinyHouseID]) REFERENCES [dbo].[TinyHouses] ([TinyHouseID]),
    CONSTRAINT [FK_Reviews_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]),
    CONSTRAINT [CK_Reviews_Rating] CHECK ([Rating] BETWEEN 1 AND 5)
)
GO

-- Create Reservations Table
CREATE TABLE [dbo].[Reservations] (
    [ReservationID] [int] IDENTITY(1,1) NOT NULL,
    [UserID] [int] NOT NULL,
    [TinyHouseID] [int] NOT NULL,
    [StartDate] [date] NOT NULL,
    [EndDate] [date] NOT NULL,
    [Status] [nvarchar](20) NOT NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([ReservationID] ASC),
    CONSTRAINT [FK_Reservations_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]),
    CONSTRAINT [FK_Reservations_TinyHouses] FOREIGN KEY ([TinyHouseID]) REFERENCES [dbo].[TinyHouses] ([TinyHouseID]),
    CONSTRAINT [CK_ReservationStatus] CHECK ([Status] IN ('Pending', 'PaidAwaitingApproval', 'Approved', 'Cancelled', 'Rejected'))
)
GO

-- Create Payments Table
CREATE TABLE [dbo].[Payments] (
    [PaymentID] [int] IDENTITY(1,1) NOT NULL,
    [ReservationID] [int] NOT NULL,
    [Amount] [decimal](10, 2) NOT NULL,
    [PaymentDate] [datetime] NULL,
    [PaymentMethod] [nvarchar](15) NULL,
    [Status] [nvarchar](15) NULL,
    [CreatedAt] [datetime] NULL DEFAULT (GETDATE()),
    [UserID] [int] NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY CLUSTERED ([PaymentID] ASC),
    CONSTRAINT [FK_Payments_Reservations] FOREIGN KEY ([ReservationID]) REFERENCES [dbo].[Reservations] ([ReservationID]) ON DELETE CASCADE,
    CONSTRAINT [CK_Payments_Amount] CHECK ([Amount] > 0)
)
GO

-- Create Notifications Table
CREATE TABLE [dbo].[Notifications] (
    [NotificationID] [int] IDENTITY(1,1) NOT NULL,
    [UserID] [int] NOT NULL,
    [Title] [nvarchar](100) NOT NULL,
    [Message] [nvarchar](max) NOT NULL,
    [IsRead] [bit] NOT NULL DEFAULT (0),
    [CreatedAt] [datetime] NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([NotificationID] ASC),
    CONSTRAINT [FK_Notifications_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID])
)
GO

-- Create DeletedListingsLog Table
CREATE TABLE [dbo].[DeletedListingsLog] (
    [LogID] [int] IDENTITY(1,1) NOT NULL,
    [TinyHouseID] [int] NULL,
    [Name] [nvarchar](255) NULL,
    [Location] [nvarchar](500) NULL,
    [OwnerID] [int] NULL,
    [DeletedDate] [datetime] NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_DeletedListingsLog] PRIMARY KEY CLUSTERED ([LogID] ASC)
)
GO

-- Create Comments Table
CREATE TABLE [dbo].[Comments] (
    [CommentID] [int] IDENTITY(1,1) NOT NULL,
    [UserID] [int] NOT NULL,
    [TinyHouseID] [int] NOT NULL,
    [Star] [tinyint] NOT NULL,
    [CommentText] [nvarchar](500) NULL,
    [CreatedAt] [datetime] NOT NULL DEFAULT (SYSDATETIME()),
    [UpdatedAt] [datetime] NULL,
    CONSTRAINT [PK_Comments] PRIMARY KEY CLUSTERED ([CommentID] ASC),
    CONSTRAINT [FK_Comments_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]),
    CONSTRAINT [FK_Comments_TinyHouses] FOREIGN KEY ([TinyHouseID]) REFERENCES [dbo].[TinyHouses] ([TinyHouseID]),
    CONSTRAINT [CK_Comments_Star] CHECK ([Star] BETWEEN 1 AND 5)
)
GO

-- Create CommentAnswers Table
CREATE TABLE [dbo].[CommentAnswers] (
    [CommentAnswerID] [int] IDENTITY(1,1) NOT NULL,
    [UserID] [int] NOT NULL,
    [CommentID] [int] NOT NULL,
    [Answer] [nvarchar](500) NULL,
    [CreatedAt] [datetime] NOT NULL DEFAULT (SYSDATETIME()),
    [UpdatedAt] [datetime] NULL,
    CONSTRAINT [PK_CommentAnswers] PRIMARY KEY CLUSTERED ([CommentAnswerID] ASC),
    CONSTRAINT [FK_CommentAnswers_Users] FOREIGN KEY ([UserID]) REFERENCES [dbo].[Users] ([UserID]),
    CONSTRAINT [FK_CommentAnswers_Comments] FOREIGN KEY ([CommentID]) REFERENCES [dbo].[Comments] ([CommentID])
)
GO

-- Create Function: fn_CreateNotification
CREATE FUNCTION [dbo].[fn_CreateNotification] (
    @UserID INT,
    @Title NVARCHAR(100),
    @Message NVARCHAR(MAX)
)
RETURNS TABLE
AS
RETURN (
    SELECT TOP 1
        NotificationID,
        UserID,
        Title,
        Message,
        IsRead,
        CreatedAt
    FROM [dbo].[Notifications]
    WHERE UserID = @UserID
      AND Title = @Title
      AND Message = @Message
    ORDER BY CreatedAt DESC
)
GO

-- Create Function: fn_GetUnreadNotifications
CREATE FUNCTION [dbo].[fn_GetUnreadNotifications] (
    @UserID INT
)
RETURNS TABLE
AS
RETURN (
    SELECT TOP 1000
        NotificationID,
        Title,
        Message,
        CreatedAt
    FROM [dbo].[Notifications]
    WHERE UserID = @UserID
      AND IsRead = 0
    ORDER BY CreatedAt DESC
)
GO

-- Create Stored Procedure: GetReservationStatistics
CREATE PROCEDURE [dbo].[GetReservationStatistics]
    @StartDate DATE = NULL,
    @EndDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        COUNT(*) AS TotalReservations,
        SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingReservations,
        SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END) AS ApprovedReservations,
        SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledReservations,
        SUM(CASE WHEN Status = 'Rejected' THEN 1 ELSE 0 END) AS RejectedReservations,
        AVG(DATEDIFF(DAY, StartDate, EndDate)) AS AverageStayDuration,
        SUM(CASE 
                WHEN r.Status = 'Approved'
                THEN DATEDIFF(DAY, r.StartDate, r.EndDate) * t.PricePerNight
                ELSE 0
            END) AS TotalRevenue
    FROM [dbo].[Reservations] r
    INNER JOIN [dbo].[TinyHouses] t ON r.TinyHouseID = t.TinyHouseID
    WHERE (@StartDate IS NULL OR r.StartDate >= @StartDate)
      AND (@EndDate IS NULL OR r.EndDate <= @EndDate);
END
GO

-- Create Stored Procedure: GetHostIncomeReport
CREATE PROCEDURE [dbo].[GetHostIncomeReport]
    @HostId INT,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        t.TinyHouseID,
        t.Name AS HouseName,
        COUNT(r.ReservationID) AS TotalReservations,
        SUM(CASE WHEN r.Status = 'Approved' THEN 1 ELSE 0 END) AS CompletedReservations,
        SUM(CASE 
                WHEN r.Status = 'Approved'
                THEN DATEDIFF(DAY, r.StartDate, r.EndDate) * t.PricePerNight
                ELSE 0
            END) AS TotalIncome,
        AVG(CASE 
                WHEN r.Status = 'Approved'
                THEN DATEDIFF(DAY, r.StartDate, r.EndDate) * t.PricePerNight
                ELSE NULL
            END) AS AverageIncomePerReservation
    FROM [dbo].[TinyHouses] t
    LEFT JOIN [dbo].[Reservations] r ON t.TinyHouseID = r.TinyHouseID
    WHERE t.OwnerID = @HostId
      AND (@StartDate IS NULL OR r.StartDate >= @StartDate)
      AND (@EndDate IS NULL OR r.EndDate <= @EndDate)
    GROUP BY t.TinyHouseID, t.Name;
END
GO

-- Create Trigger: UpdateReservationStatus
CREATE TRIGGER [dbo].[UpdateReservationStatus]
ON [dbo].[Payments]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(Status)
    BEGIN
        UPDATE r
        SET r.Status = 
            CASE 
                WHEN i.Status = 'Completed' AND r.Status = 'Pending' THEN 'PaidAwaitingApproval'
                WHEN i.Status = 'Failed' AND r.Status = 'Pending' THEN 'Cancelled'
                ELSE r.Status
            END
        FROM [dbo].[Reservations] r
        INNER JOIN inserted i ON r.ReservationID = i.ReservationID
        INNER JOIN deleted d ON i.PaymentID = d.PaymentID
        WHERE i.Status <> d.Status;
    END
END
GO

-- Create Trigger: LogDeletedListings
CREATE TRIGGER [dbo].[LogDeletedListings]
ON [dbo].[TinyHouses]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[DeletedListingsLog] (
        TinyHouseID,
        Name,
        Location,
        OwnerID
    )
    SELECT 
        TinyHouseID,
        Name,
        Location,
        OwnerID
    FROM deleted;
END
GO

-- vw_Notifications
-- Purpose: Bildirimler tablosunun görünümü
CREATE VIEW dbo.vw_Notifications
AS
SELECT 
    NotificationID,
    UserID,
    Title,
    Message,
    IsRead,
    CreatedAt
FROM Notifications; 