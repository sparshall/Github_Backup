USE [WusmArchibus]
GO

ALTER TABLE [afm].[wu_bed_role] DROP CONSTRAINT [DF__wu_bed_ro__bl_id__144334BD]
GO

ALTER TABLE [afm].[wu_bed_role] DROP CONSTRAINT [DF__wu_bed_ro__emg_r__134F1084]
GO

/****** Object:  Table [afm].[wu_bed_role]    Script Date: 5/29/2025 10:20:09 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_bed_role]') AND type in (N'U'))
DROP TABLE [afm].[wu_bed_role]
GO

/****** Object:  Table [afm].[wu_bed_role]    Script Date: 5/29/2025 10:20:09 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [afm].[wu_bed_role](
	[em_number] [char](12) NOT NULL,
	[emg_role] [char](30) NOT NULL,
	[dp_id] [char](16) NULL,
	[bl_id] [char](8) NOT NULL,
	[fl_id] [char](4) NULL,
	[project_name] [varchar](200) NULL,
	[project_status] [varchar](100) NULL,
 CONSTRAINT [wu_bed_role_PK] PRIMARY KEY CLUSTERED 
(
	[em_number] ASC,
	[emg_role] ASC,
	[bl_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = ON, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [afm].[wu_bed_role] ADD  DEFAULT ('') FOR [emg_role]
GO

ALTER TABLE [afm].[wu_bed_role] ADD  DEFAULT ('') FOR [bl_id]
GO


