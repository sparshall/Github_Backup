--
-- Recreate BadgeMaster table, removing IDENTITY from IdentNo column
-- In order to retain existing column order, the table must be recreated
-- (Identity isn't easy to remove)
--
-- presumes: backup tables badgemaster_bck_20240307 and badgemaster_contractor_bck_20240307 (with script)
--			 triggers on badgemaster and badgemaster_contractor are removed (with script)
-- steps:
--	1: drop badgemaster table
--  2: recreate the table without identity on IdentNo; 
--  3: recreate existing indexes, keys and constraints
--  4: restore data back into badgemaster from badgemaster_bck_20240307
--

-- ************************************************************************
-- ************************************************************************
-- *******  600 - Backup Badgmaster and badgemaster contractor first ******
-- ************************************************************************
-- ************************************************************************


USE [Student_Info]
GO
-- 
-- STEP 1: DROP BADGEMASTER TABLE AND CONSTRAINTS
--
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_CardId]
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_LostCardCode]
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_RecordCreateDate]  
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_UsingBMID]  
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_BMSyncDate] 
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_BMSyncStatus] 
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_BMObsolete]  
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_BMCardSource]
GO
ALTER TABLE [dbo].[BadgeMaster] DROP  CONSTRAINT [DF_BadgeMaster_BMCardSourceOverride]  
GO
ALTER TABLE [dbo].[BadgeMaster_Med] DROP  CONSTRAINT [DF_BadgeMaster_Med_OrigDt]  
GO
ALTER TABLE [dbo].[BadgeMaster_Med] DROP  CONSTRAINT [DF_BadgeMaster_Med_MaintDt] 
GO
ALTER TABLE [dbo].[BadgeMaster_Med] DROP  CONSTRAINT [DF_BadgeMaster_Med_Obsolete]
GO
ALTER TABLE [dbo].[BadgeMaster_Med] DROP  CONSTRAINT [DF_BadgeMaster_Med_UsingBMID]
GO
ALTER TABLE [dbo].[BadgeMaster_Contractor]  DROP  CONSTRAINT [BC_RANGE_CHECK] 
GO


DROP TABLE dbo.BadgeMaster
GO

--
-- STEP 2: RECREATE BADGEMASTER TABLE
--
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BadgeMaster](
	[IdentNo] [int] NOT NULL, -- NO IDENTITY!!!
	[CardId] [char](9) NOT NULL,
	[LastName] [varchar](25) NOT NULL,
	[FirstName] [varchar](25) NULL,
	[Title] [char](5) NULL,
	[CardType] [char](3) NULL,
	[CardStatus] [char](1) NOT NULL,
	[LostCardCode] [int] NULL,
	[LCCChangeDate] [datetime] NULL,
	[RecordCreateDate] [datetime] NULL,
	[BatchMaintDate] [datetime] NULL,
	[OnLineMaintDate] [datetime] NULL,
	[ChangedBy] [varchar](10) NULL,
	[CardCreateDate] [datetime] NULL,
	[ExpirationDate] [datetime] NULL,
	[OriginalStudentId] [char](9) NULL,
	[TypeStudent] [char](1) NULL,
	[StudentId] [int] NULL,
	[StudentStatus] [char](1) NULL,
	[StudentPrimeDiv] [char](2) NULL,
	[TypeEmployee] [char](1) NULL,
	[EmployeeStatus] [char](1) NULL,
	[FacultyStaffDept] [char](4) NULL,
	[Affiliation] [varchar](20) NULL,
	[PictureFileName] [varchar](80) NULL,
	[Flag1] [char](1) NULL,
	[Flag2] [char](1) NULL,
	[Flag3] [char](4) NULL,
	[EmpID] [int] NULL,
	[IDonCard] [varchar](9) NULL,
	[LCConCard] [int] NULL,
	[PrimaryRole] [char](3) NULL,
	[NationalID] [varchar](9) NULL,
	[BadgeMasterID] [varchar](9) NULL,
	[UsingBMID] [char](1) NULL,
	[CardIDChangeDt] [datetime] NULL,
	[NameChangeDt] [datetime] NULL,
	[ADISIDChangeDt] [datetime] NULL,
	[EmpIDChangeDt] [datetime] NULL,
	[StudentIdChangeDt] [datetime] NULL,
	[BMSyncDate] [datetime] NULL,
	[BMSyncStatus] [char](1) NULL,
	[BMObsolete] [char](1) NULL,
	[BMCardSource] [char](1) NULL,
	[IDAChangeDt] [datetime] NULL,
	[IDAChangeUID] [int] NULL,
	[ADISID] [int] NULL,
	[altFirstName] [varchar](50) NULL,
	[altMiddleName] [varchar](50) NULL,
	[ADISRelation] [char](1) NULL,
	[MedRecordId] [varchar](255) NULL,
	[BMCardSourceOverride] [char](1) NULL,
	[BMCardSourceChangeDt] [datetime] NULL,
	[EliotFormattedName] [varchar](255) NULL,
	[EliotFormattedNameChangeDt] [datetime] NULL,
	[Organization] [varchar](150) NULL,
	[Telephone] [varchar](25) NULL,
	[RequestorLastName] [varchar](25) NULL,
	[RequestorFirstName] [varchar](25) NULL,
	[RequestorOrganization] [varchar](150) NULL,
	[RequestorTelephone] [varchar](25) NULL,
	[AccessRequested] [varchar](150) NULL,
	[ExpirationChangeDt] [datetime] NULL,
	[OrganizationChangeDt] [datetime] NULL,
	[FirstNamePrefSub] [varchar](25) NULL,
	[FullNameofRecord] [varchar](65) NULL,
	[MedicalBadgeNumber] [varchar](50) NULL,
	[MedicalIssueCount] [smallint] NULL,
	[MedicalBadgeEnabled] [bit] NULL,
	[MedicalLastChangedDate] [datetime] NULL,
	[UNCPictureFileName] [varchar](127) NULL,
	[CloudCardDownloadDt] [varchar](14) NULL,
 CONSTRAINT [PK_BadgeMaster] PRIMARY KEY NONCLUSTERED 
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

--
-- STEP 3: RECREATE BADGEMASTER TABLE KEYS, INDEXES AND CONSTRAINTS
--

SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeCardId]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE UNIQUE CLUSTERED INDEX [NCX_BadgeCardId] ON [dbo].[BadgeMaster]
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

GO
/****** Object:  Index [NCX_BadgeMaster_ADISIDChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_ADISIDChangeDt] ON [dbo].[BadgeMaster]
(
	[ADISIDChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_BadgeMasterID]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BadgeMasterID] ON [dbo].[BadgeMaster]
(
	[BadgeMasterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_BMCardSource]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BMCardSource] ON [dbo].[BadgeMaster]
(
	[BMCardSource] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_BMCardSourceChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BMCardSourceChangeDt] ON [dbo].[BadgeMaster]
(
	[BMCardSourceChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_BMCardSourceOverride]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BMCardSourceOverride] ON [dbo].[BadgeMaster]
(
	[BMCardSourceOverride] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_BMObsolete]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BMObsolete] ON [dbo].[BadgeMaster]
(
	[BMObsolete] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_BMObsolete_MedRecordId_BMCardSource]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BMObsolete_MedRecordId_BMCardSource] ON [dbo].[BadgeMaster]
(
	[BMObsolete] ASC,
	[MedRecordId] ASC,
	[BMCardSource] ASC
)
INCLUDE([IdentNo],[CardId],[EmpID],[NationalID],[BadgeMasterID]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_BMSyncDate_BMSyncStatus]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_BMSyncDate_BMSyncStatus] ON [dbo].[BadgeMaster]
(
	[BMSyncDate] ASC,
	[BMSyncStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_CardCreateDate]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_CardCreateDate] ON [dbo].[BadgeMaster]
(
	[CardCreateDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_CardStatus]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_CardStatus] ON [dbo].[BadgeMaster]
(
	[CardStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_CardType]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_CardType] ON [dbo].[BadgeMaster]
(
	[CardType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_EliotFormattedNameChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_EliotFormattedNameChangeDt] ON [dbo].[BadgeMaster]
(
	[EliotFormattedNameChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_EmpID]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_EmpID] ON [dbo].[BadgeMaster]
(
	[EmpID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_EmpIDChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_EmpIDChangeDt] ON [dbo].[BadgeMaster]
(
	[EmpIDChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_ExpirationChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_ExpirationChangeDt] ON [dbo].[BadgeMaster]
(
	[ExpirationChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_IdentNo]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_IdentNo] ON [dbo].[BadgeMaster]
(
	[IdentNo] ASC,
	[CardType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_IdentNo_Obs_Inc_cardID_LostCardCode_BMCardSource]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_IdentNo_Obs_Inc_cardID_LostCardCode_BMCardSource] ON [dbo].[BadgeMaster]
(
	[IdentNo] ASC,
	[BMObsolete] ASC
)
INCLUDE([CardId],[LostCardCode],[BMCardSource]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_LostCardCode]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_LostCardCode] ON [dbo].[BadgeMaster]
(
	[LostCardCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_MedRecordID]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_MedRecordID] ON [dbo].[BadgeMaster]
(
	[MedRecordId] ASC
)
INCLUDE([IdentNo],[CardId],[LastName],[FirstName],[Title],[CardType],[CardStatus],[LostCardCode],[LCCChangeDate],[RecordCreateDate],[BatchMaintDate],[OnLineMaintDate],[ChangedBy],[CardCreateDate],[ExpirationDate],[OriginalStudentId],[TypeStudent],[StudentId],[StudentStatus],[StudentPrimeDiv],[TypeEmployee],[EmployeeStatus],[FacultyStaffDept],[Affiliation],[PictureFileName],[Flag1],[Flag2],[Flag3],[EmpID],[IDonCard],[LCConCard],[PrimaryRole],[NationalID],[BadgeMasterID],[UsingBMID],[CardIDChangeDt],[NameChangeDt],[ADISIDChangeDt],[EmpIDChangeDt],[StudentIdChangeDt],[BMSyncDate],[BMSyncStatus],[BMObsolete],[BMCardSource],[IDAChangeDt],[IDAChangeUID],[ADISID],[altFirstName],[altMiddleName],[ADISRelation],[BMCardSourceOverride],[BMCardSourceChangeDt],[EliotFormattedName],[EliotFormattedNameChangeDt],[Organization],[Telephone],[RequestorLastName],[RequestorFirstName],[RequestorOrganization],[RequestorTelephone],[AccessRequested],[ExpirationChangeDt],[OrganizationChangeDt]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_NameChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_NameChangeDt] ON [dbo].[BadgeMaster]
(
	[NameChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_NationalID]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_NationalID] ON [dbo].[BadgeMaster]
(
	[NationalID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [ncx_badgemaster_obs_expdt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [ncx_badgemaster_obs_expdt] ON [dbo].[BadgeMaster]
(
	[BMObsolete] ASC,
	[ExpirationDate] ASC
)
INCLUDE([IdentNo],[CardId],[LastName],[FirstName],[Title],[CardType],[LostCardCode],[StudentId],[EmpID],[BMCardSource],[ADISID],[Organization]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [ncx_badgemaster_obs_expdt_syncdt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [ncx_badgemaster_obs_expdt_syncdt] ON [dbo].[BadgeMaster]
(
	[BMObsolete] ASC,
	[ExpirationDate] ASC,
	[BMSyncDate] ASC
)
INCLUDE([IdentNo],[LastName],[FirstName],[Title],[CardType],[StudentId],[EmpID],[BMCardSource],[ADISID],[Organization],[CardId],[CardIDChangeDt]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Organization_Lname_Fname]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Organization_Lname_Fname] ON [dbo].[BadgeMaster]
(
	[Organization] ASC,
	[LastName] ASC,
	[FirstName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_OrganizationChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_OrganizationChangeDt] ON [dbo].[BadgeMaster]
(
	[OrganizationChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_StudentIdChangeDt]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_StudentIdChangeDt] ON [dbo].[BadgeMaster]
(
	[StudentIdChangeDt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_WUp_Prov]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_WUp_Prov] ON [dbo].[BadgeMaster]
(
	[BMObsolete] ASC
)
INCLUDE([IdentNo],[CardId],[LastName],[FirstName],[Title],[CardType],[CardStatus],[LostCardCode],[LCCChangeDate],[RecordCreateDate],[BatchMaintDate],[OnLineMaintDate],[ChangedBy],[CardCreateDate],[ExpirationDate],[OriginalStudentId],[TypeStudent],[StudentId],[StudentStatus],[StudentPrimeDiv],[TypeEmployee],[EmployeeStatus],[FacultyStaffDept],[Affiliation],[PictureFileName],[Flag1],[Flag2],[Flag3],[IDonCard],[LCConCard],[PrimaryRole],[NationalID],[BadgeMasterID],[UsingBMID],[CardIDChangeDt],[BMSyncDate],[BMSyncStatus],[BMCardSource],[MedRecordId],[BMCardSourceChangeDt]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeStudentId]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeStudentId] ON [dbo].[BadgeMaster]
(
	[StudentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON

ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_CardId]  DEFAULT ('') FOR [CardId]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_LostCardCode]  DEFAULT ((1)) FOR [LostCardCode]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_RecordCreateDate]  DEFAULT (getdate()) FOR [RecordCreateDate]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_UsingBMID]  DEFAULT ('') FOR [UsingBMID]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_BMSyncDate]  DEFAULT (getdate()) FOR [BMSyncDate]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_BMSyncStatus]  DEFAULT ('N') FOR [BMSyncStatus]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_BMObsolete]  DEFAULT ('N') FOR [BMObsolete]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_BMCardSource]  DEFAULT ('D') FOR [BMCardSource]
GO
ALTER TABLE [dbo].[BadgeMaster] ADD  CONSTRAINT [DF_BadgeMaster_BMCardSourceOverride]  DEFAULT ('N') FOR [BMCardSourceOverride]
GO
ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_OrigDt]  DEFAULT (getdate()) FOR [OrigDt]
GO
ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_MaintDt]  DEFAULT (getdate()) FOR [MaintDt]
GO
ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_Obsolete]  DEFAULT ('N') FOR [Obsolete]
GO
ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_UsingBMID]  DEFAULT ('N') FOR [UsingBMID]
GO
ALTER TABLE [dbo].[BadgeMaster_Contractor]  WITH CHECK ADD  CONSTRAINT [BC_RANGE_CHECK] CHECK  ((isnumeric([CardId])=(1) AND len([CardId])=(9)))
GO
ALTER TABLE [dbo].[BadgeMaster_Contractor] CHECK CONSTRAINT [BC_RANGE_CHECK]
GO

-- 
-- STEP 4: restore data back into badgemaster from badgemaster_bck_20240307
--
INSERT INTO dbo.BadgeMaster SELECT * FROM dbo.badgemaster_bck_20240321

