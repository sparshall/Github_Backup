/*	Script to create [bgt_ida_reg_batch]

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_ida_reg_batch](
	[rb_id_no] [int] IDENTITY(1,1),
	[rb_sor_id_no] [int] NULL,
	[rb_batch_type] [varchar](15) NULL,
	[rb_batch_status] [varchar](15) NULL,
	[rb_transaction_cnt] [int] NULL,
	[rb_transaction_error_cnt] [int] NULL,
	[rb_user_batch_id] [varchar](256) NULL,
	[rb_process_start_dt] [datetime] NULL,
	[rb_process_end_dt] [datetime] NULL,
	[rb_activity_log_sent] [char](1) NULL,
	[rb_error_log_sent] [char](1) NULL,
	[rb_orig_dt] [datetime] NULL,
	[rb_maint_dt] [datetime] NULL,
	[rb_last_chg_id] [int] NULL
) ON [PRIMARY]
GO


