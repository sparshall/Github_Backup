USE [BadgeMasterDB]
GO

/*	Script to create table

	History
	2024-01-12	svf	Created
*/

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_card_status_update_log](
	[bmsl_id_no] [int] IDENTITY(1,1),
	[bmsl_activate_cnt] [int] NULL,
	[bmsl_deactivate_cnt] [int] NULL,
	[bmsl_expire_cnt] [int] NULL,
	[bmsl_tempactivate_cnt] [int] NULL,
	[bmsl_total_active_cnt] [int] NULL,
	[bmsl_orig_dt] [datetime] NULL,
	[bmsl_user_id] [int] NULL
) ON [PRIMARY]
GO