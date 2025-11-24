set nocount on
--declare @wupeopleid int = 1353627027 -- a student for this test
declare @wupeopleid int = 1294806 -- a worker for this test
DECLARE	@return_value int
declare @origstringvalue varchar(1024)
declare @newstringvalue varchar(1024)
declare @changedate datetime2(7) = SYSDATETIME()
declare @loadflag varchar(50)
declare @atriumflag varchar(50)
declare @lastchangedate datetime2(7)

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_badgeid from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_badgeid = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_badgeid, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_badgeid' else print 'passed: atmp_badgeid '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_sisid = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_sisid, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_sisid' else print 'passed: atmp_sisid '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_emplid from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_emplid = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_emplid, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_emplid' else print 'passed: atmp_emplid '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_personstatus from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_personstatus = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_personstatus, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_personstatus' else print 'passed: atmp_personstatus '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_fname from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_fname = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_fname, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_fname' else print 'passed: atmp_fname '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_lname from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_lname = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_lname, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_lname' else print 'passed: atmp_lname '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_middlename from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_middlename = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_middlename, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_middlename' else print 'passed: atmp_middlename '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_preferedname from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_preferedname = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_preferedname, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_preferedname' else print 'passed: atmp_preferedname '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_suffixname from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_suffixname = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_suffixname, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_suffixname' else print 'passed: atmp_suffixname '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_titlename from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_titlename = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_titlename, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_titlename' else print 'passed: atmp_titlename '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_email_addr from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_email_addr = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_email_addr, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_email_addr' else print 'passed: atmp_email_addr '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_primary_role from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_primary_role = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_primary_role, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change To Worker' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_primary_role' else print 'passed: atmp_primary_role '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_campus from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_campus = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_campus, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_campus' else print 'passed: atmp_campus '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_s_student_status from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_s_student_status = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_s_student_status, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_s_student_status' else print 'passed: atmp_s_student_status '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_s_resident_adv from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_s_resident_adv = 'X' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_s_resident_adv, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_s_resident_adv' else print 'passed: atmp_s_resident_adv '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_s_gradsenior from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_s_gradsenior = 'X' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_s_gradsenior, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_s_gradsenior' else print 'passed: atmp_s_gradsenior '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_s_billstudent_allowed from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_s_billstudent_allowed = 'X' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_s_billstudent_allowed, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_s_billstudent_allowed' else print 'passed: atmp_s_billstudent_allowed '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_e_hcm_status from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_e_hcm_status = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_e_hcm_status, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_e_hcm_status' else print 'passed: atmp_e_hcm_status '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_e_payrollcycle from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_e_payrollcycle = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_e_payrollcycle, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_e_payrollcycle' else print 'passed: atmp_e_payrollcycle '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_e_payrolldeduct_allow from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_e_payrolldeduct_allow = 'X' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_e_payrolldeduct_allow, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_e_payrolldeduct_allow' else print 'passed: atmp_e_payrolldeduct_allow '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_e_worker_status from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_e_worker_status = 'XYZZY' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_e_worker_status, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_e_worker_status' else print 'passed: atmp_e_worker_status '

update atrmt_people set atmp_load_flag = 'New', atmp_atrium_flag = 'New', atmp_last_data_chg_dt = @changedate where atmp_wupid = @wupeopleid
select @origstringvalue = atmp_hasmanybadges from atrmt_people where atmp_wupid = @wupeopleid
update atrmt_people set atmp_hasmanybadges = 'X' where atmp_wupid = @wupeopleid
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @newstringvalue = atmp_hasmanybadges, @loadflag = atmp_load_flag, @atriumflag = atmp_atrium_flag, @lastchangedate = atmp_last_data_chg_dt  from atrmt_people where atmp_wupid = @wupeopleid
if @origstringvalue <> @newstringvalue or @loadflag <> 'Step 2 Change' or @atriumflag <> 'Change' or @lastchangedate is null or @lastchangedate < @changedate print 'FAILED: atmp_hasmanybadges' else print 'passed: atmp_hasmanybadges '


print 'Finished'



