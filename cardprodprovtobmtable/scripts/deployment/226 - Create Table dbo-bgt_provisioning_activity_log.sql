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

CREATE TABLE dbo.bgt_provisioning_activity_log (
    al_id_no        int Identity(1,1) NOT NULL,
	batchId			int NULL,
	logType			varchar(15) NULL,
	logAction		varchar(15) NULL,
	logSubtype		varchar(15) NULL,
	activityCnt		int NULL,
	exceptionCount	int NULL,
	userId			INT NULL,
	sorId			int NULL
	)
GO


--  EXEC idap_dl_activitylog_insert @batchid, @Logtype, @LogAction, @LogSubtype, @activitycnt, @ExceptionCnt, NULL, @userid, @sorid  
