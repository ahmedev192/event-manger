/*
  Enlarge the stall "room" (inches) for testing the room designer.

  stallmaster.stallsize1 = width (W), stallsize2 = depth (D)
  Linked via: stallbooking.stallid -> stallmaster.stallid

  Use the SAME database as EventPortal appsettings.json -> ConnectionStrings:DefaultConnection

  ---------------------------------------------------------------------------
  YOU DO NOT NEED TO KNOW ANY GUID IF YOU USE OPTION A BELOW.
  ---------------------------------------------------------------------------

  • OPTION A — Select the whole "OPTION A" block (from DECLARE down to the end
    of that batch) and press F5. It picks the *most recent* stall booking and
    enlarges that stall.

  • OPTION B — Run to see a table of bookingid + booking code + stall sizes.
    Copy a bookingid from the grid if you need a specific booking.

  • OPTION C — Paste one bookingid you copied from OPTION B or from your browser
    URL: /stalldesign/Index/{that-guid-here}
*/

SET NOCOUNT ON;

/* ###########################  OPTION A  ##################################
   Easiest: enlarges the stall used by the NEWEST booking (by bookingdate).
   Highlight from here down to the next GO line, then Execute (F5).
   ########################################################################## */

DECLARE @WidthInches BIGINT = 240;   -- room width inches (e.g. 20 ft)
DECLARE @DepthInches BIGINT = 192;   -- room depth inches (e.g. 16 ft)

DECLARE @BookingId UNIQUEIDENTIFIER = (
    SELECT TOP (1) sb.bookingid
    FROM dbo.stallbooking AS sb
    ORDER BY sb.bookingdate DESC
);

IF @BookingId IS NULL
BEGIN
    RAISERROR ('stallbooking has no rows — create a stall booking in the app first.', 16, 1);
    RETURN;
END;

UPDATE sm
SET
    sm.stallsize1 = @WidthInches,
    sm.stallsize2 = @DepthInches,
    sm.stallsize   = CONCAT(CAST(@WidthInches AS VARCHAR(20)), ' x ', CAST(@DepthInches AS VARCHAR(20)), ' in (test)')
FROM dbo.stallmaster AS sm
INNER JOIN dbo.stallbooking AS sb ON sb.stallid = sm.stallid
WHERE sb.bookingid = @BookingId;

IF @@ROWCOUNT = 0
BEGIN
    RAISERROR ('Update failed: booking not linked to stallmaster (check stallid).', 16, 1);
    RETURN;
END;

SELECT
    N'OPTION A updated this booking → open room design with this URL (replace portal host):' AS hint,
    sb.bookingid,
    sb.bookingcode,
    sm.stallno,
    sm.stallsize1 AS roomWidthInches,
    sm.stallsize2 AS roomDepthInches
FROM dbo.stallbooking AS sb
INNER JOIN dbo.stallmaster AS sm ON sm.stallid = sb.stallid
WHERE sb.bookingid = @BookingId;

PRINT N'Done. In the browser go to: /stalldesign/Index/<paste bookingid from results above>';
GO

/* ###########################  OPTION B  ##################################
   List recent bookings — copy bookingid from the result grid if you want.
   Highlight from SELECT to GO, Execute.
   ########################################################################## */

SELECT TOP (50)
    sb.bookingid,
    sb.bookingcode,
    sb.bookingdate,
    sm.stallno,
    sm.stallsize1 AS currentWidthIn,
    sm.stallsize2 AS currentDepthIn
FROM dbo.stallbooking AS sb
INNER JOIN dbo.stallmaster AS sm ON sm.stallid = sb.stallid
ORDER BY sb.bookingdate DESC;
GO

/* ###########################  OPTION C  ##################################
   Paste ONE bookingid from OPTION B (or from URL), then run this block only.
   ########################################################################## */

DECLARE @BookingIdPick UNIQUEIDENTIFIER = NULL;  /* e.g. 'AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE' */

DECLARE @W BIGINT = 240;
DECLARE @D BIGINT = 192;

IF @BookingIdPick IS NULL
BEGIN
    PRINT N'OPTION C: Edit the script — set @BookingIdPick to a GUID from OPTION B, then run this block again.';
    RETURN;
END;

UPDATE sm
SET
    sm.stallsize1 = @W,
    sm.stallsize2 = @D,
    sm.stallsize   = CONCAT(CAST(@W AS VARCHAR(20)), ' x ', CAST(@D AS VARCHAR(20)), ' in (test)')
FROM dbo.stallmaster AS sm
INNER JOIN dbo.stallbooking AS sb ON sb.stallid = sm.stallid
WHERE sb.bookingid = @BookingIdPick;

SELECT sb.bookingid, sm.stallsize1, sm.stallsize2 FROM dbo.stallbooking sb
INNER JOIN dbo.stallmaster sm ON sm.stallid = sb.stallid WHERE sb.bookingid = @BookingIdPick;
GO

/*
  Resize by stall only (every booking on that stall):
  DECLARE @StallId UNIQUEIDENTIFIER = '...';
  UPDATE dbo.stallmaster SET stallsize1 = 240, stallsize2 = 192, stallsize = '240 x 192 in (test)'
  WHERE stallid = @StallId;
*/
