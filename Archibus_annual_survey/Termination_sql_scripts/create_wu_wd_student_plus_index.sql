USE [WusmArchibus_dev]
GO


if EXISTS(SELECT * FROM sys.indexes WHERE name='NC_wu_wd_student_studentid_universalid' AND object_id = OBJECT_ID('[afm].[wu_wd_student]'))
DROP INDEX [NC_wu_wd_student_studentid_universalid] ON [afm].[wu_wd_student]
GO


/****** Object:  Table [afm].[wu_wd_student]    Script Date: 4/29/2025 9:59:41 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_wd_student]') AND type in (N'U'))
DROP TABLE [afm].[wu_wd_student]
GO


/****** Object:  Table [afm].[wu_wd_student]    Script Date: 4/29/2025 9:59:41 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [afm].[wu_wd_student](
	[StudentId] [nvarchar](450) NOT NULL,
	[UniversalId] [nvarchar](64) NULL,
	[EnrollmentStatus] [nvarchar](max) NULL,
	[LastName] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[Suffix] [nvarchar](max) NULL,
	[Prefix] [nvarchar](max) NULL,
	[PreferredLastName] [nvarchar](max) NULL,
	[PreferredFirstName] [nvarchar](max) NULL,
	[PreferredSuffix] [nvarchar](max) NULL,
	[PreferredPrefix] [nvarchar](max) NULL,
	[AcademicUnit] [nvarchar](max) NULL,
	[isCurrent] [bit] NULL,
	[isActive] [bit] NULL,
	[isEmployee] [bit] NULL,
	[emailtype] [nvarchar](max) NULL,
	[sort_order] [int] NOT NULL,
	[EmailAddr] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

CREATE NONCLUSTERED INDEX [NC_wu_wd_student_studentid_universalid] ON [afm].[wu_wd_student]
(
	[StudentId] ASC,
	[UniversalId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO


GO


