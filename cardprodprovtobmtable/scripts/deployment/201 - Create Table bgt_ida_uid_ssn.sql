/*	Script to create bgt_ida_uid_ssn

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_ida_uid_ssn](
	[uss_id_no] [int] NOT NULL,
	[uss_uid_id_no] [int] NOT NULL,
	[uss_ssn] [varchar](9) NULL,
	[uss_obsolete] [char](1) NULL,
	[uss_original] [char](1) NULL,
	[uss_override] [char](1) NULL,
	[uss_sor_source_id] [int] NULL,
	[uss_orig_dt] [datetime] NULL,
	[uss_maint_dt] [datetime] NULL,
	[uss_last_chg_id] [int] NULL,
	[uss_last_chg_batch_id] [int] NULL
) ON [PRIMARY]
GO


