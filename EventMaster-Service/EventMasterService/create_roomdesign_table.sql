-- Creates the table used by `/stalldesign/Index/{bookingId}` to persist a room layout.
-- Layout payload is stored as serialized JSON in `JsonLayout`.
--
-- Run once in SQL Server (dbo schema assumed).

IF OBJECT_ID('dbo.roomdesign', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.roomdesign
    (
        DesignId UNIQUEIDENTIFIER NOT NULL,
        AllocationId UNIQUEIDENTIFIER NOT NULL,
        JsonLayout NVARCHAR(MAX) NOT NULL,
        ModifiedOn DATETIME2 NOT NULL CONSTRAINT DF_roomdesign_ModifiedOn DEFAULT (SYSUTCDATETIME())
    );

    -- One design per booking (AllocationId).
    CREATE UNIQUE INDEX UX_roomdesign_AllocationId ON dbo.roomdesign(AllocationId);
END

