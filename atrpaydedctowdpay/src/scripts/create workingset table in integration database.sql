USE [atrpaydedctowdpayIntegration_Dev]
GO

/****** Object:  Table [dbo].[WorkingSet]    Script Date: 5/10/2023 12:20:39 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[WorkingSet](
	[WuPeopleId] [int] NOT NULL,
	[Source] [varchar](10) NULL,
	[Pay_Group] [varchar](10) NULL,
	[Deduction_Code] [varchar](10) NULL,
	[Ongoing] [varchar](10) NULL,
	[Start_Date] [varchar](10) NULL,
	[End_Date] [varchar](10) NULL,
	[Frequency] [varchar](10) NULL,
	[Total] [varchar](10) NULL,
	[EmployeeId] [varchar](10) NULL,
	[ValidationMessage] [varchar](255) NULL,
	[ValidationStatus] [varchar](12) NULL,
 CONSTRAINT [PK_WorkingSet] PRIMARY KEY CLUSTERED 
(
	[WuPeopleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


