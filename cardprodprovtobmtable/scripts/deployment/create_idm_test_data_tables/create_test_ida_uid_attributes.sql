USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].test_ida_uid_attributes]    Script Date: 1/16/2024 10:53:48 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
 CREATE TABLE [dbo].[test_ida_uid_attributes](
     
      [uat_id_no] [int] NOT NULL,
	[uat_uid_id_no] [int] NOT NULL,
	[uat_attr_code] [int] NULL,
	[uat_attr_value] [varchar](255) NULL,
	[uat_obsolete] [char](1) NULL,
	[uat_change_flag] [char](1) NULL,
	[uat_override] [char](1) NULL,
	[uat_eff_start_dt] [datetime2](3) NULL,
	[uat_eff_end_dt] [datetime2](3) NULL,
	[uat_sor_source_id] [int] NULL,
	[uat_orig_dt] [datetime2](3) NULL,
	[uat_maint_dt] [datetime2](3) NULL,
	[uat_last_chg_id] [int] NULL,
	[uat_last_chg_batch_id] [int] NULL
) ON [PRIMARY]
GO