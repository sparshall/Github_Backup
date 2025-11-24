USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



Create   Procedure [dbo].[bgp_generate_badgemasterId] (@rBMID varchar(9) OUTPUT  )
AS

SET NOCOUNT ON

	/*	
	History:
	20061030  jdc  Created Procedure
	20240118  svf  Migrated to physops hub

	Purpose:
		Create a Unique BadgemasterId -- a nine digit pesudo SSN that
		begins with 92. Verify that it does not already exist in BadgeMaster.


	Testing:
		Declare @BMID varchar(9)
		exec bgp_generate_badgemasterId  @rBMID = @BMID Output
		Select @BMID
	
	*/

	/**********************************************************************	*/
	/* In this section declare and initialize local variables.		*/
	/**********************************************************************	*/
DECL_VARIABLES:
	declare @ret_val	int,
		@err_cd		int
	Set @ret_val  = 0

	-- Data Variables
	Declare	@BadgemasterID		varchar(9),
		@aliasprefix		char(2),
		@aliasstem		varchar(7),
		@cnt			int

	Set @aliasprefix = '92'		-- all aliases start with 92 prefix

	
Create_Alias:
	/* in theory this could infinte loop if we run out of id space.
	We should be creating @91,000 ids.  in range from
	920,000,000 to 929,999,999  - 1% of available spaces - No Problem
	*/

	-- Build a random Badgemaster Id that is not already created
	Set @aliasstem = Cast(Cast ((RAND() * 9999999.0) as INT) as varchar(7))
	SEt @aliasstem = Replicate ('0', 7 - Len(@aliasstem)) + @aliasstem
	Set @badgemasterid = @aliasprefix + @aliasstem

	-- See if alias already exists
	Set @cnt = 0
	Select @cnt = Count(*)
	From badgemaster with(nolock)
	Where badgemasterid = @badgemasterid

	If @cnt > 0 Goto Create_Alias	-- Alrady created, loop and try again.

	-- Have a unique ID, Done
	Set @rBMID = @badgemasterid

  RET_TO_CALLER:
		

	RETURN @ret_val
	

	



GO


