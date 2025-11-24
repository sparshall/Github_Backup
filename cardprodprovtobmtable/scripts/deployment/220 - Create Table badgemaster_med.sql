USE [BadgeMasterDb]
GO

/****** Object:  Table [dbo].[BadgeMaster_Med]    Script Date: 3/6/2024 11:19:29 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BadgeMaster_Med](
	[bmm_id_no] [int] IDENTITY(1,1) NOT NULL,
	[RecordId] [varchar](255) NULL,
	[BadgeNo] [varchar](255) NULL,
	[LostCardCode] [int] NULL,
	[Enabled] [varchar](255) NULL,
	[LastName] [varchar](255) NULL,
	[FirstName] [varchar](255) NULL,
	[SSN] [varchar](255) NULL,
	[DtChanged] [datetime] NULL,
	[BadgeIssued] [char](1) NULL,
	[OrigDt] [datetime] NULL,
	[MaintDt] [datetime] NULL,
	[Obsolete] [char](1) NULL,
	[UsingBMID] [char](1) NULL,
	[BMIDChangeDt] [datetime] NULL,
	[BMIDNotification] [char](1) NULL,
	[MedBMIDinSync] [char](1) NULL,
	[ChangedBy] [varchar](10) NULL,
 CONSTRAINT [PK_BadgeMaster_Med] PRIMARY KEY CLUSTERED 
(
	[bmm_id_no] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_OrigDt]  DEFAULT (getdate()) FOR [OrigDt]
GO

ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_MaintDt]  DEFAULT (getdate()) FOR [MaintDt]
GO

ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_Obsolete]  DEFAULT ('N') FOR [Obsolete]
GO

ALTER TABLE [dbo].[BadgeMaster_Med] ADD  CONSTRAINT [DF_BadgeMaster_Med_UsingBMID]  DEFAULT ('N') FOR [UsingBMID]
GO


