USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[bgp_LinkMedicalBadges] (@UserId INT)
AS
BEGIN

/*
	Linking medical badges to BadgeMaster records
	2018-06-19 Rob Buecker Initial create
    2024-03-19 Christopher Ternovan - updated for Badgemaster database

*/
	IF (@UserId IS NULL)
	BEGIN
		RAISERROR('User ID not supplied', 16, 1)
	END
	
	-- internal variable declaration
	DECLARE	@ProcessName varchar(15) = 'MedBadgeLink'
		,	@batchId int
		,	@insertRowCount int = 0
		,	@workingCount int = 0
		,	@startUnmatchedCount int = 0
		,	@linkedRowCount int = 0
		,	@endUnmatchedCount int = 0
	;

	-- drop & create temp staging table
	IF OBJECT_ID('tempdb..#lenel_med_badges') IS NOT NULL
		DROP TABLE #lenel_med_badges
	;

	CREATE TABLE #lenel_med_badges (
			BadgeNumber varchar(50)
		,	LastName varchar(30)
		,	FirstName varchar(30)
		,	EmployeeID varchar(50)		--- really should only need 10
		,	StudentID int
		,	IssueCode smallint
		,	BadgeEnabled bit
		,	LastChanged datetime
	);

	-- log batch start
	INSERT dbo.bgt_prod_batch (
			pb_batch_type
		,	pb_batch_status
		,	pb_transaction_cnt
		,	pb_transaction_error
		,	pb_process_start_dt
		,	pb_process_end_dt
		,	pb_log_sent
		,	pb_orig_dt
		,	pb_maint_dt
		,	pb_last_chg_id
	)
	VALUES (
			@ProcessName	-- pb_batch_type - varchar(15)
		,	'Start'	-- pb_batch_status - varchar(15)
		,	NULL	-- pb_transaction_cnt - int
		,	NULL	-- pb_transaction_error - int
		,	CURRENT_TIMESTAMP	-- pb_process_start_dt - datetime
		,	NULL	-- pb_process_end_dt - datetime
		,	CAST(0 AS bit)	-- pb_log_sent - bit
		,	NULL	-- pb_orig_dt - datetime
		,	NULL		-- pb_maint_dt - datetime
		,	@UserId	-- pb_last_chg_id - int
		)
	;

	-- grab the batch id for use later
	SELECT	@batchId = bpb.pb_id_no
	FROM	dbo.bgt_prod_batch AS bpb
	WHERE	bpb.pb_batch_type = @ProcessName
	AND		bpb.pb_batch_status = 'Start'
	;

	-- load the temp table from IDA_Registry
	INSERT	#lenel_med_badges (  BadgeNumber, LastName, FirstName, EmployeeID, StudentID, IssueCode, BadgeEnabled, LastChanged )
	SELECT	mbi.BadgeNumber, mbi.LastName, mbi.FirstName, mbi.EmployeeID, mbi.StudentID, mbi.IssueCode, mbi.BadgeEnabled, mbi.LastChanged
	FROM	dbo.bgt_MedicalBadgeImport AS mbi
	;

	-- grab the row count & check
	SELECT @insertRowCount = @@ROWCOUNT
	;
	SELECT	@workingCount = COUNT(*)
	FROM	#lenel_med_badges AS lmb
	;

	IF ( @insertRowCount = @workingCount )
	BEGIN
		INSERT dbo.bgt_prod_log (
			ppl_pb_id_no
		  , ppl_process_name
		  , ppl_process_step
		  , ppl_process_action
		  , ppl_process_status
		  , ppl_insert_cnt
		  , ppl_update_cnt
		  , ppl_delete_cnt
		  , ppl_activity_cnt
		  , ppl_orig_dt
		  , ppl_maint_dt
		  , ppl_last_chg_id
		)
		VALUES (
				@batchId		-- ppl_pb_id_no - int
			,	@ProcessName	-- ppl_process_name - varchar(50)
			,	'Load temp table'	-- ppl_process_step - varchar(50)
			,	'insert'	-- ppl_process_action - varchar(50)
			,	'success'	-- ppl_process_status - varchar(50)
			,	@workingCount	-- ppl_insert_cnt - int
			,	0	-- ppl_update_cnt - int
			,	0	-- ppl_delete_cnt - int
			,	0	-- ppl_activity_cnt - int
			,	CURRENT_TIMESTAMP	-- ppl_orig_dt - datetime
			,	NULL	-- ppl_maint_dt - datetime
			,	@UserId	-- ppl_last_chg_id - int
			)
	END
	ELSE
	BEGIN
		UPDATE bpb
		SET bpb.pb_batch_status = 'Error'
		FROM	dbo.bgt_prod_batch AS bpb
		WHERE	bpb.pb_id_no = @batchId
		;

		RAISERROR('RowCount and WorkingCount do not match.', 16, 1)
		;
	END

	-- get starting unmatched count
	SELECT	@startUnmatchedCount = COUNT(*)
	FROM	#lenel_med_badges AS lmb
	WHERE NOT EXISTS (
			SELECT	NULL
			FROM	dbo.BadgeMaster AS bm
			WHERE	bm.MedicalBadgeNumber = lmb.BadgeNumber
		)
	;

	-- link badges where:
	---- med employee/student ID matches bm employee/student ID
	---- med BadgeNumber equals bm CardId, BadgeMasterID, or bmm.BadgeNo
	---- med last name equals bm last name
	---- bm first name is like med first name
	---- bm MedicalBadgeNumber is not equal to med BadgeNumber
	---- existing bm MedicalBadgeNumber is not in med temp table
	UPDATE bm SET bm.MedicalBadgeNumber = lmb.BadgeNumber, bm.MedicalIssueCount = lmb.IssueCode, bm.MedicalBadgeEnabled = lmb.BadgeEnabled, bm.MedicalLastChangedDate = lmb.LastChanged
	FROM	dbo.BadgeMaster AS bm
	LEFT OUTER JOIN dbo.BadgeMaster_Med AS bmm
	ON		bm.MedRecordId = bmm.RecordId
	INNER JOIN #lenel_med_badges AS lmb
	ON		(	bm.EmpID = lmb.EmployeeID
			OR	bm.EmpID = lmb.StudentID
			OR	bm.StudentId = lmb.StudentID
			OR	bm.StudentId = lmb.EmployeeID
			)
	AND		(	bm.CardId = lmb.BadgeNumber
			OR	bm.BadgeMasterID = lmb.BadgeNumber
			OR	bmm.BadgeNo = lmb.BadgeNumber
			)
	WHERE	bm.LastName = lmb.LastName
	AND		bm.FirstName LIKE lmb.FirstName + '%'
	AND		ISNULL(bm.MedicalBadgeNumber, '') <> lmb.BadgeNumber
	AND NOT EXISTS (		---- make sure the current MedicalBadgeNumber does not exist in the medical feed (to prevent flipping back & forth)
			SELECT	1/0
			FROM	#lenel_med_badges AS lmb2
			WHERE	lmb2.BadgeNumber = bm.MedicalBadgeNumber
		)
	;

	-- grab the row count of updated/linked badges
	SELECT	@linkedRowCount = @@ROWCOUNT
	;

	-- get ending unmatched count
	SELECT	@endUnmatchedCount = COUNT(*)
	FROM	#lenel_med_badges AS lmb
	WHERE NOT EXISTS (
			SELECT	NULL
			FROM	dbo.BadgeMaster AS bm
			WHERE	bm.MedicalBadgeNumber = lmb.BadgeNumber
		)
	;

	INSERT dbo.bgt_prod_log (
		ppl_pb_id_no
		, ppl_process_name
		, ppl_process_step
		, ppl_process_action
		, ppl_process_status
		, ppl_insert_cnt
		, ppl_update_cnt
		, ppl_delete_cnt
		, ppl_activity_cnt
		, ppl_orig_dt
		, ppl_maint_dt
		, ppl_last_chg_id
	)
	VALUES (
			@batchId		-- ppl_pb_id_no - int
		,	@ProcessName	-- ppl_process_name - varchar(50)
		,	'Link Badges'	-- ppl_process_step - varchar(50)
		,	'update'	-- ppl_process_action - varchar(50)
		,	'success'	-- ppl_process_status - varchar(50)
		,	0	-- ppl_insert_cnt - int
		,	@linkedRowCount	-- ppl_update_cnt - int
		,	0	-- ppl_delete_cnt - int
		,	@endUnmatchedCount	-- ppl_activity_cnt - int
		,	CURRENT_TIMESTAMP	-- ppl_orig_dt - datetime
		,	NULL	-- ppl_maint_dt - datetime
		,	@UserId	-- ppl_last_chg_id - int
		)
	;

	-- update batch log
	UPDATE	bpb
	SET		bpb.pb_batch_status = 'Done'
		,	bpb.pb_transaction_cnt = @linkedRowCount
	FROM	dbo.bgt_prod_batch AS bpb
	WHERE	bpb.pb_id_no = @batchId
	;

	-- clean up
	IF OBJECT_ID('tempdb..#lenel_med_badges') IS NOT NULL
		DROP TABLE #lenel_med_badges
	;

END
GO


