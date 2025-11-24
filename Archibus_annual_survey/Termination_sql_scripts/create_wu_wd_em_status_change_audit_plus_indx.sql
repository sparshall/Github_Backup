USE [WusmArchibus_dev]
GO

if exists (SELECT * 
FROM sys.indexes 
where name='nc_wu_wd_em_status_change_audit_em_id_em_number'
and object_id = OBJECT_ID (N'[afm].[wu_wd_em_status_change_audit]'))
Begin
/****** Object:  Index [nc_wu_wd_em_status_change_audit_em_id_em_number]    Script Date: 4/21/2025 1:40:47 PM ******/
	DROP INDEX [nc_wu_wd_em_status_change_audit_em_id_em_number] ON [afm].[wu_wd_em_status_change_audit]
End

/****** Object:  Table [afm].[wu_wd_em_status_change_audit]    Script Date: 4/21/2025 1:16:55 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_wd_em_status_change_audit]') AND type in (N'U'))
DROP TABLE [afm].[wu_wd_em_status_change_audit]
GO

/****** Object:  Table [afm].[wu_wd_em_status_change_audit]    Script Date: 4/21/2025 1:16:55 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [afm].[wu_wd_em_status_change_audit](
	[em_id] [char](64) NOT NULL,
	[em_number] [char](50) NULL,
	[em_std] [char](32) NULL,
	[wu_loa] [int] NULL,
	[wu_is_employee] [int] NOT NULL,
	[wu_is_student] [int] NOT NULL,
	[wu_type] char(32) null,
	[wu_current_status_old] [varchar](100) NULL,
	[wd_status_old] [char](64) NULL,
	[wu_current_status] [varchar](100) NULL,
	[wd_status] [char](64) NULL,
	[wu_date_maint] [datetime] NULL,
	[changedatetime] [datetime] NOT NULL
) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [nc_wu_wd_em_status_change_audit_em_id_em_number] ON [afm].[wu_wd_em_status_change_audit]
(
	[em_id] ASC,
	[em_number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

