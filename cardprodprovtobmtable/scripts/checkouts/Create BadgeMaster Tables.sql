

USE [CheckoutsDB]
GO

CREATE TABLE [dbo].[Deltas](
	[IdentNo] [int] NOT NULL,
	[Column] [varchar](255) NOT NULL,
	[SourceValue] [varchar](max),
	[ReplicaValue] [varchar](max)
) ON [PRIMARY]
GO


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
--DROP TABLE [dbo].[BadgeMasterSource]
GO
CREATE TABLE [dbo].[BadgeMasterSource](
	[IdentNo] [int] NOT NULL,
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
 CONSTRAINT [PK_BadgeMasterSource] PRIMARY KEY NONCLUSTERED 
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO



--DROP TABLE [dbo].[BadgeMasterReplica]
GO

CREATE TABLE [dbo].[BadgeMasterReplica](
	[IdentNo] [int] NOT NULL,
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
 CONSTRAINT [PK_BadgeMasterReplica] PRIMARY KEY NONCLUSTERED 
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
