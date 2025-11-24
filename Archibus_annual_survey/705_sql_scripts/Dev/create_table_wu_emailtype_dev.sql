USE [WusmArchibus_dev]
GO

/****** Object:  Table [afm].[wu_usage]    Script Date: 9/16/2024 1:57:11 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[[wu_emailtype]') AND type in (N'U'))
DROP TABLE [afm].[wu_emailtype]
GO

/****** Object:  Table [afm].[wu_usage]    Script Date: 9/16/2024 1:57:11 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [afm].[wu_emailtype](
	[email_type] [varchar](20) NOT NULL,
	[sort_order] [int] not NULL,
 CONSTRAINT [PK_wu_email_type_1] PRIMARY KEY CLUSTERED 
(
	[email_type] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


