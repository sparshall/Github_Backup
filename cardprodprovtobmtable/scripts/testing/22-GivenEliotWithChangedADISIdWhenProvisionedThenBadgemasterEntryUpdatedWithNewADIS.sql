use [BadgeMasterDB]
GO

-- id to provision 
DECLARE @uid_id_no int = 1673701973;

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


PRINT 'Test 21:, uid_id_no=' + CAST(@uid_id_no AS VARCHAR)

-- loads source tables (some are effective dated) ASSUMPTION: un_id_no is always reliable for MAX() or use un_orig_dt?
INSERT INTO dbo.bgt_ida_uid_name SELECT * FROM dbo.test_ida_uid_name WHERE un_id_no = (SELECT MAX( x.un_id_no ) FROM dbo.test_ida_uid_name x WHERE x.un_uid_id_no = @uid_id_no )
INSERT INTO dbo.bgt_ida_uid_ssn SELECT * FROM dbo.test_ida_uid_ssn WHERE uss_id_no = (SELECT MAX( x.uss_id_no ) FROM dbo.test_ida_uid_ssn x WHERE x.uss_uid_id_no = @uid_id_no )

SET IDENTITY_INSERT dbo.bgt_person_ids ON
INSERT INTO dbo.bgt_person_ids (pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt) SELECT pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt FROM dbo.test_bgt_person_ids WHERE pid_uid = @uid_id_no AND pid_id_type <> 'BMID'
SET IDENTITY_INSERT dbo.bgt_person_ids OFF
SET IDENTITY_INSERT dbo.bgt_person_attributes ON
INSERT INTO dbo.bgt_person_attributes (pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot) SELECT pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot FROM dbo.test_bgt_person_attributes WHERE pat_uid = @uid_id_no
SET IDENTITY_INSERT dbo.bgt_person_attributes OFF

-- confirm source **** DON'T EMIT SSN ****
SELECT * FROM dbo.bgt_ida_uid_name order by 1
SELECT * FROM dbo.bgt_ida_uid_ssn order by 1
SELECT * FROM dbo.bgt_idt_workday_worker_core_stage order by 1
SELECT * FROM dbo.bgt_person_ids order by 1
SELECT * FROM dbo.bgt_person_attributes order by 1

-- execute provisioning
DECLARE @result int
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
select * from dbo.BadgeMaster order by 1

-- update adis id
UPDATE dbo.bgt_person_ids SET pid_username = '5550444' where pid_uid = @uid_id_no AND pid_id_type = 'ELID'


EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]

EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create] 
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

