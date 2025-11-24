-- 
-- removes triggers on badgemaster and badgemaster_contractor tables
-- for use while migrating data

USE [BadgeMasterDB]
GO

DISABLE TRIGGER [dbo].[tr_bm_contractor_insert] ON dbo.badgemaster_contractor
GO

DISABLE TRIGGER [dbo].[tr_bm_contractor_update] ON dbo.badgemaster_contractor
GO

DISABLE TRIGGER [dbo].[tr_badgemaster_instead_ins] ON dbo.badgemaster
GO

DISABLE TRIGGER [dbo].[tr_badgemaster_update] ON dbo.badgemaster
GO


--ENABLE TRIGGER [dbo].[tr_bm_contractor_insert] ON dbo.badgemaster_contractor
--GO

--ENABLE TRIGGER [dbo].[tr_bm_contractor_update] ON dbo.badgemaster_contractor
--GO

--ENABLE TRIGGER [dbo].[tr_badgemaster_instead_ins] ON dbo.badgemaster
--GO

--ENABLE TRIGGER [dbo].[tr_badgemaster_update] ON dbo.badgemaster
--GO

