/*	Script to create [bgt_person_attributes]

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_person_attributes](
	[pat_id_no] [int] IDENTITY (1,1),
	[pat_uid] [int] NOT NULL,
	[pat_create_dt] [datetime] NULL,
	[pat_is_curr_stdt] [varchar](50) NULL,
	[pat_is_curr_empl] [varchar](50) NULL,
	[pat_stdt_prime_div] [varchar](50) NULL,
	[pat_enroll_status] [varchar](50) NULL,
	[pat_is_ac_stdt_eligible] [varchar](50) NULL,
	[pat_primary_role] [varchar](50) NULL,
	[pat_is_eliot] [varchar](50) NULL
) ON [PRIMARY]
GO


