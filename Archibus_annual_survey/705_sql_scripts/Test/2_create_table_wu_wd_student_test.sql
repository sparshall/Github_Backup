USE [WusmArchibus]
GO

/****** Object:  Table [afm].[wu_wd_student]    Script Date: 9/17/2024 8:33:54 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_wd_student]') AND type in (N'U'))
DROP TABLE [afm].[wu_wd_student]
GO

/****** Object:  Table [afm].[wu_wd_student]    Script Date: 9/17/2024 8:33:54 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [afm].[wu_wd_student](
	[StudentId] [nvarchar](450) NOT NULL,
	[UniversalId] [nvarchar](max) NULL,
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
	[sort_order] int not null,
	[EmailAddr] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


