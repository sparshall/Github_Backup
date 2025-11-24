USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].[newtable]    Script Date: 1/17/2024 9:29:24 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE .[dbo].[test_ida_uid_name](
	[un_id_no] [int] NOT NULL,
	[un_uid_id_no] [int] NOT NULL,
	[un_name_type] [varchar](15) NULL,
	[un_first_name] [varchar](30) NULL,
	[un_middle_name] [varchar](30) NULL,
	[un_last_name] [varchar](30) NULL,
	[un_title] [varchar](30) NULL,
	[un_suffix] [varchar](30) NULL,
	[un_familar_name] [varchar](30) NULL,
	[un_unified_name] [varchar](100) NULL,
	[un_primary] [char](1) NULL,
	[un_use_unified_name] [char](10) NULL,
	[un_obsolete] [char](1) NULL,
	[un_override] [char](1) NULL,
	[un_sor_source_id] [int] NULL,
	[un_orig_dt] [datetime2](3) NULL,
	[un_maint_dt] [datetime2](3) NULL,
	[un_last_chg_id] [int] NULL,
	[un_last_chg_batch_id] [int] NULL
) ON [PRIMARY]
GO


