-- use [student_info]
-- truncate table atrmt_people
-- EXEC [dbo].[atrmp_load_people] @keyword = N'updatedata'
-- xEXEC [dbo].[atrmp_load_people] @keyword = N'showdata'
-- update [atrmt_people] set atmp_last_load_dt = COALESCE( atmp_last_data_chg_dt, getdate()) where atmp_last_load_dt <> atmp_last_data_chg_dt or atmp_last_load_dt is null
-- select count(*) from atrmt_people

select
 ( select count(*) from atrmt_people ) as total,
 ( select count(*) from atrmt_people where atmp_last_load_dt is null ) as ready,
 ( select count(*) from atrmt_people where atmp_last_load_dt is not null ) as processed

-- candidates:
SELECT top 1000 *
-- select count(*) 
  FROM [Student_Info].[dbo].[atrmt_people]
  where ( atmp_last_load_dt is null or atmp_last_load_dt < atmp_last_data_chg_dt ) 
  order by atmp_wupid

-- everyone:
SELECT top 1000 *
  FROM [Student_Info].[dbo].[atrmt_people]
--  where atmp_atrium_flag <> 'New'
--	where atmp_grace_start_dt is not null
--where atmp_hasmanybadges = 'Y'
where atmp_campus = 'Med School'
   order by atmp_last_load_dt desc
--  order by atmp_wupid

select * from atrmt_people where atmp_atrium_flag like '%Change to%'

-- select * from atrmt_people where atmp_wupid in ( '999001', '999002' )
-- update [atrmt_people] set atmp_last_load_dt = null where atmp_wupid in ( '999001', '999002' )

-- narrow down to a single test case
  begin transaction
  update [atrmt_people] set atmp_last_load_dt = atmp_last_data_chg_dt
  update [atrmt_people] set atmp_last_load_dt = null where atmp_wupid = 1353698201 

--  update top (10) [atrmt_people] set atmp_last_load_dt = null where atmp_hasmanybadges = 'Y'
  -- commit
  rollback
--  update [atrmt_people] set atmp_last_load_dt = null where atmp_wupid in (select top 10 atmp_wupid from atrmt_people where atmp_hasmanybadges = 'Y' )

-- select atmp_atrium_flag, atmp_load_flag, count(*) from atrmt_people where ( atmp_last_load_dt is null or atmp_last_load_dt < atmp_last_data_chg_dt ) and atmp_active = 'Y' group by atmp_atrium_flag, atmp_load_flag
-- select atmp_primary_role, atmp_personstatus, count(*) from atrmt_people group by atmp_primary_role,atmp_personstatus
-- select atmp_personstatus, count(*) from atrmt_people group by atmp_personstatus
-- select atmp_primary_role, count(*) from atrmt_people group by atmp_primary_role
-- select atmp_campus, count(*) from atrmt_people group by atmp_campus
-- select atmp_s_student_status, count(*) from atrmt_people where atmp_primary_role = 'student' group by atmp_s_student_status
-- select atmp_s_resident_adv, count(*) from atrmt_people where atmp_primary_role = 'student' group by atmp_s_resident_adv
-- select atmp_s_gradsenior, count(*) from atrmt_people where atmp_primary_role = 'student' group by atmp_s_gradsenior
-- select atmp_s_billstudent_allowed, count(*) from atrmt_people where atmp_primary_role = 'student' group by atmp_s_billstudent_allowed
-- 

-- select atmp_e_worker_status, count(*) from atrmt_people where atmp_primary_role in ('FACULTY', 'STAFF') group by atmp_e_worker_status
-- select atmp_e_hcm_status, count(*) from atrmt_people where atmp_primary_role in ('FACULTY', 'STAFF') group by atmp_e_hcm_status
-- select atmp_e_payrollcycle, count(*) from atrmt_people where atmp_primary_role in ('FACULTY', 'STAFF') group by atmp_e_payrollcycle
-- select atmp_e_payrolldeduct_allow, count(*) from atrmt_people where atmp_primary_role in ('FACULTY', 'STAFF') group by atmp_e_payrolldeduct_allow
-- select atmp_email_addr,count(*) from atrmt_people group by atmp_email_addr having count(*) > 1

-- update atrmt_people set atmp_last_load_dt = null where atmp_wupid in ( )

-- *** backups ***
-- select * into dbo.atrmt_people_tst1 from atrmt_people

-- select * from atrmt_people where atmp_wupid = '1353615743' -- WUPID!!!
-- select * from atrmt_people where atmp_emplid = '504999' -- EMPLID!!!
-- select * from atrmt_people where atmp_sisid = '457328' -- SISID!!!


--select top 1000 * from [Integrations].[dbo].[PersonName]  where EmployeeId = '383568'
--order by UniversalId desc

-- select * from [Integrations].[dbo].[PersonEmploymentProfile] where EmployeeId = '383568'
-- select * from [Integrations].[dbo].[PersonEmploymentPosition] where EmployeeId = '117654'
-- select * from atrmt_people where atmp_emplid = '117654' -- EMPLID!!!
-- select top 1000 * from WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId where wupeopleid in (1353672043) order by  wupeopleid desc
-- select top 10 * from dbo.badgemaster where empid = 504999

 select * from atrmt_people where atmp_emplid = '512536' -- EMPLID!!!
 select top 10 * from dbo.badgemaster where empid = 512536


--select primaryrole, count(*) from WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId group by primaryrole

--select [Status], count(*) from [Integrations].[dbo].[PersonEmploymentProfile] where 	ImportIsActiveRecord = 1 group by [Status]


-- update top (10) atrmt_people set atmp_last_load_dt = null where atmp_hasmanybadges = 'Y'

--begin transaction
--select * from atrmt_people where atmp_wupid = '1284753'
--select * from badgemaster where cardid = '927904629'
--update badgemaster set LostCardCode = 4 where cardid = '928207847'
--update badgemaster set MedicalIssueCount = 2 where cardid = '927904629'
-- commit


select cardstatus,count(*) from BadgeMaster group by cardstatus


--update atrmt_people set atmp_last_load_dt = null where atmp_hasmanybadges = 'Y'
--update atrmt_people set atmp_last_load_dt = null where atmp_wupid in (1353507534)

-- update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'Active' where EmployeeId  = '030535'
-- select top 100 * from [Integrations].[dbo].[PersonEmploymentProfile] where EmployeeId  = '030535'


select * from atrmt_people where atmp_lname = 'Foster' and atmp_fname = 'Stephen'
update atrmt_people set atmp_middlename = 'V' where atmp_wupid = '1353693432'
select atmp_campus, atmp_primary_role, count(*) from atrmt_people group by atmp_campus, atmp_primary_role order by 1, 2
select * from atrmt_people where atmp_wupid in (1353693432)
update atrmt_people set atmp_last_load_dt = null where atmp_wupid in (1353693432)


----
select * from atrmt_people where atmp_wupid in (1353621949,1353716884,1353722207)

begin transaction
update atrmt_people 
set atmp_override = 'N', 
	atmp_fname = '',
	atmp_last_load_dt = null
where atmp_wupid in (1353621949,1353716884,1353722207)
update atrmt_people set atmp_lname = '', atmp_fname = 'Aarti' where atmp_wupid in (1353621949)
-- commit
-- rollback
-- NOTE: Delete wupid identity in atrium for these three to test identity creation

update atrmt_people 
set atmp_override = 'Y', 
	atmp_fname = '.',
	atmp_last_load_dt = null
where atmp_wupid in (1353621949,1353716884,1353722207)

-- disappear from wupeople, must update employee status
select top 10 * from atrmt_people where atmp_lname = 'Clinton' and atmp_fname = 'Veronica'
update atrmt_people set atmp_last_load_dt = null, atmp_personstatus = 'Active' where atmp_wupid in (1353710599)
 update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'Terminated' where EmployeeId  = '511944'
 select * from [Integrations].[dbo].[PersonEmploymentProfile] where EmployeeId = '511944'
 select * from [Integrations].[dbo].[PersonEmploymentPosition] where EmployeeId = '511944'
 select * from atrmt_people where atmp_emplid = '511944' -- EMPLID!!!
 select top 1000 * from WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId where wupeopleid in (1353710599) order by  wupeopleid desc
 select top 10 * from dbo.badgemaster where empid = 511944

 select * from [Integrations].[dbo].[PersonEmploymentProfile] where EmployeeId = '506473'
 select * from [Integrations].[dbo].[PersonEmploymentPosition] where EmployeeId = '506473'

begin transaction
 update [Integrations].[dbo].[PersonEmploymentProfile] set UniversalId = 'foster' where EmployeeId = '506473'
 update [Integrations].[dbo].[PersonEmploymentPosition] set UniversalId = 'foster' where EmployeeId = '506473'
-- commit
-- rollback


select * from badgemaster where EmpID = 518505
select * from badgemaster where StudentId = 499223


select * from badgemaster where EmpID = 522299
 select top 1000 * from WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId where isnumeric( wupeopleid ) = 0 order by  wupeopleid desc


 select * from [Integrations].[dbo].[PersonEmploymentProfile] where EmployeeId = '522299'
 select * from [Integrations].[dbo].[PersonEmploymentPosition] where EmployeeId = '522299'


 select * from atrmt_people where atmp_wupid = 1283705
 select * from atrmt_people_tst1 where atmp_wupid = 1283705

 select * from atrmt_people where atmp_hasmanybadges = 'Y'
 select * from atrmt_people_tst1 where atmp_hasmanybadges = 'Y'
