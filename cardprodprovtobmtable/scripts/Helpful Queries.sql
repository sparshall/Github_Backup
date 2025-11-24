use [badgemasterdb]
GO

select
( select count(*) from bgt_wupeopleid_xref ) as bgt_wupeopleid_xref,
( select count(*) from bgt_ac_student_eligible ) as bgt_ac_student_eligible,
( select count(*) from bgt_ida_uid_name ) as bgt_ida_uid_name,
( select count(*) from bgt_ida_uid_ssn ) as bgt_ida_uid_ssn,
( select count(*) from bgt_idt_workday_worker_core_stage ) as bgt_idt_workday_worker_core_stage,
( select count(*) from bgt_person_attributes ) as bgt_person_attributes,
( select count(*) from bgt_person_ids ) as bgt_person_ids,
( select count(*) from bgt_medicalbadgeimport ) as bgt_medicalbadgeimport

,--select
( select count(*) from BadgeMaster ) as badgemaster,
( select count(*) from badgemaster_med) as badgemaster_med,
( select count(*) from BadgeMaster_Contractor ) as badgemaster_contractor

select
( select count(*) from bgt_replication_log) as replicationlog,
( select count(*) from bgt_provisioning_activity_log) as provisioning


select top 100 * from bgt_ac_student_eligible
select top 100 * from bgt_ida_uid_name
select top 100 * from bgt_ida_uid_ssn
select top 100 * from bgt_idt_workday_worker_core_stage
--select top 100 * from bgt_medicalbadgeimport
select top 100 * from bgt_person_attributes
select top 100 * from bgt_person_ids 
select top 100 * from bgt_wupeopleid_xref

--GO
--DISABLE TRIGGER BadgeMaster.BadgeMasterReplicationTrigger ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_badgemaster_update ON dbo.BadgeMaster
--GO
--DISABLE TRIGGER BadgeMaster.tr_bm_contractor_insert ON dbo.BadgeMaster_Contractor
--GO
--DISABLE TRIGGER BadgeMaster.tr_bm_contractor_update ON dbo.BadgeMaster_Contractor
--GO

--ENABLE TRIGGER BadgeMaster.BadgeMasterReplicationTrigger ON dbo.BadgeMaster
--GO
--ENABLE TRIGGER BadgeMaster.tr_badgemaster_instead_ins ON dbo.BadgeMaster
--GO
--ENABLE TRIGGER BadgeMaster.tr_badgemaster_update ON dbo.BadgeMaster
--GO
--ENABLE TRIGGER BadgeMaster.tr_bm_contractor_insert ON dbo.BadgeMaster_Contractor
--GO
--ENABLE TRIGGER BadgeMaster.tr_bm_contractor_update ON dbo.BadgeMaster_Contractor
--GO


--truncate table badgemaster
--truncate table badgemaster_contractor
--truncate table badgemaster_med

--truncate table bgt_wupeopleid_xref
--truncate table bgt_ac_student_eligible
--truncate table bgt_ida_uid_name
--truncate table bgt_ida_uid_ssn
--truncate table bgt_idt_workday_worker_core_stage
--truncate table bgt_medicalbadgeimport
--truncate table bgt_person_attributes
--truncate table bgt_person_ids

select	ptbm_last_chg_batch_id, 
		ptbm_action, 
		count(*) 
from	dbo.bgt_ida_prov_trans_badgemaster
group by ptbm_last_chg_batch_id, ptbm_action
order by 1 

select cardstatus, count(*) from BadgeMaster group by CardStatus
select cardstatus, count(*) from test_BadgeMaster group by CardStatus
select * from BadgeMaster where cardstatus <> (select cardstatus from test_badgemaster where test_badgemaster.IdentNo = BadgeMaster.IdentNo )

select * from BadgeMaster where coalesce(FacultyStaffDept,'')  <> (select  coalesce(FacultyStaffDept,'')  from test_badgemaster where test_badgemaster.IdentNo = BadgeMaster.IdentNo )
select * from BadgeMaster where  coalesce(StudentPrimeDiv,'')  <> (select coalesce(StudentPrimeDiv,'') from test_badgemaster where test_badgemaster.IdentNo = BadgeMaster.IdentNo )

select * from BadgeMaster where  coalesce(FirstName,'')  <> (select coalesce(FirstName,'') from test_badgemaster where test_badgemaster.IdentNo = BadgeMaster.IdentNo )

SELECT count(*)
  FROM [BadgeMasterDB].[dbo].[test_bgt_person_attributes]
 WHERE pat_is_curr_stdt = 'Y' and pat_stdt_prime_div is null
SELECT count(*)
  FROM [BadgeMasterDB].[dbo].[test_bgt_person_attributes]
 WHERE pat_is_curr_stdt = 'N' and pat_stdt_prime_div is null 

 
select * from dbo.bgt_ida_prov_trans_badgemaster where ptbm_last_chg_batch_id = 22 -- where ptbm_uid_id_no = 1000001332

select top 100 * from bgt_ac_student_eligible where studentId = 466170
select top 100 * from bgt_ida_uid_name where un_uid_id_no = 1959699691
select top 100 * from bgt_ida_uid_ssn where uss_uid_id_no = 1959699691
select top 100 * from bgt_idt_workday_worker_core_stage where Worker_Id = 389731
--select top 100 * from bgt_medicalbadgeimport
select top 100 * from bgt_person_attributes where pat_uid = 1000001332
select top 100 * from bgt_person_ids where pid_uid = 1000001332
select top 100 * from bgt_wupeopleid_xref where wuPeopleId = 1353603808
select top 100 * from BadgeMaster where StudentId = 466170
select top 100 * from test_BadgeMaster where StudentId = 466170

select top 100 * from BadgeMaster where StudentId = 466170
select top 100 * from test_BadgeMaster where StudentId = 466170


SELECT * FROM dbo.test_bgt_ida_uid_ssn where uss_ssn = '001626901'

select top 100 * from bgt_person_ids where pid_uid = 1959699691
select top 100 * from bgt_person_ids where pid_username  = '310750'
 

select top 100 * from bgt_ida_uid_name where un_uid_id_no = 1648940368
select top 100 * from bgt_ida_uid_ssn where uss_uid_id_no = 1648940368
select top 100 * from bgt_person_attributes where pat_uid = 1648940368
select top 100 * from bgt_person_ids where pid_uid = 1893471023

select * from badgemaster where identno in (241972,254152)
select top 100 * from bgt_person_ids 
where (pid_id_type = 'SISID' and pid_username = '473788') 
   or (pid_id_type = 'HRID' and pid_username = '392069')


select top 100 * from BadgeMaster where IdentNo = 310668

select top 100 * from test_BadgeMaster where IdentNo = 310749

select * from WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId


-- scott: 1258839247	310668

