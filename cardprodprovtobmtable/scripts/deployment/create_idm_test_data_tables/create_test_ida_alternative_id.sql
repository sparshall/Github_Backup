USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].test_ida_alternative_id]    Script Date: 1/16/2024 10:53:48 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

 CREATE TABLE [dbo].[test_ida_alternative_id](

         [aid_id_no] [int] NOT NULL,
	[aid_id_type] [int] NOT NULL,
	[aid_uid_id_no] [int] NOT NULL,
	[aid_username] [varchar](256) NULL,
	[aid_enabled] [char](1) NULL,
	[aid_obsolete] [char](1) NULL,
	[aid_primary] [char](1) NULL,
	[aid_override] [char](1) NULL,
	[aid_eff_start_dt] [datetime2](3) NULL,
	[aid_eff_end_dt] [datetime2](3) NULL,
	[aid_orig_dt] [datetime2](3) NULL,
	[aid_maint_dt] [datetime2](3) NULL,
	[aid_last_chg_id] [int] NULL,
	[aid_last_chg_batch_id] [int] NULL
) ON [PRIMARY]
GO