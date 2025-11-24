USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].[bgt_medicalbadgeimportstaging]    Script Date: 1/8/2025 9:53:34 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[bgt_medicalbadgeimportstaging]') AND type in (N'U'))
DROP TABLE [dbo].[bgt_medicalbadgeimportstaging]
GO

/****** Object:  Table [dbo].[bgt_medicalbadgeimportstaging]    Script Date: 1/8/2025 9:53:34 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_medicalbadgeimportstaging](
	[Badge_Number] [bigint] NOT NULL,
	[Employee_ID] [varchar](15) NULL,
	[Student_ID] [varchar](15) NULL,
	[Last_Name] [varchar](64) NULL,
	[First_Name] [varchar](64) NULL,
	[Issue_Code] [int] NOT NULL,
	[Enabled] [int] NOT NULL,
	[Last_Changed] [datetime] NOT NULL
PRIMARY KEY CLUSTERED 
(
	[Badge_Number] ASC,
	[Issue_Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


