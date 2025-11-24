-- 
-- backup badgemaster and badgemaster_contractor for quick rollback
--
USE [Student_Info]
GO

SELECT * INTO dbo.badgemaster_bck_20240321 FROM dbo.BadgeMaster
SELECT * INTO dbo.badgemaster_Contractor_bck_20240321 FROM dbo.BadgeMaster_Contractor

select	( select count(*) from dbo.BadgeMaster ) SourceBadgeMaster,
		( select count(*) from dbo.badgemaster_bck_20240321 ) BackupBadgeMaster,
		( select count(*) from dbo.BadgeMaster_Contractor ) BadgeMasterContractor,
		( select count(*) from dbo.badgemaster_Contractor_bck_20240321 ) BackupBadgeMasterContactor

