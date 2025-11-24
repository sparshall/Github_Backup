USE [BadgeMasterDB]
GO

/*	Script to create BadgeMaster_Contractor insert trigger

	*** Validate data types against ida registry

	History
	2024-01-11	svf	Created
*/

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER TRIGGER [dbo].[tr_bm_contractor_insert] ON [dbo].[BadgeMaster_Contractor]
INSTEAD OF INSERT
AS
BEGIN
  DECLARE @RIGHTNOW datetime
  SET @RIGHTNOW = GETDATE()

-- insert the new card into Badgemaster_Contractor
  INSERT Badgemaster_Contractor
  (      CardIdAuto,
         CardId, 
         BadgemasterID,
         LastName, 
		 FirstName, 
		 CardType,
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
		 BMSyncDate,
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 UNCPictureFileName
  )
  SELECT CardIdAuto,
         cast(CardIdAuto as char(9)) as CardId, 
         cast(CardIdAuto as char(9)) as CardId, 
         LastName, 
		 FirstName, 
		 CardType,
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
		 @RIGHTNOW AS BMSyncDate,
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 UNCPictureFileName
  FROM inserted
   
-- insert the card into Badgemaster
-- use a session_context variable b_x_bc_trigger to determine if the insert to the table is local (value NULL) or from the Badgemaster update trigger (value 'tr_bm_contractor_update') when a row is un-obsoleted
-- if it is local, sync the update to Badgemaster.  If it is from tr_bm_contractor_update, the row already exists in Badgemaster and cannot be inserted again
  if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
  begin

  INSERT BadgeMaster
  (      CardId, 
         LastName, 
		 FirstName, 
		 CardType, 
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
		 PictureFileName, 
		 BadgemasterID, 
		 UsingBMID, 
		 BMSyncDate, 
         BMSyncStatus, 
		 BMObsolete, 
		 BMCardSource, 
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 FirstNamePrefSub, 
		 FullNameofRecord, 
		 UNCPictureFileName
  )
  SELECT cast(CardIdAuto as char(9)) as CardId, 
         LastName, 
		 FirstName, 
		 CardType, 
		 CardStatus, 
		 LostCardCode,
		 CardCreateDate,	-- < CardCreateDate added
		 ExpirationDate, 
		 Affiliation,
--		 REPLACE(UNCPictureFileName, '\\sisdb.wustl.edu\Pictures\', 'G:\') as PictureFileName, 
		 REPLACE(UNCPictureFileName, case when @@SERVERNAME = 'WUIT-S-14310' then '\\files.wustl.edu\Shares\CARD\BadgeMaster\Test\' else '\\files.wustl.edu\Shares\CARD\BadgeMaster\Prod\' end, 'G:\') as PictureFileName, 
		 CardID as BadgemasterID, 
		 'Y' as UsingBMID, 
		 @RIGHTNOW as BMSyncDate, 
         'Y' as BMSyncStatus, 
		 'N' as BMObsolete, 
		 'D' as BMCardSource, 
		 Organization, 
		 Telephone, 
		 RequestorLastName, 
		 RequestorFirstName, 
		 RequestorOrganization, 
		 RequestorTelephone, 
		 AccessRequested, 
		 FirstName as FirstNamePrefSub, 
		 FirstName + ' ' + LastName as FullNameofRecord, 
		 UNCPictureFileName
  FROM inserted
  end
  else
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', null
  end
END
GO

ALTER TABLE [dbo].[BadgeMaster_Contractor] ENABLE TRIGGER [tr_bm_contractor_insert]
GO

