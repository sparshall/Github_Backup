USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE Procedure [dbo].[bgp_badgemaster_cloudcard_update]  (
	@WuPeopleId varchar(12),
	@UNCPictureFilename varchar(255)
) AS

/*
	History
	07/10/2023	ajk created CHG0046778
	02/14/2024	svf	refactored for badgemasterdb

	Testing
	EXEC	@return_value = [dbo].[bgp_badgemaster_cloudcard_update]
			@WuPeopleId = N'1353693432',
			@UNCPictureFilename = N'\\sisdb.wustl.edu\Pictures\QW\WUBADGE\CloudCard\Test\2023\MPZCZPSR.jpg'

*/


DECL_VARIABLES:
/********************************************************************** */
-- In this section declare and initialize local variables
/********************************************************************** */

-- Return Variables
DECLARE @Error VarChar(255)
DECLARE @ReturnValue Integer
DECLARE @ErrorCode Integer
SET @ReturnValue = 0

-- Update badgemaster with UNCPicture file name
update	dbo.BadgeMaster 
   set	BadgeMaster.UNCPictureFileName = @UNCPictureFilename,
		BadgeMaster.CloudCardDownloadDt = FORMAT (getdate(), 'yyyyMMddhhmmss')
   from dbo.bgt_wupeopleid_xref xref
   where (	   ( xref.PrimaryRole in ( 'STAFF', 'FACULTY') and BadgeMaster.EmpId IS NOT NULL AND BadgeMaster.EmpID = xref.hrid )
			or ( xref.PrimaryRole = 'STUDENT' and BadgeMaster.StudentId IS NOT NULL AND BadgeMaster.StudentId = xref.sisId ) 
		 )
	  AND BadgeMaster.BMObsolete = 'N'
	  AND xref.wupeopleid = @WuPeopleId

EVAL_RESULTS:
/***********************************************************************/
-- Evaluate results, commit/rollback, and raise errors as needed
--The Print statements allow autosys to capture failed conditions
/***********************************************************************/

IF @ErrorCode <> 0
BEGIN
       
       If @Error is Null 
        Begin
        SET @Error = 'Procedure generated SQL Server error: ' + Cast(@ErrorCode AS VarChar(255))
        End

		SET @ReturnValue = @ErrorCode
        
		-- Print statements used to convey status to Autosys job
        Print 'FAIL'
        Print @Error
        GOTO RET_TO_CALLER
END
ELSE
        PRINT 'SUCCESS'
        GOTO RET_TO_CALLER

RET_TO_CALLER:
SELECT @ReturnValue AS 'ReturnValue', @Error AS 'Error'


return 0
	
GO


