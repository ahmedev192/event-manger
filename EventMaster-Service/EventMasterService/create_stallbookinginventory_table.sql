-- Creates `stallbookinginventory` table for persisting placed inventory items
-- from the room-design editor.
--
-- Columns:
--   id           : unique row identifier
--   bookingid   : stallbooking.bookingid (same as `roomdesign.AllocationId`)
--   inventoryid : inventorymaster.id
--   qty          : number of placed instances of this inventory item
--   itemprice    : item price copied from inventorymaster (expected to be same for each inventoryid)

IF OBJECT_ID('dbo.stallbookinginventory', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.stallbookinginventory
    (
        id UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_stallbookinginventory_id DEFAULT NEWID(),
        bookingid UNIQUEIDENTIFIER NOT NULL,
        inventoryid UNIQUEIDENTIFIER NOT NULL,
        qty INT NOT NULL,
        itemprice DECIMAL(18,2) NOT NULL,
        PRIMARY KEY (id)
    );

    CREATE UNIQUE INDEX UX_stallbookinginventory_bookingid_inventoryid
        ON dbo.stallbookinginventory(bookingid, inventoryid);
END

