/*	Script to create bgt_ida_prov_trans_badgemaster

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_ida_prov_trans_badgemaster](
	[ptbm_id_no] [int]  IDENTITY(1,1),
	[ptbm_uid_id_no] [int] NULL,
	[ptbm_action] [varchar](15) NULL,
	[ptbm_status] [varchar](15) NULL,
	[ptbm_bm_id_no] [int] NULL,
	[ptbm_sis_id_no] [int] NULL,
	[ptbm_empl_id_no] [varchar](11) NULL,
	[ptbm_national_id] [varchar](9) NULL,
	[ptbm_card_status] [char](3) NULL,
	[ptbm_student_status] [char](1) NULL,
	[ptbm_student_primediv] [char](2) NULL,
	[ptbm_student_type] [char](1) NULL,
	[ptbm_empl_status] [char](1) NULL,
	[ptbm_empl_type] [char](1) NULL,
	[ptbm_empl_facstaffdept] [char](6) NULL,
	[ptbm_empl_campus] [char](1) NULL,
	[ptbm_adis_id_no] [int] NULL,
	[ptbm_lastname] [varchar](100) NULL,
	[ptbm_firstname] [varchar](100) NULL,
	[ptbm_altFirstname] [varchar](100) NULL,
	[ptbm_altMiddlename] [varchar](100) NULL,
	[ptbm_orig_dt] [datetime] NULL,
	[ptbm_maint_dt] [datetime] NULL,
	[ptbm_last_chg_id] [int] NULL,
	[ptbm_last_chg_batch_id] [int] NULL,
	[ptbm_bm_card_source] [char](1) NULL,
	[ptbm_formatted_name] [varchar](255) NULL,
	[ptbm_firstnameprefsub] [varchar](25) NULL,
	[ptbm_fullnameofrecord] [varchar](65) NULL
) ON [PRIMARY]
GO


