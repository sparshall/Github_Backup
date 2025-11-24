USE [BadgeMasterDB]
GO

/*	Script to create [BadgeMaster_Contractor]

	*** Validate data types against ida registry

	History
	2024-01-11	svf	Created
*/

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BadgeMaster_Contractor](
	[CardIdAuto] [int] NOT NULL,
	[CardId] [char](9) NULL,
	[BadgemasterID] [char](9) NULL,
	[LastName] [varchar](25) NULL,
	[FirstName] [varchar](25) NULL,
	[CardType] [char](3) NULL,
	[CardStatus] [char](1) NULL,
	[LostCardCode] [int] NULL,
	[CardCreateDate] [datetime] NULL,
	[ExpirationDate] [datetime] NULL,
	[Affiliation] [varchar](20) NULL,
	[BMSyncDate] [datetime] NULL,
	[Organization] [varchar](150) NULL,
	[Telephone] [varchar](25) NULL,
	[RequestorLastName] [varchar](25) NULL,
	[RequestorFirstName] [varchar](25) NULL,
	[RequestorOrganization] [varchar](150) NULL,
	[RequestorTelephone] [varchar](25) NULL,
	[AccessRequested] [varchar](150) NULL,
	[UNCPictureFileName] [varchar](127) NULL,
PRIMARY KEY CLUSTERED 
(
	[CardIdAuto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[BadgeMaster_Contractor]  WITH CHECK ADD  CONSTRAINT [BC_RANGE_CHECK] CHECK  ((isnumeric([CardId])=(1) AND len([CardId])=(9)))
GO

ALTER TABLE [dbo].[BadgeMaster_Contractor] CHECK CONSTRAINT [BC_RANGE_CHECK]
GO

