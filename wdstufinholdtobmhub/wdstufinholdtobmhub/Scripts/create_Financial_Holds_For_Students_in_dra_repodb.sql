USE [wdstufinholdtobmhub_v3_dev]
GO

/****** Object:  Table [dbo].[Financial_Holds_For_Students]    Script Date: 8/30/2024 8:59:20 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Financial_Holds_For_Students]') AND type in (N'U'))
DROP TABLE [dbo].[Financial_Holds_For_Students]
GO

/****** Object:  Table [dbo].[Financial_Holds_For_Students]    Script Date: 8/30/2024 8:59:20 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Financial_Holds_For_Students](
	[Student_ID] [varchar](50) NULL,
	[Universal_ID] [varchar](20) NULL,
	[FirstName] [varchar](50) NULL,
	[LastName] [varchar](50) NULL,
	[Academic_Record] [nvarchar](max) NULL,
	[HoldReason] [varchar](50) NULL,
	[Hold_Created_Date] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


