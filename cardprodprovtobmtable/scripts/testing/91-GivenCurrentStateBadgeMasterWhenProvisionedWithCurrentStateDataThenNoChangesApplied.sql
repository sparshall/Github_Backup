--use [BadgeMasterDB]
--GO

---- test prerequsites: (unprovisioned student)
TRUNCATE TABLE dbo.BadgeMaster;
TRUNCATE TABLE dbo.BadgeMaster_Contractor;
TRUNCATE TABLE dbo.badgemaster_med;
--GO


---- clear source tables
--TRUNCATE TABLE dbo.bgt_ac_student_eligible
--TRUNCATE TABLE dbo.bgt_ida_uid_name;
--TRUNCATE TABLE dbo.bgt_ida_uid_ssn; 
--TRUNCATE TABLE dbo.bgt_idt_workday_worker_core_stage;
--TRUNCATE TABLE dbo.bgt_person_attributes;
--TRUNCATE TABLE dbo.bgt_person_ids;
--TRUNCATE TABLE dbo.bgt_wupeopleid_xref;
--GO

---- clear working and log tables
--TRUNCATE TABLE dbo.bgt_ida_reg_batch;
--TRUNCATE TABLE dbo.bgt_ida_prov_trans_badgemaster;
--TRUNCATE TABLE dbo.bgt_card_status_update_log;
--GO


--DISABLE TRIGGER BadgeMaster.BadgeMasterReplicationTrigger ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_update ON dbo.BadgeMaster
--GO
--SET IDENTITY_INSERT dbo.BadgeMaster ON
--INSERT INTO dbo.BadgeMaster ( [IdentNo] ,[CardId] ,[LastName] ,[FirstName] ,[Title] ,[CardType] ,[CardStatus] ,[LostCardCode] ,[LCCChangeDate] ,[RecordCreateDate] ,[BatchMaintDate] ,[OnLineMaintDate] ,[ChangedBy] ,[CardCreateDate] ,[ExpirationDate] ,[OriginalStudentId] ,[TypeStudent] ,[StudentId] ,[StudentStatus] ,[StudentPrimeDiv] ,[TypeEmployee] ,[EmployeeStatus] ,[FacultyStaffDept] ,[Affiliation] ,[PictureFileName] ,[Flag1] ,[Flag2] ,[Flag3] ,[EmpID] ,[IDonCard] ,[LCConCard] ,[PrimaryRole] ,[NationalID] ,[BadgeMasterID] ,[UsingBMID] ,[CardIDChangeDt] ,[NameChangeDt] ,[ADISIDChangeDt] ,[EmpIDChangeDt] ,[StudentIdChangeDt] ,[BMSyncDate] ,[BMSyncStatus] ,[BMObsolete] ,[BMCardSource] ,[IDAChangeDt] ,[IDAChangeUID] ,[ADISID] ,[altFirstName] ,[altMiddleName] ,[ADISRelation] ,[MedRecordId] ,[BMCardSourceOverride] ,[BMCardSourceChangeDt] ,[EliotFormattedName] ,[EliotFormattedNameChangeDt] ,[Organization] ,[Telephone] ,[RequestorLastName] ,[RequestorFirstName] ,[RequestorOrganization] ,[RequestorTelephone] ,[AccessRequested] ,[ExpirationChangeDt] ,[OrganizationChangeDt] ,[FirstNamePrefSub] ,[FullNameofRecord] ,[MedicalBadgeNumber] ,[MedicalIssueCount] ,[MedicalBadgeEnabled] ,[MedicalLastChangedDate] ,[UNCPictureFileName] ,[CloudCardDownloadDt] ) SELECT [IdentNo] ,[CardId] ,[LastName] ,[FirstName] ,[Title] ,[CardType] ,[CardStatus] ,[LostCardCode] ,[LCCChangeDate] ,[RecordCreateDate] ,[BatchMaintDate] ,[OnLineMaintDate] ,[ChangedBy] ,[CardCreateDate] ,[ExpirationDate] ,[OriginalStudentId] ,[TypeStudent] ,[StudentId] ,[StudentStatus] ,[StudentPrimeDiv] ,[TypeEmployee] ,[EmployeeStatus] ,[FacultyStaffDept] ,[Affiliation] ,[PictureFileName] ,[Flag1] ,[Flag2] ,[Flag3] ,[EmpID] ,[IDonCard] ,[LCConCard] ,[PrimaryRole] ,[NationalID] ,[BadgeMasterID] ,[UsingBMID] ,[CardIDChangeDt] ,[NameChangeDt] ,[ADISIDChangeDt] ,[EmpIDChangeDt] ,[StudentIdChangeDt] ,[BMSyncDate] ,[BMSyncStatus] ,[BMObsolete] ,[BMCardSource] ,[IDAChangeDt] ,[IDAChangeUID] ,[ADISID] ,[altFirstName] ,[altMiddleName] ,[ADISRelation] ,[MedRecordId] ,[BMCardSourceOverride] ,[BMCardSourceChangeDt] ,[EliotFormattedName] ,[EliotFormattedNameChangeDt] ,[Organization] ,[Telephone] ,[RequestorLastName] ,[RequestorFirstName] ,[RequestorOrganization] ,[RequestorTelephone] ,[AccessRequested] ,[ExpirationChangeDt] ,[OrganizationChangeDt] ,[FirstNamePrefSub] ,[FullNameofRecord] ,[MedicalBadgeNumber] ,[MedicalIssueCount] ,[MedicalBadgeEnabled] ,[MedicalLastChangedDate] ,[UNCPictureFileName] ,[CloudCardDownloadDt] FROM [dbo].[test_BadgeMaster]
--SET IDENTITY_INSERT dbo.BadgeMaster OFF
--GO

----ENABLE TRIGGER BadgeMaster.BadgeMasterReplicationTrigger ON dbo.BadgeMaster
----GO
--ENABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--ENABLE TRIGGER BadgeMaster.tr_badgemaster_update ON dbo.BadgeMaster
--GO
----SET IDENTITY_INSERT dbo.BadgeMaster_Med ON
----INSERT INTO dbo.BadgeMaster_Med SELECT * FROM dbo.test_badgemaster_Med
----SET IDENTITY_INSERT dbo.BadgeMaster_Med OFF
--INSERT INTO dbo.bgt_ac_student_eligible SELECT * FROM dbo.test_bgt_ac_student_eligible
--INSERT INTO dbo.bgt_ida_uid_name SELECT * FROM dbo.test_bgt_ida_uid_name 
--INSERT INTO dbo.bgt_ida_uid_ssn SELECT * FROM dbo.test_bgt_ida_uid_ssn
--INSERT INTO dbo.bgt_idt_workday_worker_core_stage SELECT * FROM dbo.test_bgt_idt_workday_worker_core_stage
----INSERT INTO dbo.bgt_medicalbadgeimport SELECT * FROM dbo.test_bgt_medicalbadgeimport
--SET IDENTITY_INSERT dbo.bgt_person_attributes ON
--INSERT INTO dbo.bgt_person_attributes (pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot) SELECT pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot FROM dbo.test_bgt_person_attributes 
--SET IDENTITY_INSERT dbo.bgt_person_attributes OFF

--SET IDENTITY_INSERT dbo.bgt_person_ids ON
--INSERT INTO dbo.bgt_person_ids (pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt) SELECT pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt FROM dbo.test_bgt_person_ids --WHERE pid_id_type <> 'BMID'
--SET IDENTITY_INSERT dbo.bgt_person_ids OFF

--SET IDENTITY_INSERT dbo.bgt_wupeopleid_xref ON
--INSERT INTO dbo.bgt_wupeopleid_xref (xrefid, wuPeopleId, primaryRole, hrId, sisId, adisId) SELECT xrefid, wuPeopleId, primaryRole, hrId, sisId, adisId FROM dbo.test_bgt_wupeopleid_xref
--SET IDENTITY_INSERT dbo.bgt_wupeopleid_xref OFF

---- execute provisioning
DECLARE @result int
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create]
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]

-- commit

----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create]
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
----EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
----EXECUTE @result = [dbo].[bgp_update_card_status]
--select  '1:' as Phase,
--	   ( select count(*) from dbo.BadgeMaster ) as CountInBadgeMaster,
--	   ( select count(*) from dbo.bgt_ida_reg_batch ) as CountOfBatch,
--	   ( select count(*) from dbo.bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
----EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create]
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
----EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
----EXECUTE @result = [dbo].[bgp_update_card_status]
----select  '2:' as Phase,
----	   ( select count(*) from dbo.BadgeMaster ) as CountInBadgeMaster,
----	   ( select count(*) from dbo.bgt_ida_reg_batch ) as CountOfBatch,
----	   ( select count(*) from dbo.bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
----EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_el_create]
----EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
----EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
----EXECUTE @result = [dbo].[bgp_update_card_status]
----select  '3:' as Phase,
----	   ( select count(*) from dbo.BadgeMaster ) as CountInBadgeMaster,
----	   ( select count(*) from dbo.bgt_ida_reg_batch ) as CountOfBatch,
----	   ( select count(*) from dbo.bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

---- show results
----select top 100 * from dbo.bgt_ida_reg_batch order by 1
----select * from dbo.bgt_ida_prov_trans_badgemaster order by 1
----select top 100 * from dbo.bgt_card_status_update_log order by 1
----select top 100 * from dbo.BadgeMaster order by 1
--GO

--select * 
--from dbo.bgt_ida_prov_trans_badgemaster 
--WHERE ptbm_action = 'UPDATENAME'
--order by 1


-- before, _2 is after 1st create/apply cycle, _3 is 2nd, etc, etc.
--SELECT * INTO dbo.badgemaster_bck_20240319_3 FROM dbo.BadgeMaster
--SELECT * INTO dbo.badgemaster_Contractor_bck_20240319_3 FROM dbo.BadgeMaster_Contractor

select	ptbm_last_chg_batch_id, 
		ptbm_action, 
		ptbm_status, 
		count(*) 
from	dbo.bgt_ida_prov_trans_badgemaster
group by ptbm_last_chg_batch_id, ptbm_action, ptbm_status
order by 1 

select  
	   ( select count(*) from dbo.BadgeMaster ) as CountInBadgeMaster,
	   ( select count(*) from dbo.bgt_ida_reg_batch ) as CountOfBatch,
	   ( select count(*) from dbo.bgt_ida_prov_trans_badgemaster ) as CountOfTransactions

select top 100 * from bgt_ida_prov_trans_badgemaster order by 1 desc

select top 100 * from BadgeMaster order by 1 desc


----select cardstatus, count(*) from BadgeMaster group by CardStatus
----select cardstatus, count(*) from test_BadgeMaster group by CardStatus



