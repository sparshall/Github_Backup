USE [WUSMArchibus_Dev]
GO

/****** Object:  Table [afm].[wu_wd_worker]    Script Date: 3/4/2024 3:53:19 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_wd_student]') AND type in (N'U'))
DROP TABLE [afm].[wu_wd_student]
GO
/****** Object:  Table [afm].[wu_sis_student]    Script Date: 2/27/2024 4:03:27 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
create TABLE [afm].[wu_wd_student](
	[StudentId] [nvarchar](450) NOT NULL,	
	[UniversalId] [nvarchar](max) NULL,	
	[LastName] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[MiddleName] [nvarchar](max) NULL,
	[Suffix] [nvarchar](max) NULL,
	[Prefix] [nvarchar](max) NULL,
	[PreferredLastName] [nvarchar](max) NULL,
	[PreferredFirstName] [nvarchar](max) NULL,
	[PreferredMiddleName] [nvarchar](max) NULL,
	[PreferredSuffix] [nvarchar](max) NULL,
	[PreferredPrefix] [nvarchar](max) NULL,
	[AcademicUnit] [nvarchar](max) NULL,
	[isCurrent] bit NULL,
	[EnrollmentStatus] [nvarchar](max) NULL,
	[isEmployee] bit NULL,
	[EmailAddr] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


