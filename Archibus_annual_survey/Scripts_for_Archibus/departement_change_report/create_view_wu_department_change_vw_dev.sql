USE [WUSMArchibus_Dev]
GO

/****** Object:  View [afm].[wu_department_change_vw]    Script Date: 4/23/2024 3:44:57 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create or ALTER view [afm].[wu_department_change_vw] as
SELECT TOP 200000
	ca.em_id,
	em.name_full
      ,ca.[dp_id]
	  ,dp.name 'Department_Name'
      ,ca.[em_title] 'Employee_Title'
      ,ca.[wu_current_status] 'Previous_Status'
      ,ca.[CCHR_id]
	  , cdp.name 'Cost_Center_HR_Name'
      ,ca.[BusinessTitle]
      ,ca.[wd_status] 'Current_Status'
      ,ca.[changedatetime] 'Change_Date'
	   ,ca.[changedatetime] 'Change_Time'
	   ,au.role_name
  FROM [WUSMArchibus].[afm].[wu_wd_em_change_audit] as ca
  join afm.em as em on em.em_id = ca.em_id
  join afm.dp as dp on dp.dp_id = ca.dp_id
  join afm.dp as cdp on cdp.dp_id = ca.CCHR_id
  join afm.afm_users au on em.em_id = au.user_name
  where au.role_name != 'GENERAL BOOKING - WUSTL' and
  au.role_name like 'SURVEY%'
  order by changedatetime desc
GO


