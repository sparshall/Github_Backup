begin transaction
delete from atrmt_people where atmp_wupid in (999003, 999004)
-- commit
Insert [dbo].[atrmt_people] 
	([atmp_wupid] 
	,[atmp_last_data_chg_dt] 
	,[atmp_load_flag] 
	,[atmp_atrium_flag] 
	,[atmp_grace_start_dt]
	,[atmp_maint_dt]
	,[atmp_comment]
	,[atmp_badgeid] 
	,[atmp_sisid] 
	,[atmp_emplid]
	,[atmp_cardstatus]
	,[atmp_personstatus]
	,[atmp_fname]
	,[atmp_lname] 
	,[atmp_middlename] 
	,[atmp_preferedname]
	,[atmp_suffixname] 
	,[atmp_titlename] 
	,[atmp_email_addr] 
	,[atmp_primary_role]
	,[atmp_campus] 
	,[atmp_hasmanybadges]
	,[atmp_hasmanybadgeslist]
	,[atmp_s_student_status]
	,[atmp_s_resident_adv] 
	,[atmp_s_gradsenior] 
	,[atmp_s_billstudent_allowed] 
	,[atmp_e_hcm_status] 
	,[atmp_e_payrollcycle] 
	,[atmp_e_payrolldeduct_allow]
	,[atmp_e_worker_status]
	)
values (

		999003
		, getdate()			
		, 'Test data'	
		, 'Change to Student'				-- atrium flag
		, null
		, getdate()
		, 'Test data'
		, 999003
		, 999003
		, 999003
		, 'A'		
		, 'Active'
		, 'Test'
		, 'Tester999003'
		, ''
		, ''
		, ''
		, ''
		, 'test999003@wustl.edu'
		, 'student'
		, 'Danforth'
		, 'N'
		, ''
		, 'Current'
		, 'N'
		, 'N'
		, 'Y'
		, ''	
		, ''	
		, 'N'		
		, ''	
)

Insert [dbo].[atrmt_people] 
	([atmp_wupid] 
	,[atmp_last_data_chg_dt] 
	,[atmp_load_flag] 
	,[atmp_atrium_flag] 
	,[atmp_grace_start_dt]
	,[atmp_maint_dt]
	,[atmp_comment]
	,[atmp_badgeid] 
	,[atmp_sisid] 
	,[atmp_emplid]
	,[atmp_cardstatus]
	,[atmp_personstatus]
	,[atmp_fname]
	,[atmp_lname] 
	,[atmp_middlename] 
	,[atmp_preferedname]
	,[atmp_suffixname] 
	,[atmp_titlename] 
	,[atmp_email_addr] 
	,[atmp_primary_role]
	,[atmp_campus] 
	,[atmp_hasmanybadges]
	,[atmp_hasmanybadgeslist]
	,[atmp_s_student_status]
	,[atmp_s_resident_adv] 
	,[atmp_s_gradsenior] 
	,[atmp_s_billstudent_allowed] 
	,[atmp_e_hcm_status] 
	,[atmp_e_payrollcycle] 
	,[atmp_e_payrolldeduct_allow]
	,[atmp_e_worker_status]
	)
values (

		999004
		, getdate()			
		, 'Test data'	
		, 'Change to Worker'				-- atrium flag
		, null
		, getdate()
		, 'Test data'
		, 999004
		, 999004
		, 999004
		, 'A'		
		, 'Active'
		, 'Test'
		, 'Tester999004'
		, ''
		, ''
		, ''
		, ''
		, 'test999004@wustl.edu'
		, 'Staff'
		, 'Danforth'
		, 'N'						
		, ''
		, ''
		, 'N'
		, 'N'
		, 'N'
		, 'Active'	
		, 'Monthly'	
		, 'Y'		
		, 'Active'	
)
-- commit
-- rollback

