--
-- removes triggers on badgemaster and badgemaster_contractor tables
-- 

USE [Student_Info]
GO

DROP TRIGGER [dbo].[tr_bm_contractor_insert]
GO

DROP TRIGGER [dbo].[tr_bm_contractor_update]
GO

DROP TRIGGER [dbo].[tr_badgemaster_instead_ins]
GO

DROP TRIGGER [dbo].[tr_badgemaster_update]
GO

