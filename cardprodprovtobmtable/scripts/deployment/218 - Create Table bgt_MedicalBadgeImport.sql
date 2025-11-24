USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].[[bgt_medicalbadgeimport]]    Script Date: 2/28/2024 10:34:30 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_medicalbadgeimport](
	[BadgeNumber] [varchar](50) NOT NULL,
	[LastName] [varchar](30) NOT NULL,
	[FirstName] [varchar](30) NOT NULL,
	[EmployeeID] [varchar](50) NULL,
	[StudentID] [int] NULL,
	[IssueCode] [smallint] NOT NULL,
	[BadgeEnabled] [bit] NOT NULL,
	[LastChanged] [datetime] NOT NULL,
 CONSTRAINT [PK_MedicalBadgeImport_BadgeNumber_IssueCode] PRIMARY KEY CLUSTERED 
(
	[BadgeNumber] ASC,
	[IssueCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
