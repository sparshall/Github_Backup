USE [BadgeMasterDB]
GO

/****** Object:  Table [dbo].[bgt_wupeopleid_xref]    Script Date: 2/29/2024 10:26:58 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_wupeopleid_xref](
	[xrefId] [int] IDENTITY(1,1) NOT NULL,
	[wuPeopleId] [int] NOT NULL,
	[primaryRole] [varchar](255) NULL,
	[hrId] [varchar](256) NULL,
	[sisId] [varchar](256) NULL,
	[adisId] [varchar](256) NULL
) ON [PRIMARY]
GO


