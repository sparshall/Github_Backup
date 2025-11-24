USE [WUSMArchibus_Dev]
GO
/****** Object:  StoredProcedure [afm].[create_backup_afm_afm_users]    Script Date: 4/10/2024 6:23:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




/**********************************************************
This is the wrapper stored proc called by Autosys 
All daily data update jobs are run from here.

09/14/2020 - EA3286 - Refactor for Workday

**********************************************************/
create PROCEDURE [afm].[create_load_and delete of em_history]
AS

INSERT INTO [afm].[wu_em_history]
           ([em_number]
           ,[em_photo]
           ,[em_std]
           ,[em_title]
           ,[email]
           ,[emergency_contact]
           ,[emergency_phone]
           ,[emergency_relation]
           ,[extension]
           ,[fax]
           ,[fl_id]
           ,[honorific]
           ,[image_file]
           ,[lat]
           ,[layer_name]
           ,[lon]
           ,[mailstop]
           ,[name_first]
           ,[name_last]
           ,[net_id]
           ,[net_user_name]
           ,[option1]
           ,[option2]
           ,[pager_number]
           ,[pct_rm]
           ,[phone]
           ,[phone_home]
           ,[recovery_status]
           ,[rf_id]
           ,[rm_id]
           ,[status]
           ,[tc_level]
           ,[area_chargable]
           ,[area_comn]
           ,[area_comn_nocup]
           ,[area_comn_ocup]
           ,[area_comn_rm]
           ,[area_comn_serv]
           ,[area_rm]
           ,[bl_id]
           ,[calling_card_number]
           ,[cellular_number]
           ,[comments]
           ,[contingency_bl_id]
           ,[contingency_email]
           ,[contingency_fac_at]
           ,[contingency_fax]
           ,[contingency_fl_id]
           ,[contingency_phone]
           ,[contingency_rm_id]
           ,[cost]
           ,[curr_bl_id]
           ,[curr_fl_id]
           ,[curr_rm_id]
           ,[curr_site_id]
           ,[date_hired]
           ,[dp_id]
           ,[dv_id]
           ,[dwgname]
           ,[ehandle]
           ,[em_id]
           ,[wu_sup_id]
           ,[wu_date_orig]
           ,[wu_date_maint]
           ,[name_full]
           ,[name_mi]
           ,[name_display]
           ,[wu_sis_id]
           ,[wu_cred_id]
           ,[wu_loa]
           ,[wu_pw_policy]
           ,[wu_dir_priv_flag]
           ,[wu_unix_id]
           ,[wu_is_employee]
           ,[wu_is_student]
           ,[wu_primary_unit]
           ,[wu_prime_div]
           ,[name_familiar]
           ,[wu_suppress_exchange]
           ,[hr_rm_id]
           ,[bsa_flag]
           ,[geo_objectid]
           ,[company]
           ,[manager]
           ,[name]
           ,[fte]
           ,[annual_fte]
           ,[wu_costcenterid]
           ,[wu_current_status]
           ,[wu_term_date]
           ,[wu_time_type]
           ,[wu_employee_type]
           ,[wu_enrollment_status]
           ,[date_gdpr_removal]
           ,[date_return_to_work]
           ,[date_terminated]
           ,[days_in_office]
           ,[is_remote_worker]
           ,[return_to_work_info]
           ,[source_record_id]
           ,[uuid])
    SELECT [em_number]
      ,[em_photo]
      ,[em_std]
      ,[em_title]
      ,[email]
      ,[emergency_contact]
      ,[emergency_phone]
      ,[emergency_relation]
      ,[extension]
      ,[fax]
      ,[fl_id]
      ,[honorific]
      ,[image_file]
      ,[lat]
      ,[layer_name]
      ,[lon]
      ,[mailstop]
      ,[name_first]
      ,[name_last]
      ,[net_id]
      ,[net_user_name]
      ,[option1]
      ,[option2]
      ,[pager_number]
      ,[pct_rm]
      ,[phone]
      ,[phone_home]
      ,[recovery_status]
      ,[rf_id]
      ,[rm_id]
      ,[status]
      ,[tc_level]
      ,[area_chargable]
      ,[area_comn]
      ,[area_comn_nocup]
      ,[area_comn_ocup]
      ,[area_comn_rm]
      ,[area_comn_serv]
      ,[area_rm]
      ,[bl_id]
      ,[calling_card_number]
      ,[cellular_number]
      ,[comments]
      ,[contingency_bl_id]
      ,[contingency_email]
      ,[contingency_fac_at]
      ,[contingency_fax]
      ,[contingency_fl_id]
      ,[contingency_phone]
      ,[contingency_rm_id]
      ,[cost]
      ,[curr_bl_id]
      ,[curr_fl_id]
      ,[curr_rm_id]
      ,[curr_site_id]
      ,[date_hired]
      ,[dp_id]
      ,[dv_id]
      ,[dwgname]
      ,[ehandle]
      ,[em_id]
      ,[wu_sup_id]
      ,[wu_date_orig]
      ,[wu_date_maint]
      ,[name_full]
      ,[name_mi]
      ,[name_display]
      ,[wu_sis_id]
      ,[wu_cred_id]
      ,[wu_loa]
      ,[wu_pw_policy]
      ,[wu_dir_priv_flag]
      ,[wu_unix_id]
      ,[wu_is_employee]
      ,[wu_is_student]
      ,[wu_primary_unit]
      ,[wu_prime_div]
      ,[name_familiar]
      ,[wu_suppress_exchange]
      ,[hr_rm_id]
      ,[bsa_flag]
      ,[geo_objectid]
      ,[company]
      ,[manager]
      ,[name]
      ,[fte]
      ,[annual_fte]
      ,[wu_costcenterid]
      ,[wu_current_status]
      ,[wu_term_date]
      ,[wu_time_type]
      ,[wu_employee_type]
      ,[wu_enrollment_status]
      ,[date_gdpr_removal]
      ,[date_return_to_work]
      ,[date_terminated]
      ,[days_in_office]
      ,[is_remote_worker]
      ,[return_to_work_info]
      ,[source_record_id]
      ,[uuid]
  FROM [WUSMArchibus_Dev].[afm].[em]
 where (wu_current_status is null
 or (wu_current_status not like 'Active' and wu_current_status Not Like 'On Leave'))
  and ((((wu_date_maint < DateADD(year, -3, getdate())))
  and (em_std in (
  'Externally_Funded'              
,'Independent_Contractor'         
,'Temporary_Staff'                
,'Visiting_Faculty'               
,'Visiting_Researcher'
,'Leased_Affiliate'               
,'Non-Appointees'                 
)))
or (((wu_date_maint < DateADD(year, -5, getdate()))
  and (em_std in (
'Academic_Services_Access'       
,'Agency_Temp'                    
,'Agency_Temp_Consultant'         
,'Classified_Investigator'        
,'Collaborating_Investigator'     
,'Consultant'                     
,'External_Time_Approver'         
,'Staff'
,'Faculty'
))))
or (((wu_date_maint < DateADD(year, -8, getdate()))
  and (em_std in (
'Clinical_Fellow'                
,'Non-Paid_Fellow'                
,'Non-Paid_Postdoc'               
,'Non_Employee_Stipend'           
,'Postdoctoral'                   
,'Resident'                       
,'STUDENT'                        
,'Student_Clerkship'              
))))
or ((wu_date_maint < DateADD(year, -1, getdate()))
  and (em_std in (
'GUEST'                          
,'Security_Access_Only'           
))))
  order by wu_date_maint desc
GO


