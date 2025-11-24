use [BadgeMasterDB]
GO

-- employee to provision
DECLARE @employeeId int = 338570;

-- ********
-- test prerequsites: Test2A
-- ********

-- clear working and log tables
TRUNCATE TABLE dbo.bgt_ida_reg_batch;
TRUNCATE TABLE dbo.bgt_ida_prov_trans_badgemaster;
TRUNCATE TABLE dbo.bgt_card_status_update_log;

-- get identifiers
DECLARE @uid_id_no int;
SET @uid_id_no = (SELECT pid_uid FROM dbo.test_bgt_person_ids WHERE pid_id_type = 'HRID' AND pid_username = CAST( @employeeId AS VARCHAR))

PRINT 'Test 1: employeeId=' + CAST( @employeeId AS VARCHAR) + ', uid_id_no=' + CAST(@uid_id_no AS VARCHAR)

-- execute provisioning
DECLARE @result int
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
GO

-- show results
select * from dbo.bgt_ida_reg_batch order by 1
select * from dbo.bgt_ida_prov_trans_badgemaster order by 1
select * from dbo.bgt_card_status_update_log order by 1
select * from dbo.bgt_person_ids order by 1
select * from dbo.BadgeMaster order by 1

GO