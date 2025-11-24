use [BadgeMasterDB]
GO

-- employee to provision
DECLARE @employeeId int = 512343;

-- test prerequsites: (unprovisioned worker)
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

-- get identifiers
DECLARE @uid_id_no int;
SET @uid_id_no = (SELECT pid_uid FROM dbo.test_bgt_person_ids WHERE pid_id_type = 'HRID' AND pid_username = CAST( @employeeId AS VARCHAR))

PRINT 'Test 1: employeeId=' + CAST( @employeeId AS VARCHAR) + ', uid_id_no=' + CAST(@uid_id_no AS VARCHAR)

-- loads source tables (some are effective dated) ASSUMPTION: un_id_no is always reliable for MAX() or use un_orig_dt?
INSERT INTO dbo.bgt_ida_uid_name SELECT * FROM dbo.test_ida_uid_name WHERE un_id_no = (SELECT MAX( x.un_id_no ) FROM dbo.test_ida_uid_name x WHERE x.un_uid_id_no = @uid_id_no )
INSERT INTO dbo.bgt_ida_uid_ssn SELECT * FROM dbo.test_ida_uid_ssn WHERE uss_id_no = (SELECT MAX( x.uss_id_no ) FROM dbo.test_ida_uid_ssn x WHERE x.uss_uid_id_no = @uid_id_no )
INSERT INTO dbo.bgt_idt_workday_worker_core_stage SELECT * FROM dbo.test_idt_workday_worker_core_stage WHERE Worker_id = @employeeId

SET IDENTITY_INSERT dbo.bgt_person_ids ON
INSERT INTO dbo.bgt_person_ids (pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt) SELECT pid_id_no,pid_uid,pid_id_type,pid_username,pid_is_primary,pid_create_dt FROM dbo.test_bgt_person_ids WHERE pid_uid = @uid_id_no and pid_id_type <> 'BMID'
SET IDENTITY_INSERT dbo.bgt_person_ids OFF
SET IDENTITY_INSERT dbo.bgt_person_attributes ON
INSERT INTO dbo.bgt_person_attributes (pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot) SELECT pat_id_no,pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl, pat_stdt_prime_div,pat_enroll_status,pat_is_ac_stdt_eligible, pat_primary_role, pat_is_eliot FROM dbo.test_bgt_person_attributes WHERE pat_uid = @uid_id_no
SET IDENTITY_INSERT dbo.bgt_person_attributes OFF

-- confirm source **** DON'T EMIT SSN ****
--SELECT * FROM dbo.bgt_ida_uid_name order by 1
--SELECT [uss_id_no],[uss_uid_id_no],[uss_obsolete],[uss_original],[uss_override],[uss_sor_source_id],[uss_orig_dt],[uss_maint_dt],[uss_last_chg_id],[uss_last_chg_batch_id] FROM dbo.bgt_ida_uid_ssn order by 1
--SELECT Worker_Id,Universal_Id,Legacy_Employee_Id,NamePrefix,FirstName,PreferredFirstName,MiddleName,LastName,NameSuffix,ReportingName,BirthDate,WorkerType,WorkerStatus,WorkerPrimaryPositionType,EmployeeType,RetireeIndicator,SuppressExchange,OptOutTotalDirectoryInfo,OptOutEmailVisibleDirectory,EmailAddress,EmailRoutingAddress,PhoneNumber,FaxNumber,Campus,CampusMailstop,ManagerWorkerId,SupervisoryOrganizationId,SupervisoryOrganizationName,JobCode,JobStatus,JobEffectiveDate,JobEndDate,BusinessTitle,JobTitle,BuildingNumber,BuildingName,FloorNumber,RoomNumber,AddressLine1,AddressLine2,AddressLine3,AddressLine4,City,StateProvinceCode,PostalCode,CountryCode,isCurrentEmployee,isEmeritus,CostCenterHierarchyRollup,AcademicUnit_ID,AppointmentIdentifier,TrackType,TotalFTE,isManager,SupOrgArray,Former_ManagerWorkerId,Former_CCHRU,Former_AU,NonCurrentEmployeeDate,CampusAffiliation,SchoolAffiliation,DepartmentAffiliation FROM dbo.bgt_idt_workday_worker_core_stage order by 1
--SELECT * FROM dbo.bgt_person_ids order by 1
--SELECT * FROM dbo.bgt_person_attributes order by 1

-- execute provisioning
DECLARE @result int
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_update_card_status]
select * from dbo.BadgeMaster order by 1

-- update name
UPDATE dbo.bgt_ida_uid_name SET un_first_name = 'Changed' where un_uid_id_no = @uid_id_no 
UPDATE dbo.bgt_idt_workday_worker_core_stage SET FirstName = 'Changed' where Worker_ID = @employeeId

-- execute provisioning again
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_backfill_badgemasterid_to_people] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_create] 
EXECUTE @result = [dbo].[bgp_idap_prov_trans_bm_apply] 
EXECUTE @result = [dbo].[bgp_update_card_status]
GO

-- show results
select * from dbo.bgt_ida_reg_batch order by 1
select * from dbo.bgt_ida_prov_trans_badgemaster order by 1
select * from dbo.bgt_card_status_update_log order by 1
select * from dbo.bgt_person_ids order by 1
select * from dbo.BadgeMaster order by 1
GO