/*
 * Created On: 2024/03/19
 * Created By: stephen foster
 */
USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE dbo.bgt_replication_log (
    rl_id_no        int Identity(1,1) NOT NULL,
	rl_card_id		varchar(9) NOT NULL,
	rl_timestamp	datetime NOT NULL 
	)
GO
