
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- DROP TABLE [BadgeMasterSource].[dbo].[BadgeMaster]
CREATE TABLE [BadgeMasterSource].[dbo].[BadgeMaster](
	[IdentNo] [int] IDENTITY(1,1) NOT NULL,
	[WuPeopleId] [int] NULL,
	[CardId] [char](9) NOT NULL,
	[LastName] [varchar](25) NOT NULL,
	[FirstName] [varchar](25) NULL,
	[LostCardCode] [int] NULL,
	[CardCreateDate] [datetime] NULL,
 CONSTRAINT [PK_BadgeMaster] PRIMARY KEY NONCLUSTERED 
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-- DROP TABLE [BadgeMasterReplica].[dbo].[BadgeMaster]
CREATE TABLE [BadgeMasterReplica].[dbo].[BadgeMaster](
	[IdentNo] [int] NOT NULL,
	[WuPeopleId] [int] NULL,
	[CardId] [char](9) NOT NULL,
	[LastName] [varchar](25) NOT NULL,
	[FirstName] [varchar](25) NULL,
	[LostCardCode] [int] NULL,
	[CardCreateDate] [datetime] NULL,
 CONSTRAINT [PK_BadgeMaster] PRIMARY KEY NONCLUSTERED 
(
	[CardId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

