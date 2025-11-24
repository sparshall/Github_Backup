USE [WusmArchibus_dev]
GO

if EXISTS(SELECT * FROM sys.indexes WHERE name='NC_wu_wd_worker_workerid_universalid' AND object_id = OBJECT_ID('[afm].[wu_wd_worker'))
DROP INDEX [NC_wu_wd_worker_workerid_universalid] ON [afm].[wu_wd_worker]
GO
/****** Object:  Table [afm].[wu_wd_worker]    Script Date: 4/29/2025 10:12:44 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_wd_worker]') AND type in (N'U'))
DROP TABLE [afm].[wu_wd_worker]
GO

/****** Object:  Table [afm].[wu_wd_worker]    Script Date: 4/29/2025 10:12:44 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [afm].[wu_wd_worker](
	[WorkerId] [nvarchar](450) NOT NULL,
	[UniversalId] [nvarchar](64) NULL,
	[FirstName] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[PreferredFirstName] [nvarchar](max) NULL,
	[ReportingName] [nvarchar](max) NULL,
	[name_mi] [nvarchar](max) NULL,
	[name_display] [nvarchar](max) NULL,
	[WorkerType] [nvarchar](max) NULL,
	[WorkerPrimaryPositionType] [nvarchar](max) NULL,
	[CostCenterHierarchyRollup] [nvarchar](max) NULL,
	[CampusMailStop] [nvarchar](max) NULL,
	[wd_status] [nvarchar](max) NULL,
	[TerminationDate] [datetimeoffset](7) NULL,
	[wu_term_date] [datetimeoffset](7) NULL,
	[EmployeeType] [nvarchar](max) NULL,
	[TotalFTE] [decimal](14, 6) NULL,
	[TimeType] [nvarchar](max) NULL,
	[PayType] [nvarchar](max) NULL,
	[PayGroup] [nvarchar](max) NULL,
	[BusinessTitle] [nvarchar](max) NULL,
	[manager_emplid] [nvarchar](max) NULL,
	[BuildingNumber] [nvarchar](max) NULL,
	[FloorNumber] [nvarchar](max) NULL,
	[RoomNumber] [nvarchar](max) NULL,
	[EmailAddress] [nvarchar](max) NULL,
	[wd_fax] [nvarchar](max) NULL,
	[wd_pager_number] [nvarchar](max) NULL,
	[wd_phone] [nvarchar](max) NULL,
	[wd_cellular_number] [nvarchar](max) NULL,
	[wu_is_employee] [int] NOT NULL,
	[CostCenterID] [nvarchar](max) NULL,
	[CostCenter] [nvarchar](max) NULL,
	[SupOrgID] [nvarchar](max) NULL,
	[SupOrg] [nvarchar](max) NULL,
	[SupOrgUnit] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
CREATE NONCLUSTERED INDEX [NC_wu_wd_worker_workerid_universalid] ON [afm].[wu_wd_worker]
(
	[WorkerId] ASC,
	[UniversalId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO


GO


