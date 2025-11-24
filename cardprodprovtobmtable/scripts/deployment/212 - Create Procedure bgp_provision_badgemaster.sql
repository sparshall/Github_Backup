USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE Procedure [dbo].[bgp_provision_badgemaster] (
	@prov_batchid		int		= Null,
	@prov_status		varchar(20)	= Null,
	@prov_action		varchar(20)	= Null,
	@userid			int		= Null,
	@wAction		varchar(10)	= NULL  )
AS
	SET NOCOUNT ON

	/*	
	History:
	20070823  jdc  Created Procedure
	20100318  jwj  Added 'UPDATEFMTNAME' action handling
	20120911  jwj  Added 'RETIREE' action handling
	20150602  slj  added FirstNamePrefSub , FullNameofRecord support for 'U' and 'UPDATENAME'
	20160912  slj updated linked server to use native sql to solve collation issues
	20240112	svf	migrated to physops data hub

	Purpose:
	This is the local provisioning update procedure that
	works in concert witht he IDARegistry BM provisionin process.

	This is normally called by IDAServer.Ida_Registry.dbo.idap_prov_trans_bm_apply

	Returns number of rows affected
	
	Testing:
	exec bgp_provision_badgemaster 521, 'NEW', 'U'
		
	Select *
	From badgemaster where StudentId = 118720
	
	*/
	/**********************************************************************	*/
	/* In this section declare and initialize local variables.		*/
	/**********************************************************************	*/
DECL_VARIABLES:
	declare @ret_val	int,
		@err_cd		int,
		@act_cnt	int
	Set @ret_val  = 0


CHECK_PARMS:
	

BEGIN_DB_WORK:

	IF @prov_action = 'U'
	Begin
		Update bm
		SET StudentId = ptbm_sis_id_no,
			EmpID = ptbm_empl_id_no,
			NationalID = ptbm_national_id,
			StudentStatus = ptbm_student_status,
			StudentPrimeDiv = ptbm_student_primediv,
			TypeStudent = ptbm_student_type,
			TypeEmployee = ptbm_empl_type,
			FacultyStaffDept = Right(ptbm_empl_facstaffdept, 4),
			-- EmployeeStatus = ptbm_empl_status,
			-- BMCardSource = ptbm_campus,
			LastName = Right(ISNULL(ptbm_lastname,'<missing>'), 25),
			FirstName = Right(ptbm_firstname, 25),
			FirstNamePrefSub = Right(ptbm_firstnameprefsub, 25),
			FullNameofRecord = Right(ISNULL(ptbm_fullnameofrecord, '<missing>'), 65), 

			IDAChangeDT = getdate(),
			IDAChangeUID = 1294708804
		FROM dbo.badgemaster bm
		JOIN dbo.bgt_ida_prov_trans_badgemaster on
			ptbm_bm_id_no = Identno
			AND ptbm_last_chg_batch_id = @prov_batchid
			AND ptbm_status = @prov_status
			AND ptbm_action = @prov_action

		SET @act_cnt = @@Rowcount
	END 

	IF @prov_action = 'DELEMPL'
	BEGIN
		UPDATE dbo.badgemaster		-- Prod DB
		SET TypeEmployee = Null,
			EmployeeStatus = Null,
			IDAChangeDT = getdate(),
			IDAChangeUID = @userid
	FROM dbo.badgemaster		-- Prod DB
	--JOIN idaserver.ida_registry.dbo.ida_prov_trans_badgemaster   on
	JOIN dbo.bgt_ida_prov_trans_badgemaster on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid 

		SET @act_cnt = @@Rowcount
	End

	IF @prov_action = 'DELSTDT'
	BEGIN
		UPDATE dbo.badgemaster		-- Prod DB
		SET TypeStudent = Null,
			StudentStatus = Null,
			IDAChangeDT = getdate(),
			IDAChangeUID = @userid
	FROM dbo.badgemaster		-- Prod DB
	--JOIN idaserver.ida_registry.dbo.ida_prov_trans_badgemaster   on
	JOIN dbo.bgt_ida_prov_trans_badgemaster on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid 

		SET @act_cnt = @@Rowcount

	END 

	IF @prov_action = 'ACTEMPL'
	BEGIN
		UPDATE dbo.badgemaster		-- Prod DB
		SET TypeEmployee = ptbm_empl_type,
			--EmployeeStatus = ptbm_empl_status,
			FacultySTaffDept = Right(ptbm_empl_facstaffdept, 4), -- only 4 characters
			BMCardSource = ptbm_empl_campus,
			EmpID = ptbm_empl_id_no,
			IDAChangeDT = getdate(),
			IDAChangeUID = @userid
	FROM dbo.badgemaster		-- Prod DB
	JOIN dbo.bgt_ida_prov_trans_badgemaster on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid 
	
		SET @act_cnt = @@Rowcount
	End


	IF @prov_action = 'ACTSTDT'
	BEGIN
		UPDATE dbo.badgemaster		-- Prod DB
		SET TypeStudent = ptbm_student_type,
			StudentStatus = ptbm_student_status,
			StudentPrimeDiv = ptbm_student_primediv,
			IDAChangeDT = getdate(),
			IDAChangeUID = @userid
	FROM dbo.badgemaster		-- Prod DB
	JOIN dbo.bgt_ida_prov_trans_badgemaster on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid
 
		SET @act_cnt = @@Rowcount
	ENd

	IF @prov_action = 'UPDATENAME'
	BEGIN
		Update dbo.badgemaster
	SET firstname = Right(ptbm_firstname, 25),
		lastname = Right(ISNULL(ptbm_lastname, '<missing>'), 25), 
		FirstNamePrefSub = Right(ptbm_firstnameprefsub, 25),
		FullNameofRecord = Right(ISNULL(ptbm_fullnameofrecord, '<missing>'), 65), 
		IDAChangeDT = getdate(),
		IDAChangeUID = @userid
	FROM dbo.badgemaster
	JOIN dbo.bgt_ida_prov_trans_badgemaster  on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid 

		SET @act_cnt = @@Rowcount
	ENd

	IF @prov_action = 'UPDATEFMTNAME'
	BEGIN
		Update dbo.badgemaster
	SET EliotFormattedName = ptbm_formatted_name, 
		IDAChangeDT = getdate(),
		IDAChangeUID = @userid
	FROM dbo.badgemaster
	JOIN dbo.bgt_ida_prov_trans_badgemaster on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid 

		SET @act_cnt = @@Rowcount
	ENd

	IF @prov_action = 'RETIREE'
	BEGIN
		Update dbo.badgemaster
	SET
		CardType = 'FN',
		CardStatus = 'A',
		TypeEmployee = '1',
		EmployeeStatus = 'R',
		Affiliation = 'Retiree',
		ExpirationDate = DATEADD(dd, 0, DATEDIFF(dd, 0, DATEADD(yy, 5, GETDATE()))), --five years from now; date only
		IDAChangeDT = getdate(),
		IDAChangeUID = @userid
	FROM dbo.badgemaster
	JOIN dbo.bgt_ida_prov_trans_badgemaster on
		ptbm_bm_id_no = Identno
		AND ptbm_status = @prov_status
		AND ptbm_action = @prov_action
		AND ptbm_last_chg_batch_id = @prov_batchid 

		SET @act_cnt = @@Rowcount
	END


  /***********************************************************************/
  /* In this section evaluate results of SQL actions.			 */
  /***********************************************************************/
  EVAL_RESULTS:
	IF @err_cd <> 0
		BEGIN
		RAISERROR('Procedure generated SQL Server error: %d.',2,-1,@err_cd)
		select @ret_val = @err_cd
		GOTO RET_TO_CALLER
	END
  RET_TO_CALLER:
	
	SET @ret_val = @act_cnt

	RETURN @ret_val




GO


