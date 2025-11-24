USE [CCURE_Staging]
GO

/****** Object:  Table [dbo].[CCURE_Door_Clearance_for_Athletic_Teams]    Script Date: 8/29/2024 5:34:50 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCURE_Door_Clearance_for_Athletic_Teams]') AND type in (N'U'))
DROP TABLE [dbo].[CCURE_Door_Clearance_for_Athletic_Teams]
GO

/****** Object:  Table [dbo].[CCURE_Door_Clearance_for_Athletic_Teams]    Script Date: 8/29/2024 5:34:50 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CCURE_Door_Clearance_for_Athletic_Teams](
	[Id] [int] IDENTITY(1,1) NOT NULL,
		[Student] [varchar](250) NULL,
	[Academic_Record_Status] [varchar](max) NULL,
	[firstName] [varchar](max) NULL,
	[lastName] [varchar](max) NULL,
	[Student_ID] [nvarchar](max) NULL,
	[Email_Address] [varchar](max) NULL,
	[Class_Standing] [nvarchar](max) NULL,
	[Snapshot] [nvarchar](max) NULL,
	[Athletic_Team_Membership_Event] [varchar](max) NULL,
	[Athletic_Team] [varchar](max) NULL,
	[Effective_Moment] [varchar](max) NULL,
	[Academic_Periods] [nvarchar](max) NULL,
	[Active] [nvarchar](max) NULL,
	[Team_Active] [nvarchar](max) NULL,
	[Athletic_Status] [varchar](max) NULL,
	[NCAA_Code] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


