USE [Student_Info]
GO
/****** Object:  Table [dbo].[BadgeMaster]    Script Date: 3/6/2024 6:56:09 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BadgeMaster](
	[IdentNo] [int] IDENTITY(1,1) NOT NULL,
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
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeCardId]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE UNIQUE CLUSTERED INDEX [NCX_BadgeCardId] ON [dbo].[BadgeMaster]
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BadgeMaster_Contractor]    Script Date: 3/6/2024 6:56:09 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BadgeMaster_Contractor](
	[CardIdAuto] [int] NOT NULL,
	[CardId] [char](9) NULL,
	[BadgemasterID] [char](9) NULL,
	[LastName] [varchar](25) NULL,
	[FirstName] [varchar](25) NULL,
	[CardType] [char](3) NULL,
	[CardStatus] [char](1) NULL,
	[LostCardCode] [int] NULL,
	[CardCreateDate] [datetime] NULL,
	[ExpirationDate] [datetime] NULL,
	[Affiliation] [varchar](20) NULL,
	[BMSyncDate] [datetime] NULL,
	[Organization] [varchar](150) NULL,
	[Telephone] [varchar](25) NULL,
	[RequestorLastName] [varchar](25) NULL,
	[RequestorFirstName] [varchar](25) NULL,
	[RequestorOrganization] [varchar](150) NULL,
	[RequestorTelephone] [varchar](25) NULL,
	[AccessRequested] [varchar](150) NULL,
	[UNCPictureFileName] [varchar](127) NULL,
PRIMARY KEY CLUSTERED 
(
	[CardIdAuto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BadgeMaster_Med]    Script Date: 3/6/2024 6:56:09 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BadgeMaster_Med](
	[bmm_id_no] [int] IDENTITY(1,1) NOT NULL,
	[RecordId] [varchar](255) NULL,
	[BadgeNo] [varchar](255) NULL,
	[LostCardCode] [int] NULL,
	[Enabled] [varchar](255) NULL,
	[LastName] [varchar](255) NULL,
	[FirstName] [varchar](255) NULL,
	[SSN] [varchar](255) NULL,
	[DtChanged] [datetime] NULL,
	[BadgeIssued] [char](1) NULL,
	[OrigDt] [datetime] NULL,
	[MaintDt] [datetime] NULL,
	[Obsolete] [char](1) NULL,
	[UsingBMID] [char](1) NULL,
	[BMIDChangeDt] [datetime] NULL,
	[BMIDNotification] [char](1) NULL,
	[MedBMIDinSync] [char](1) NULL,
	[ChangedBy] [varchar](10) NULL,
 CONSTRAINT [PK_BadgeMaster_Med] PRIMARY KEY CLUSTERED 
(
	[bmm_id_no] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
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
GO
/****** Object:  Index [NCX_BadgeMaster_Med_BadgeIssued]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_BadgeIssued] ON [dbo].[BadgeMaster_Med]
(
	[BadgeIssued] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Med_BadgeNo]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_BadgeNo] ON [dbo].[BadgeMaster_Med]
(
	[BadgeNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_Med_DtChanged]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_DtChanged] ON [dbo].[BadgeMaster_Med]
(
	[DtChanged] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Med_Enabled]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_Enabled] ON [dbo].[BadgeMaster_Med]
(
	[Enabled] ASC,
	[Obsolete] ASC
)
INCLUDE([RecordId],[BadgeNo]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [NCX_BadgeMaster_Med_LostCardCode]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_LostCardCode] ON [dbo].[BadgeMaster_Med]
(
	[LostCardCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [ncx_badgemaster_med_obs]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [ncx_badgemaster_med_obs] ON [dbo].[BadgeMaster_Med]
(
	[Obsolete] ASC
)
INCLUDE([RecordId],[BadgeNo],[LostCardCode]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Med_Obsolete]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_Obsolete] ON [dbo].[BadgeMaster_Med]
(
	[Obsolete] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Med_RecordId]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_RecordId] ON [dbo].[BadgeMaster_Med]
(
	[RecordId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Med_RecordID_Obsolete]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_RecordID_Obsolete] ON [dbo].[BadgeMaster_Med]
(
	[RecordId] ASC,
	[Obsolete] ASC
)
INCLUDE([DtChanged],[OrigDt],[MaintDt],[BadgeNo],[LostCardCode]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [NCX_BadgeMaster_Med_SSN]    Script Date: 3/6/2024 6:56:09 PM ******/
CREATE NONCLUSTERED INDEX [NCX_BadgeMaster_Med_SSN] ON [dbo].[BadgeMaster_Med]
(
	[SSN] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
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
/****** Object:  Trigger [dbo].[tr_badgemaster_instead_ins]    Script Date: 3/6/2024 6:56:09 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/****** Object:  Trigger dbo.tr_badgemaster_ins    Script Date: 10/29/2006 12:21:14 PM ******/

CREATE  TRIGGER [dbo].[tr_badgemaster_instead_ins]
ON [dbo].[BadgeMaster]
Instead of Insert
AS
/***********************************************************************/
/* 20061029  jdc  Wrote trigger                                        
 Note that this trigger is designed for single Inserts only. It will fail 
 on Insert Into operations on this table.

History
	20121120 jwj Added '97' cards to Case #2 to skip BMID generation
	20221101 tpt Added '75' cards tp case #2 to skip BMID generation for cards coming from dbo.Badgemaster_Contractor
	             Add 6 previously missed columns and 1 new column
	
Test (PreCutover)
-- Test Case #1
Insert dbo.badgeMaster
(CardId, LastName,FirstName,CardType, CardStatus)
Values ('ABCTEST21', 'JDCTestperson', 'John', 'S', 'A')

Select * From Badgemaster Where CardID = 'ABCTEST21'
Select * From Badgemaster Where LastName = 'JDCTestperson'

**************************
Test (Post Cutover):
-- Test Case #3
Insert dbo.badgeMaster
(CardId, LastName,FirstName,CardType, CardStatus)
Values ('ABCTEST14', 'JDCTestperson', 'Ted', 'S', 'A')

Select * From Badgemaster Where CardID = 'ABCTEST14'
Select * From Badgemaster Where LastName = 'JDCTestperson'

-- Test Case #1
Insert dbo.badgeMaster
(CardId, LastName,FirstName,CardType, CardStatus, NationalID )
Values ('', 'JDCTestperson', 'Bob', 'S', 'A', 'ABCTEST13')

Select * From Badgemaster Where NationalID = 'ABCTEST13'
Select * From Badgemaster Where LastName = 'JDCTestperson'

-- Test Case #3 with Null CardId (should default to '')
Insert dbo.badgeMaster
(NationalID, LastName,FirstName,CardType, CardStatus)
Values ('ABCTEST15', 'JDCTestperson', 'Zac', 'S', 'A')

Select * From Badgemaster Where CardID = 'ABCTEST15'
Select * From Badgemaster Where LastName = 'JDCTestperson'


*/
/***********************************************************************/
   -- Declare Trigger Control Vaiables
   DECLARE @au_rows            int,  @SysUserN    varchar(30),   @HostNM  varchar(30),
           @SysUser            int,  @tdate          datetime,   
           @LAction        char(2),  @fetch               int,   
           @err_cd             int

   -- Declare Table variables
   DECLARE @cardid		varchar(9),
	   @NationalId		varchar(9),
	   @BadgemasterID	varchar(9),
	   @UsingBMID		char(1),
           @newcardid		varchar(9)

   -- Delcare Data Variabls
   Declare @BMID		varchar(9)
          
   SELECT  @SysUserN   = SUSER_SNAME(), 
           @HostNM     = HOST_NAME(),
           @SysUser    = SUSER_SID(),
           @tdate      = GETDATE()

   IF      @HostNM IS NULL   SELECT @HostNM = ''
/***********************************************************************/
/* Turn on row no count                                                */
/***********************************************************************/
   SET NOCOUNT ON
/***********************************************************************/
/* Check to see if user name InfoSysNT.  If so this means we don't     */
/* want to perform any trigger functions.                              */
/***********************************************************************/
   SELECT  @sysUserN   =  LOWER( @sysUserN )
   IF      @sysUserN   =  'infosysnt'   GOTO    TRIG_END   
/***********************************************************************/
/* Check to see if multiple rows if so go to multiple row processing   */
/* DO NOT CHANGE THE VALUE OF @au_rows AFTER THIS POINT.  IT IS USED   */
/* TO CONTROL FLOW FOR SUBROUTINE                                      */
/***********************************************************************/
   SELECT  @au_rows = count(*)
   FROM    inserted   WITH ( NOLOCK )
   IF      @au_rows < 1    GOTO  TRIG_END
   IF      @au_rows > 1    
   Begin
	Set @err_cd = -10	-- multi row error
	GOTO  TRIG_END
   End
/***********************************************************************/
/* Process single row updates                                          */
/***********************************************************************/
/* Select information from inserted rows                               */
   SELECT  @cardid		= CardID,
	   @NationalId		= NationalID,
	   @BadgemasterID	= BadgeMasterID
   FROM    inserted    WITH (NOLOCK)
   SELECT  @err_cd = @@ERROR
   IF      @err_cd <> 0      GOTO  EVAL_RESULTS
 
/***********************************************************************/
/* Process Insert                                        */
/***********************************************************************/

-- ********* Start Pre-Cutover Section
-- Remove the section at cutover
/*  Prior to Cutover, there is two cases. 

    Pre Case #1
    The CardID should be '' (the empty string
    default and the National ID should be the SSN (using the the old cardid view to
    to the initial insert.
    So, create the new BMID, copy SSN from NationalID to CardID and set UsingBMID to 'N'

    Pre case #2
    The CardId is the SSN (insert done without view)
    Create BMID and copy the CardID value to National ID
*/
/*
    --  Pre Case #1
    If @cardid = ''
    Begin
        -- Get a unique badgemaster ID
	exec bgp_generate_badgemasterId  @rBMID = @BMID Output
	
	-- Insert the  row, seting the new CardID = NationalID and BadgeMaster ID = @BMID and
	-- setting the usingBMID flag to negative. Presumable, NationalID contains
	-- the SSN.
	Set @UsingBMID = 'N'
        Set @newcardid = @NationalId

	Goto Insert_Badgemaster
     End
     Else  -- Pre case #2
     Begin
	-- Get a unique badgemaster ID
	exec bgp_generate_badgemasterId  @rBMID = @BMID Output

        -- The CardId is not blank. It will be the new CArdID as well as the National ID
	Set @UsingBMID = 'N'
        Set @newcardid = @cardid
        Set @NationalId = @cardid
        Goto Insert_Badgemaster
     End
*/
-- ********* End Pre-Cutover Scction



-- *************** Start Post-Cutover Section ********************
   /* Check CardID to see what action to take.
	Case 1 CardID = "" Create new BMID and place in CardID and in BadgeMasterID
	Case 2 Left(CardID) = '92' assume this is a BMID and copy the BadgeMasterID
	Case 3 Left(CardID) <> '92' assume is SSN, Copy to National ID and create new
		BMID and palce in CardID and In BadgemasterID
	In all cases, set UsingBMID to 'Y'

   */
	-- Case #1
	If @cardid = ''
	Begin
		-- Get a unique badgemaster ID
		exec bgp_generate_badgemasterId  @rBMID = @BMID Output
	
		-- Insert the  row, seting the CardID and BadgeMaster ID = @BMID and
		-- setting the usingBMID flag to positive. Presumable, NationalID contains
		-- the SSN.
		Set @UsingBMID = 'Y'
                Set @newcardid = @BMID
		Goto Insert_Badgemaster
	End

	-- Case #2
	If Left(@cardid, 2) = '92' OR Left(@cardid, 2) = '97' OR Left(@cardid, 2) = '75'
	Begin
		-- This is a predefined BMID. In practice this should not happen. It is
		-- better to let this process calculate BMID to ensure uniqueness.
		-- Presumably, NationalID contains the SSN.
		Set @BMID = @cardid	
                Set @newcardid = @cardid
		Set @UsingBMID = 'Y'
		Goto Insert_Badgemaster
	end
	Else	-- Case #3 @CardId <> '92'
	Begin
	
		-- This is standard case: an insert being done with the cardID = SSN.
		-- Get a unique badgemaster ID
		exec bgp_generate_badgemasterId  @rBMID = @BMID Output
		
		-- Set the NationalID = CardId
		Set @NationalId = @CardId
		Set @newcardid = @BMID
		Set @UsingBMID = 'Y'
		Goto Insert_Badgemaster
	End
-- *************** End Post-Cutover Section ******************** 

Insert_Badgemaster:
	-- This is the acutal Insert into the Table. Update this Code if their are changes to the
	-- columns in the table (columns added or removed).
	Insert dbo.Badgemaster
	(CardId, LastName,FirstName,Title,CardType,CardStatus,LostCardCode,LCCChangeDate,RecordCreateDate,
	BatchMaintDate,OnLineMaintDate,ChangedBy,CardCreateDate,ExpirationDate,OriginalStudentId,										-- < CardCreateDate added
	TypeStudent,StudentId,StudentStatus,StudentPrimeDiv,TypeEmployee,EmployeeStatus,FacultyStaffDept,
	Affiliation,PictureFileName,Flag1,Flag2,Flag3,EmpID,IDonCard,LCConCard,PrimaryRole,
	NationalID,BadgemasterID,UsingBMID,CardIDChangeDt,
	BMSyncDate,BMSyncStatus,BMObsolete,BMCardSource,IDAChangeDt,IDAChangeUID, ADISID, altFirstName, altMiddleName, ADISRelation,
	MedRecordId, BMCardSourceOverride, BMCardSourceChangeDt, EliotFormattedName, EliotFormattedNameChangeDt, Organization,
	Telephone, RequestorLastName, RequestorFirstName, RequestorOrganization, RequestorTelephone, AccessRequested, ExpirationChangeDt, 
	OrganizationChangeDt, FirstNamePrefSub, FullNameofRecord, MedicalBadgeNumber, MedicalIssueCount, MedicalBadgeEnabled, 
	MedicalLastChangedDate, UNCPictureFileName)

	SELECT @newcardid, LastName,FirstName,Title,CardType,CardStatus,LostCardCode,LCCChangeDate,RecordCreateDate,
	BatchMaintDate,OnLineMaintDate,ChangedBy,CardCreateDate,ExpirationDate,OriginalStudentId,										-- < CardCreateDate added
	TypeStudent,StudentId,StudentStatus,StudentPrimeDiv,TypeEmployee,EmployeeStatus,FacultyStaffDept,
	Affiliation,PictureFileName,Flag1,Flag2,Flag3,EmpID,IDonCard,LCConCard,PrimaryRole,
	@NationalId,@BMID,@UsingBMID,CardIDChangeDt,
	BMSyncDate,BMSyncStatus,BMObsolete,BMCardSource,IDAChangeDt,IDAChangeUID,  ADISID, altFirstName, altMiddleName, ADISRelation,
	MedRecordId, BMCardSourceOverride, BMCardSourceChangeDt, EliotFormattedName, EliotFormattedNameChangeDt, Organization,
	Telephone, RequestorLastName, RequestorFirstName, RequestorOrganization, RequestorTelephone, AccessRequested, ExpirationChangeDt, 
	OrganizationChangeDt, FirstNamePrefSub, FullNameofRecord, MedicalBadgeNumber, MedicalIssueCount, MedicalBadgeEnabled, 
	MedicalLastChangedDate, UNCPictureFileName
	FROM    inserted    WITH (NOLOCK)
                                          

   SELECT @err_cd = @@ERROR
   IF     @err_cd <> 0     GOTO  EVAL_RESULTS

----if a contractor or guest card is inserted in Badgemaster, insert it into Badgemaster_Contractor
---- set a session_context variable b_x_bc_trigger to value 'tr_bm_contractor_update' so that the Badgemaster_Contractor insert trigger doesn't fire and try to insert the changed Badgemaster row again
--if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
--BEGIN

--  if ((select count(i.IdentNo) 
--       from inserted i
--	   where (i.CardType like 'C%' or i.CardType = 'G')
--       and i.BMObsolete = 'N'
--	   ) > 0)
--  BEGIN

--    EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_badgemaster_instead_ins'

--    INSERT Badgemaster_Contractor
--    (        CardIdAuto,
--             CardId, 
--             BadgemasterID,
--             LastName, 
--	    	 FirstName, 
--		     CardType,
--    		 CardStatus, 
--	    	 LostCardCode,
--		     CardCreateDate,	-- < CardCreateDate added
--    		 ExpirationDate, 
--             Affiliation,
--		     BMSyncDate,
--    		 Organization, 
--	    	 Telephone, 
--		     RequestorLastName, 
--    		 RequestorFirstName, 
--	    	 RequestorOrganization, 
--		     RequestorTelephone, 
--    		 AccessRequested, 
--	    	 UNCPictureFileName
--    )
--    select   cast((CASE
--                    WHEN i.UsingBMID = 'N' THEN i.CardId
--                    WHEN i.UsingBMID = 'Y' THEN i.BadgeMasterID
--               END) as int) as CardIdAuto, 

--         CASE
--               WHEN i.UsingBMID = 'N' THEN i.CardId
--               WHEN i.UsingBMID = 'Y' THEN i.BadgeMasterID
--         END as CardId, 
--         i.BadgeMasterID,
--         i.LastName, 
--		 i.FirstName, 
--		 i.CardType,
--		 i.CardStatus, 
--		 i.LostCardCode,
--		 i.CardCreateDate,	-- < CardCreateDate added
--		 i.ExpirationDate, 
--		 i.Affiliation,
--		 i.BMSyncDate,
--		 i.Organization, 
--		 i.Telephone, 
--		 i.RequestorLastName, 
--		 i.RequestorFirstName, 
--		 i.RequestorOrganization, 
--		 i.RequestorTelephone, 
--		 i.AccessRequested, 
--		 i.UNCPictureFileName
--    from inserted i
--	where (i.CardType like 'C%' or i.CardType = 'G')
--    and i.BMObsolete = 'N'
--  END
--END
--ELSE
--BEGIN
--  EXEC sp_set_session_context 'b_x_bc_trigger', null
--END


/***********************************************************************/
/* In this section evaluate results of SQL actions.                    */
/***********************************************************************/
   EVAL_RESULTS:
   IF    @err_cd <> 0
   BEGIN
	If @err_cd = -10
	Begin
		RAISERROR('badgemaster instead of insert trigger multi-row error: %d.',2,-1,@err_cd )
         	ROLLBACK TRANSACTION
	end
	Else
	Begin
         	RAISERROR('badgemaster instead of insert trigger generated SQL Server error: %d.',2,-1,@err_cd )
         	ROLLBACK TRANSACTION
	End 
   END
   TRIG_END:
GO
ALTER TABLE [dbo].[BadgeMaster] ENABLE TRIGGER [tr_badgemaster_instead_ins]
GO
/****** Object:  Trigger [dbo].[tr_badgemaster_update]    Script Date: 3/6/2024 6:56:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TRIGGER [dbo].[tr_badgemaster_update] ON [dbo].[BadgeMaster]
AFTER UPDATE
AS
/************************************************************************/
/*									                                    */
/* This is the update trigger for BadgeMaster.  It updated the 		    */
/* LCCChangeDate whenever the LostCardCode prior to update is greater 	*/
/* than zero.								                            */
/*									                                    */
/* 2007-01-09 jwj Now also sets BMSyncDate on changes to the LCC,   	*/
/*                CardID, StudentID, or EmpID				            */
/* 2007-08-13 jwj Removed updates for StudentID and EmpID, since        */
/*                those are now handled by another process              */
/* 2008-01-02 jwj Added setting NameChangeDt, ADISIDChangeDt, EmpIDChangeDt, */
/*                StudentIdChangeDt columns                             */
/* 2009-08-19 jwj Added setting BMCardSource column                     */
/* 2010-03-17 jwj Added setting EliotFormattedName column               */
/* 2012-11-27 jwj Added setting Expiration and Organization columns     */
/* 2022-06-29 tpt Added support for the UNCPictureFileName > PictureFileName automation */
/* 2022-10-31 tpt Added support for syncing the data between Badgemaster and Badgemaster_Contractor */
/*                                                                      */
/************************************************************************/

IF UPDATE   ( LostCardCode )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.LCCChangeDate  =  getdate()
			,dbo.Badgemaster.BMSyncDate  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.LostCardCode <> Deleted.LostCardCode )  OR 
		  ( Deleted.LostCardCode is Null )   )    
    END
IF UPDATE   ( CardId )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.BMSyncDate  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.CardId <> Deleted.CardId )  OR 
		  ( Deleted.CardId is Null )   )    
    END
IF UPDATE   ( BMCardSource )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.BMSyncDate  =  getdate()
         			,dbo.BadgeMaster.BMCardSourceChangeDt = GETDATE()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )
    END
IF UPDATE   ( LastName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.LastName <> Deleted.LastName )  OR 
		  ( Deleted.LastName is Null )   )    
    END
IF UPDATE   ( FirstName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.FirstName <> Deleted.FirstName )  OR 
		  ( Deleted.FirstName is Null )   )    
    END
IF UPDATE   ( altFirstName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.altFirstName <> Deleted.altFirstName )  OR 
		  ( Deleted.altFirstName is Null )   )    
    END
IF UPDATE   ( altMiddleName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.altMiddleName <> Deleted.altMiddleName )  OR 
		  ( Deleted.altMiddleName is Null )   )    
    END
IF UPDATE   ( Title )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.Title <> Deleted.Title )  OR 
		  ( Deleted.Title is Null )   )    
    END
IF UPDATE   ( ADISID )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.ADISIDChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.ADISID <> Deleted.ADISID )  OR 
		  ( Deleted.ADISID is Null )   )    
    END
IF UPDATE   ( EmpID )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.EmpIDChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.EmpID <> Deleted.EmpID )  OR 
		  ( Deleted.EmpID is Null )   )    
    END
IF UPDATE   ( StudentId )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.StudentIdChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.StudentId <> Deleted.StudentId )  OR 
		  ( Deleted.StudentId is Null )   )    
    END

IF UPDATE   ( EliotFormattedName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.EliotFormattedNameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.EliotFormattedName <> Deleted.EliotFormattedName )  OR 
		  ( Deleted.EliotFormattedName is Null )   )    
    END

IF UPDATE   ( ExpirationDate )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.ExpirationChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.ExpirationDate <> Deleted.ExpirationDate )  OR 
		  ( Deleted.ExpirationDate is Null )   )    
    END

IF UPDATE   ( Organization )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.OrganizationChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.Organization <> Deleted.Organization )  OR 
		  ( Deleted.Organization is Null )   )    
    END

-- If UNCPictureFileName and/or PictureFileName are updated - Begin
    DECLARE @SharePath varchar(MAX)
    DECLARE @MappedPath varchar(MAX)
    set @MappedPath = 'G:\'
if @@SERVERNAME = 'WUIT-S-12471'  --Use the test file path if on the test database server
    set @SharePath = '\\sisdbtest.wustl.edu\Pictures\'
ELSE
    set @SharePath = '\\sisdb.wustl.edu\Pictures\';

--CASE 1
--UNCPictureFileName has been changed
--This occurs even when PictureFileName has been changed as well.  UNCPictureFileName gets precedence to PictureFileName
    IF isnull((SELECT 1 
               FROM Badgemaster,          
                    inserted i, 
                    deleted d 
               WHERE Badgemaster.Identno = i.IdentNo 
	           AND i.IdentNo = d.Identno 
                   AND isnull(i.UNCPictureFileName, 'X') <> isnull(d.UNCPictureFileName, 'X') 
              ), 0
             ) = 1
    BEGIN
--Push UNCPictureFileName to PictureFileName
    UPDATE    BadgeMaster
        SET Badgemaster.PictureFileName = REPLACE(i.UNCPictureFileName, @SharePath, @MappedPath)
        FROM BadgeMaster,
             inserted i,
             deleted d
        WHERE    BadgeMaster.IdentNo = i.IdentNo
            AND    i.IdentNo = d.IdentNo
            AND    isnull(i.UNCPictureFileName, 'X') <> isnull(d.UNCPictureFileName, 'X')
    END

--CASE 2
--PictureFileName has been changed but UNCPictureFileName has not
    ELSE IF  isnull((SELECT 1 
                     FROM Badgemaster, 
                         inserted i, 
                         deleted d 
                     WHERE Badgemaster.Identno = i.IdentNo 
	                 AND i.IdentNo = d.Identno 
	                 AND isnull(i.PictureFileName, 'X') <> isnull(d.PictureFileName, 'X') 
	                 AND (isnull(i.PictureFileName, 'X') <> REPLACE(isnull(i.PictureFileName, 'X'), @MappedPath, @SharePath)
					      OR
						  isnull(i.PictureFileName, 'X') = 'X'
						  )
	                 AND isnull(i.UNCPictureFileName, 'X') = isnull(d.UNCPictureFileName, 'X') 
                    ), 0
                   ) = 1
    BEGIN
--Push PictureFileName to UNCPictureFileName
    UPDATE    BadgeMaster
        SET Badgemaster.UNCPictureFileName = REPLACE(i.PictureFileName, @MappedPath, @SharePath)
        FROM BadgeMaster,
             inserted i,
             deleted d
        WHERE    BadgeMaster.IdentNo = i.IdentNo
            AND    i.IdentNo = d.IdentNo
            AND    isnull(i.PictureFileName, 'X') <> isnull(d.PictureFileName, 'X')
            AND    isnull(i.UNCPictureFileName, 'X') = isnull(d.UNCPictureFileName, 'X')
    END
-- If UNCPictureFileName and/or PictureFileName are updated - End

-- sync updates to Contractor cards to Badgemaster_Contractor - Begin
-- use a session_context variable b_x_bc_trigger to determine if the update to the table is local (value NULL) or from the Badgemaster_Contractor update trigger (value 'tr_bm_contractor_update')
-- if it is local, sync the update to Badgemaster_Contractor.  If it is from tr_bm_contractor_update, do not sync it back or an infinite loop will be created
begin
--print 'tr_badgemaster_update'
--print '-b_x_bc_trigger:  ' + cast(isnull(SESSION_CONTEXT(N'b_x_bc_trigger'), 'NULL') as varchar(32))
  if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_badgemaster_update'

    update b
    set      LastName = i.LastName, 
	    	 FirstName = i.FirstName, 
		     CardType = i.CardType, 
		     CardStatus = i.CardStatus, 
		     LostCardCode = i.LostCardCode,
	         CardCreateDate = i.CardCreateDate,	-- < CardCreateDate added
		     ExpirationDate = i.ExpirationDate, 
             Affiliation = i.Affiliation,
		     BMSyncDate = i.BMSyncDate, 
		     Organization = i.Organization, 
		     Telephone = i.Telephone, 
		     RequestorLastName = i.RequestorLastName, 
		     RequestorFirstName = i.RequestorFirstName, 
		     RequestorOrganization = i.RequestorOrganization, 
		     RequestorTelephone = i.RequestorTelephone, 
		     AccessRequested = i.AccessRequested, 
		     UNCPictureFileName = i.UNCPictureFileName
    FROM BadgeMaster_Contractor b
    INNER JOIN Badgemaster_BC_CardNumber bc
    on b.CardId = bc.CardId
    INNER JOIN INSERTED i
    on bc.IdentNo = i.IdentNo

  end
  else
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', null
  end
end

--if a contractor card is obsoleted in Badgemaster, delete it from Badgemaster_Contractor
IF UPDATE  ( BMObsolete )
BEGIN
  if ((select count(i.IdentNo) 
      from inserted i
	  inner join deleted d
	  on i.IdentNo = d.IdentNo
	  and (i.CardType like 'C%' or i.CardType = 'G')
	  and i.BMObsolete <> d.BMObsolete
      and i.BMObsolete = 'Y'
	  inner join BadgeMaster_Contractor b
	  on (
	      (i.UsingBMID = 'N' and i.CardId = b.CardId)
		  or
	      (i.UsingBMID = 'Y' and i.BadgeMasterID = b.CardId)
         )
	 ) > 0)
  BEGIN
    delete from BadgeMaster_Contractor
	where CardId in(select b.CardId 
                    from inserted i
	                inner join deleted d
	                on i.IdentNo = d.IdentNo
          	        and (i.CardType like 'C%' or i.CardType = 'G')
	                and i.BMObsolete <> d.BMObsolete
                    and i.BMObsolete = 'Y'
	                inner join BadgeMaster_Contractor b
	                on ((i.UsingBMID = 'N' and i.CardId = b.CardId) or (i.UsingBMID = 'Y' and i.BadgeMasterID = b.CardId)))
  END

--if a contractor card is un-obsoleted in Badgemaster, insert it into Badgemaster_Contractor
-- set a session_context variable b_x_bc_trigger to value 'tr_bm_contractor_update' so that the Badgemaster_Contractor insert trigger doesn't fire and try to insert the changed Badgemaster row again
if ((select count(i.IdentNo) 
      from inserted i
	  inner join deleted d
	  on i.IdentNo = d.IdentNo
	  and (i.CardType like 'C%' or i.CardType = 'G')
	  and i.BMObsolete <> d.BMObsolete
      and i.BMObsolete = 'N'
	 ) > 0)
  BEGIN
EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_badgemaster_update'

INSERT Badgemaster_Contractor
(        CardIdAuto,
         CardId, 
         BadgemasterID,
         LastName, 
		 FirstName, 
		 CardType,
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
         Affiliation,
		 BMSyncDate,
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 UNCPictureFileName
 )
select   cast((CASE
                    WHEN i.UsingBMID = 'N' THEN i.CardId
                    WHEN i.UsingBMID = 'Y' THEN i.BadgeMasterID
               END) as int) as CardIdAuto, 

         CASE
               WHEN i.UsingBMID = 'N' THEN i.CardId
               WHEN i.UsingBMID = 'Y' THEN i.BadgeMasterID
         END as CardId, 
         i.BadgeMasterID,
         i.LastName, 
		 i.FirstName, 
		 i.CardType,
		 i.CardStatus, 
		 i.LostCardCode,
		 i.CardCreateDate,	-- < CardCreateDate added
		 i.ExpirationDate, 
		 i.Affiliation,
		 i.BMSyncDate,
		 i.Organization, 
		 i.Telephone, 
		 i.RequestorLastName, 
		 i.RequestorFirstName, 
		 i.RequestorOrganization, 
		 i.RequestorTelephone, 
		 i.AccessRequested, 
		 i.UNCPictureFileName
      from inserted i
	  inner join deleted d
	  on i.IdentNo = d.IdentNo
	  and (i.CardType like 'C%' or i.CardType = 'G')
	  and i.BMObsolete <> d.BMObsolete
      and i.BMObsolete = 'N'
  END
END
-- sync updates to Contractor cards to Badgemaster_Contractor - End
GO
ALTER TABLE [dbo].[BadgeMaster] ENABLE TRIGGER [tr_badgemaster_update]
GO
/****** Object:  Trigger [dbo].[tr_bm_contractor_insert]    Script Date: 3/6/2024 6:56:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TRIGGER [dbo].[tr_bm_contractor_insert] ON [dbo].[BadgeMaster_Contractor]
--alter TRIGGER [dbo].[tr_bm_contractor_insert] ON [dbo].[BadgeMaster_Contractor]
INSTEAD OF INSERT
AS
BEGIN
  DECLARE @RIGHTNOW datetime
  SET @RIGHTNOW = GETDATE()

-- insert the new card into Badgemaster_Contractor
  INSERT Badgemaster_Contractor
  (      CardIdAuto,
         CardId, 
         BadgemasterID,
         LastName, 
		 FirstName, 
		 CardType,
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
		 BMSyncDate,
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 UNCPictureFileName
  )
  SELECT CardIdAuto,
         cast(CardIdAuto as char(9)) as CardId, 
         cast(CardIdAuto as char(9)) as CardId, 
         LastName, 
		 FirstName, 
		 CardType,
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
		 @RIGHTNOW AS BMSyncDate,
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 UNCPictureFileName
  FROM inserted
   
-- insert the card into Badgemaster
-- use a session_context variable b_x_bc_trigger to determine if the insert to the table is local (value NULL) or from the Badgemaster update trigger (value 'tr_bm_contractor_update') when a row is un-obsoleted
-- if it is local, sync the update to Badgemaster.  If it is from tr_bm_contractor_update, the row already exists in Badgemaster and cannot be inserted again
  if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
  begin

  INSERT BadgeMaster
  (      CardId, 
         LastName, 
		 FirstName, 
		 CardType, 
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
		 PictureFileName, 
		 BadgemasterID, 
		 UsingBMID, 
		 BMSyncDate, 
         BMSyncStatus, 
		 BMObsolete, 
		 BMCardSource, 
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 FirstNamePrefSub, 
		 FullNameofRecord, 
		 UNCPictureFileName
  )
  SELECT cast(CardIdAuto as char(9)) as CardId, 
         LastName, 
		 FirstName, 
		 CardType, 
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
--		 REPLACE(UNCPictureFileName, '\\sisdb.wustl.edu\Pictures\', 'G:\') as PictureFileName, 
		 REPLACE(UNCPictureFileName, case when @@SERVERNAME = 'WUIT-S-12471' then '\\sisdbtest.wustl.edu\Pictures\' else '\\sisdb.wustl.edu\Pictures\' end, 'G:\') as PictureFileName, 
		 CardID as BadgemasterID, 
		 'Y' as UsingBMID, 
		 @RIGHTNOW as BMSyncDate, 
         'Y' as BMSyncStatus, 
		 'N' as BMObsolete, 
		 'D' as BMCardSource, 
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 FirstName as FirstNamePrefSub, 
		 FirstName + ' ' + LastName as FullNameofRecord, 
		 UNCPictureFileName
  FROM inserted
  end
  else
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', null
  end
END
GO
ALTER TABLE [dbo].[BadgeMaster_Contractor] ENABLE TRIGGER [tr_bm_contractor_insert]
GO
/****** Object:  Trigger [dbo].[tr_bm_contractor_update]    Script Date: 3/6/2024 6:56:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- sync updates to Badgemaster_Contractor to Badgemaster
-- use a session_context variable b_x_bc_trigger to determine if the update to the table is local (value NULL) or from the Badgemaster update trigger (value 'tr_badgemaster_update')
-- if it is local, sync the update to Badgemaster.  If it is from tr_badgemaster_update, do not sync it back or an infinite loop will be created

CREATE TRIGGER [dbo].[tr_bm_contractor_update] ON [dbo].[BadgeMaster_Contractor]
--alter TRIGGER [dbo].[tr_bm_contractor_update] ON [dbo].[BadgeMaster_Contractor]
after update
AS
BEGIN
  DECLARE @RIGHTNOW datetime
  SET @RIGHTNOW = GETDATE()

-- update the existing card in Badgemaster_Contractor
  update   BadgeMaster_Contractor
  set      BMSyncDate = @RIGHTNOW
  where    CardId in( select CardId from inserted )

--print 'tr_bm_contractor_update'
--print '-b_x_bc_trigger:  ' + cast(isnull(SESSION_CONTEXT(N'b_x_bc_trigger'), 'NULL') as varchar(32))
  if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_bm_contractor_update'

    update b
    set      LastName = i.LastName, 
		     FirstName = i.FirstName, 
			 CardType = i.CardType,
		     CardStatus = i.CardStatus, 
		     LostCardCode = i.LostCardCode,
			 CardCreateDate = i.CardCreateDate,	-- < CardCreateDate added
		     ExpirationDate = i.ExpirationDate, 
			 Affiliation = i.Affiliation,
		     BMSyncDate = @RIGHTNOW, 
		     Organization = i.Organization, 
		     Telephone = i.Telephone, 
		     RequestorLastName = i.RequestorLastName, 
		     RequestorFirstName = i.RequestorFirstName, 
		     RequestorOrganization = i.RequestorOrganization, 
		     RequestorTelephone = i.RequestorTelephone, 
		     AccessRequested = i.AccessRequested, 
		     FirstNamePrefSub = i.FirstName, 
		     FullNameofRecord = i.FirstName + ' ' + i.LastName, 
		     UNCPictureFileName = i.UNCPictureFileName
    FROM BadgeMaster b
    INNER JOIN Badgemaster_BC_CardNumber bc
    on b.IdentNo = bc.IdentNo
    INNER JOIN INSERTED i
    on  bc.CardId = i.CardId

  end
  else
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', null
  end
end
GO
ALTER TABLE [dbo].[BadgeMaster_Contractor] ENABLE TRIGGER [tr_bm_contractor_update]
GO
