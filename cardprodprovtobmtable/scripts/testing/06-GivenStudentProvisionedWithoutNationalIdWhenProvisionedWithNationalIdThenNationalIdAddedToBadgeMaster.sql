-- FAILED

USE [BadgeMasterDB]
GO

-- student to provision (not a student-worker)
DECLARE @studentId int = 466170;
DECLARE @employeeId int = 389731;

-- test prerequsites: (unprovisioned student)
TRUNCATE TABLE dbo.BadgeMaster;
TRUNCATE TABLE dbo.BadgeMaster_Contractor;

-- clear source tables
TRUNCATE TABLE dbo.bgt_ac_student_eligible
TRUNCATE TABLE dbo.bgt_ida_uid_name;
TRUNCATE TABLE dbo.bgt_ida_uid_ssn;
TRUNCATE TABLE dbo.bgt_idt_workday_worker_core_stage;
TRUNCATE TABLE dbo.bgt_person_attributes;
TRUNCATE TABLE dbo.bgt_person_ids;
TRUNCATE TABLE dbo.bgt_wupeopleid_xref;

-- clear working and log tables
TRUNCATE TABLE dbo.bgt_ida_reg_batch;
TRUNCATE TABLE dbo.bgt_ida_prov_trans_badgemaster;
TRUNCATE TABLE dbo.bgt_card_status_update_log;

DECLARE @uid_id_no int;
SET @uid_id_no = (SELECT pid_uid FROM dbo.test_bgt_person_ids WHERE pid_id_type = 'SISID' AND pid_username = STR( @studentId, 6, 0) )

PRINT 'Test 1: studentId=' + CAST( @studentId AS VARCHAR) + ', uid_id_no=' + CAST(@uid_id_no AS VARCHAR)
--GO
--DISABLE TRIGGER BadgeMaster.BadgeMasterReplicationTrigger ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_update ON dbo.BadgeMaster
--GO

SET IDENTITY_INSERT dbo.BadgeMaster ON
INSERT INTO dbo.BadgeMaster ( [IdentNo] ,[CardId] ,[LastName] ,[FirstName] ,[Title] ,[CardType] ,[CardStatus] ,[LostCardCode] ,[LCCChangeDate] ,[RecordCreateDate] ,[BatchMaintDate] ,[OnLineMaintDate] ,[ChangedBy] ,[CardCreateDate] ,[ExpirationDate] ,[OriginalStudentId] ,[TypeStudent] ,[StudentId] ,[StudentStatus] ,[StudentPrimeDiv] ,[TypeEmployee] ,[EmployeeStatus] ,[FacultyStaffDept] ,[Affiliation] ,[PictureFileName] ,[Flag1] ,[Flag2] ,[Flag3] ,[EmpID] ,[IDonCard] ,[LCConCard] ,[PrimaryRole] ,[NationalID] ,[BadgeMasterID] ,[UsingBMID] ,[CardIDChangeDt] ,[NameChangeDt] ,[ADISIDChangeDt] ,[EmpIDChangeDt] ,[StudentIdChangeDt] ,[BMSyncDate] ,[BMSyncStatus] ,[BMObsolete] ,[BMCardSource] ,[IDAChangeDt] ,[IDAChangeUID] ,[ADISID] ,[altFirstName] ,[altMiddleName] ,[ADISRelation] ,[MedRecordId] ,[BMCardSourceOverride] ,[BMCardSourceChangeDt] ,[EliotFormattedName] ,[EliotFormattedNameChangeDt] ,[Organization] ,[Telephone] ,[RequestorLastName] ,[RequestorFirstName] ,[RequestorOrganization] ,[RequestorTelephone] ,[AccessRequested] ,[ExpirationChangeDt] ,[OrganizationChangeDt] ,[FirstNamePrefSub] ,[FullNameofRecord] ,[MedicalBadgeNumber] ,[MedicalIssueCount] ,[MedicalBadgeEnabled] ,[MedicalLastChangedDate] ,[UNCPictureFileName] ,[CloudCardDownloadDt] ) SELECT [IdentNo] ,[CardId] ,[LastName] ,[FirstName] ,[Title] ,[CardType] ,[CardStatus] ,[LostCardCode] ,[LCCChangeDate] ,[RecordCreateDate] ,[BatchMaintDate] ,[OnLineMaintDate] ,[ChangedBy] ,[CardCreateDate] ,[ExpirationDate] ,[OriginalStudentId] ,[TypeStudent] ,[StudentId] ,[StudentStatus] ,[StudentPrimeDiv] ,[TypeEmployee] ,[EmployeeStatus] ,[FacultyStaffDept] ,[Affiliation] ,[PictureFileName] ,[Flag1] ,[Flag2] ,[Flag3] ,[EmpID] ,[IDonCard] ,[LCConCard] ,[PrimaryRole] ,[NationalID] ,[BadgeMasterID] ,[UsingBMID] ,[CardIDChangeDt] ,[NameChangeDt] ,[ADISIDChangeDt] ,[EmpIDChangeDt] ,[StudentIdChangeDt] ,[BMSyncDate] ,[BMSyncStatus] ,[BMObsolete] ,[BMCardSource] ,[IDAChangeDt] ,[IDAChangeUID] ,[ADISID] ,[altFirstName] ,[altMiddleName] ,[ADISRelation] ,[MedRecordId] ,[BMCardSourceOverride] ,[BMCardSourceChangeDt] ,[EliotFormattedName] ,[EliotFormattedNameChangeDt] ,[Organization] ,[Telephone] ,[RequestorLastName] ,[RequestorFirstName] ,[RequestorOrganization] ,[RequestorTelephone] ,[AccessRequested] ,[ExpirationChangeDt] ,[OrganizationChangeDt] ,[FirstNamePrefSub] ,[FullNameofRecord] ,[MedicalBadgeNumber] ,[MedicalIssueCount] ,[MedicalBadgeEnabled] ,[MedicalLastChangedDate] ,[UNCPictureFileName] ,[CloudCardDownloadDt] FROM [dbo].[test_BadgeMaster] 
	WHERE StudentId = @studentId
SET IDENTITY_INSERT dbo.BadgeMaster OFF
--GO
----ENABLE TRIGGER BadgeMaster.BadgeMasterReplicationTrigger ON dbo.BadgeMaster
----GO
--ENABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--ENABLE TRIGGER BadgeMaster.tr_badgemaster_update ON dbo.BadgeMaster
--GO


-- loads source tables (some are effective dated) ASSUMPTION: un_id_no is always reliable for MAX() or use un_orig_dt?
INSERT INTO dbo.bgt_ac_student_eligible SELECT * FROM dbo.test_bgt_ac_student_eligible where studentId = @studentId
INSERT INTO dbo.bgt_ida_uid_name SELECT * FROM dbo.test_bgt_ida_uid_name WHERE un_uid_id_no = @uid_id_no
INSERT INTO dbo.bgt_ida_uid_ssn SELECT * FROM dbo.test_bgt_ida_uid_ssn WHERE uss_uid_id_no = @uid_id_no
INSERT INTO dbo.bgt_idt_workday_worker_core_stage SELECT * FROM dbo.test_bgt_idt_workday_worker_core_stage where Worker_Id = @employeeID
SET IDENTITY_INSERT dbo.bgt_person_attributes ON
INSERT INTO dbo.bgt_person_attributes (pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot) SELECT pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot FROM dbo.test_bgt_person_attributes where pat_uid = @uid_id_no
SET IDENTITY_INSERT dbo.bgt_person_attributes OFF
INSERT INTO dbo.bgt_person_ids (pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt) SELECT pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt FROM dbo.test_bgt_person_ids where pid_uid = @uid_id_no
SET IDENTITY_INSERT dbo.bgt_wupeopleid_xref ON
INSERT INTO dbo.bgt_wupeopleid_xref (xrefid, wuPeopleId, primaryRole, hrId, sisId, adisId) SELECT xrefid, wuPeopleId, primaryRole, hrId, sisId, adisId FROM dbo.test_bgt_wupeopleid_xref where hrid = @employeeID
SET IDENTITY_INSERT dbo.bgt_wupeopleid_xref OFF


-- confirm source **** DON'T EMIT SSN ****
--SELECT * FROM dbo.bgt_ida_uid_name order by 1
--SELECT [uss_id_no],[uss_uid_id_no],[uss_obsolete],[uss_original],[uss_override],[uss_sor_source_id],[uss_orig_dt],[uss_maint_dt],[uss_last_chg_id],[uss_last_chg_batch_id] FROM dbo.bgt_ida_uid_ssn order by 1
--SELECT * FROM dbo.bgt_person_ids order by 1
--SELECT * FROM dbo.bgt_person_attributes order by 1

-- execute provisioning
DECLARE @result int
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select * from dbo.BadgeMaster order by 1

---- add national id
--INSERT INTO dbo.bgt_ida_uid_ssn SELECT * FROM dbo.test_ida_uid_ssn WHERE uss_id_no = (SELECT MAX( x.uss_id_no ) FROM dbo.test_ida_uid_ssn x WHERE x.uss_uid_id_no = @uid_id_no )

---- execute provisioning again
--EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
--EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
--EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
--EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
--EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
--EXECUTE @result = [dbo].[bgp_update_card_status]
--GO

---- show results
--select * from dbo.bgt_ida_reg_batch order by 1
--select * from dbo.bgt_ida_prov_trans_badgemaster order by 1
--select * from dbo.bgt_card_status_update_log order by 1
--select * from dbo.bgt_person_ids order by 1
--select * from dbo.BadgeMaster order by 1
--GO

select top 100 * from BadgeMaster 
SELECT TOP 100 * from test_badgemaster where StudentId = 466170

