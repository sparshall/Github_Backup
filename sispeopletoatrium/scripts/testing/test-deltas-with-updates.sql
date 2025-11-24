set nocount on
declare @wupeopleid int = 1353627027 -- a student for this test
--declare @wupeopleid int = 1294806

update [atrmt_people] set atmp_last_load_dt = atmp_last_data_chg_dt
update atrmt_people 
	set atmp_badgeid = 'Xyzzy-1353627027'
		, atmp_fname = 'Xyzzy-fname'
		, atmp_lname = 'Xyzzy-lname'
		, atmp_sisid = 'Xyzzy-ssid'
		, atmp_emplid = 'Xyzzy-emplid'
		, atmp_personstatus = 'Inactive'
		, atmp_middlename = 'Xyzzy-middle'
		, atmp_preferedname = 'Xyzzy-Preferred'
		, atmp_suffixname = 'Xyzzy-suffixname'
		, atmp_titlename = 'Xyzzy-titlename'
		, atmp_email_addr = 'Xyzzy-emailaddr'
		, atmp_campus = 'Med School'
		, atmp_s_resident_adv = 'X'
		, atmp_s_gradsenior = 'X'
		, atmp_s_billstudent_allowed = 'X'
		, atmp_last_load_dt = null
		, atmp_load_flag = 'Test'
		, atmp_atrium_flag = 'Test'
		, atmp_e_worker_status = 'Inactive'
		, atmp_hasmanybadges = 'X'

		where atmp_wupid = @wupeopleid

EXEC [dbo].[atrmp_load_people] @keyword = N'updatedata'

select * from atrmt_people where atmp_wupid = @wupeopleid