-- Update UNC Picture File Name in BadgeMaster and BadgeMaster_Contractor
-- Changes 
--		"\\sisdb.wustl.edu\Pictures\QW\wubadge\20021106\13281000.JPG"
-- to	"\\files.wustl.edu\Shares\CARD\BadgeMaster\Prod\QW\wubadge\20021106\13281000.JPG"
--
--
-- ****** VERIFY PATH BEFORE RUNNING *****
-- ****** MUST DROP OR DISABLE TRIGGERS ON BADGEMASTER AND BADGEMASTER_CONTRACTOR
-- 
USE [Student_Info]

BEGIN TRANSACTION
UPDATE dbo.BadgeMaster SET UNCPictureFileName = REPLACE(UNCPictureFileName, '\\sisdb.wustl.edu\Pictures\','\\files.wustl.edu\Shares\CARD\BadgeMaster\Prod\') WHERE UNCPictureFileName LIKE '%sisdb%'
UPDATE dbo.BadgeMaster_Contractor SET UNCPictureFileName = REPLACE(UNCPictureFileName, '\\sisdb.wustl.edu\Pictures\','\\files.wustl.edu\Shares\CARD\BadgeMaster\Prod\') WHERE UNCPictureFileName LIKE '%sisdb%'
-- commit
-- rollback

--select top 1000 * from dbo.BadgeMaster order by 1 desc
--select top 1000 * from dbo.BadgeMaster_Contractor order by 1 desc








