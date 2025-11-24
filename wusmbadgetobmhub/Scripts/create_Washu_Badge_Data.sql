USE [wusmbadgetobmhub_v3_dev]
GO

/****** Object:  Table [dbo].[v_Washu_Badge_Data]    Script Date: 12/11/2024 10:19:48 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Washu_Badge_Data]') AND type in (N'U'))
DROP TABLE [dbo].[Washu_Badge_Data]
GO

/****** Object:  Table [dbo].[Washu_Badge_Data]    Script Date: 12/11/2024 10:19:48 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Washu_Badge_Data](
	[Badge_Number] bigint NOT NULL,
	[Employee_ID] [varchar](15) NULL,
	[Student_ID] [varchar](15) NULL,
	[Last_Name] [varchar](64) NULL,
	[First_Name] [varchar](64) NULL,
	[Issue_Code] [int] NOT NULL,
	[Enabled] [int] NOT NULL,
	[Last_Changed] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Badge_Number] ASC,
	[Issue_Code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


