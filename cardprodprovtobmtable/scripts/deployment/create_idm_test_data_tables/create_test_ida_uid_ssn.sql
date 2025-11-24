USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].[test_ida_uid_ssn]    Script Date: 1/16/2024 10:52:13 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[test_ida_uid_ssn](
	[uss_id_no] [int] NOT NULL,
	[uss_uid_id_no] [int] NOT NULL,
	[uss_ssn] [varchar](9) NULL,
	[uss_obsolete] [char](1) NULL,
	[uss_original] [char](1) NULL,
	[uss_override] [char](1) NULL,
	[uss_sor_source_id] [int] NULL,
	[uss_orig_dt] [datetime2](3) NULL,
	[uss_maint_dt] [datetime2](3) NULL,
	[uss_last_chg_id] [int] NULL,
	[uss_last_chg_batch_id] [int] NULL
) ON [PRIMARY]
GO