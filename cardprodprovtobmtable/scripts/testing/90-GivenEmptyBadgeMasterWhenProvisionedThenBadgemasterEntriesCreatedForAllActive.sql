use [BadgeMasterDB]
GO

-- test prerequsites: (unprovisioned student)
TRUNCATE TABLE dbo.BadgeMaster;
TRUNCATE TABLE dbo.BadgeMaster_Contractor;

-- clear source tables
TRUNCATE TABLE dbo.bgt_ida_uid_name;
TRUNCATE TABLE dbo.bgt_ida_uid_ssn;
TRUNCATE TABLE dbo.bgt_idt_workday_worker_core_stage;
TRUNCATE TABLE dbo.bgt_person_attributes;
TRUNCATE TABLE dbo.bgt_person_ids;

-- clear working and log tables
TRUNCATE TABLE dbo.bgt_ida_reg_batch;
TRUNCATE TABLE dbo.bgt_ida_prov_trans_badgemaster;
TRUNCATE TABLE dbo.bgt_card_status_update_log;

-- load source tables
INSERT INTO dbo.bgt_ida_uid_name SELECT * FROM dbo.test_ida_uid_name WHERE un_id_no = (SELECT MAX( x.un_id_no ) FROM dbo.test_ida_uid_name x WHERE x.un_uid_id_no = test_ida_uid_name.un_uid_id_no )
INSERT INTO dbo.bgt_ida_uid_ssn SELECT * FROM dbo.test_ida_uid_ssn WHERE uss_id_no = (SELECT MAX( x.uss_id_no ) FROM dbo.test_ida_uid_ssn x WHERE x.uss_uid_id_no = test_ida_uid_ssn.uss_uid_id_no )
INSERT INTO dbo.bgt_idt_workday_worker_core_stage SELECT * FROM dbo.test_idt_workday_worker_core_stage 

SET IDENTITY_INSERT dbo.bgt_person_ids ON
INSERT INTO dbo.bgt_person_ids (pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt) SELECT pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt FROM dbo.test_bgt_person_ids WHERE pid_id_type <> 'BMID'
SET IDENTITY_INSERT dbo.bgt_person_ids OFF
SET IDENTITY_INSERT dbo.bgt_person_attributes ON
INSERT INTO dbo.bgt_person_attributes (pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot) SELECT pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot FROM dbo.test_bgt_person_attributes 
SET IDENTITY_INSERT dbo.bgt_person_attributes OFF

-- execute provisioning
DECLARE @result int
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select  '1:' as Phase,
	   ( select count(*) from BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select  '2:' as Phase,
	   ( select count(*) from BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select  '3:' as Phase,
	   ( select count(*) from BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select  '4:' as Phase,
	   ( select count(*) from BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select  '5:' as Phase,
	   ( select count(*) from BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select  '6:' as Phase,
	   ( select count(*) from BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

GO

-- show results
--select top 100 * from dbo.bgt_ida_reg_batch order by 1
--select top 100 * from dbo.bgt_ida_prov_trans_badgemaster order by 1
--select top 100 * from dbo.bgt_card_status_update_log order by 1
--select top 100 * from dbo.BadgeMaster order by 1
GO

select	ptbm_last_chg_batch_id, 
		ptbm_action, 
		count(*) 
from	dbo.bgt_ida_prov_trans_badgemaster
group by ptbm_last_chg_batch_id, ptbm_action
order by 1 





select top 100 * from dbo.bgt_ida_prov_trans_badgemaster order by 1



