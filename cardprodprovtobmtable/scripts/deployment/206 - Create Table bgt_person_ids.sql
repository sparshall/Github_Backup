/*	Script to create [bgt_pt_person_ids]

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--DROP TABLE [dbo].[bgt_person_ids]
CREATE TABLE [dbo].[bgt_person_ids](
	[pid_id_no] [int] IDENTITY(1,1) ,
	[pid_uid] [int] NOT NULL,
	[pid_id_type] [varchar](255) NULL,
	[pid_username] [varchar](255) NULL,
	[pid_is_primary] [varchar](255) NULL,
	[pid_create_dt] [datetime] NULL
) ON [PRIMARY]
GO


