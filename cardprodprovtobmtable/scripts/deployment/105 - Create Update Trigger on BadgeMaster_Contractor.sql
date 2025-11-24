USE [BadgeMasterDB]
GO

/*	Script to create BadgeMaster_Contractor update trigger

	*** Validate data types against ida registry

	History
	2024-01-11	svf	Created
*/

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- sync updates to Badgemaster_Contractor to Badgemaster
-- use a session_context variable b_x_bc_trigger to determine if the update to the table is local (value NULL) or from the Badgemaster update trigger (value 'tr_badgemaster_update')
-- if it is local, sync the update to Badgemaster.  If it is from tr_badgemaster_update, do not sync it back or an infinite loop will be created

CREATE TRIGGER [dbo].[tr_bm_contractor_update] ON [dbo].[BadgeMaster_Contractor]
--alter TRIGGER [dbo].[tr_bm_contractor_update] ON [dbo].[BadgeMaster_Contractor]
after update
AS
BEGIN
  DECLARE @RIGHTNOW datetime
  SET @RIGHTNOW = GETDATE()

-- update the existing card in Badgemaster_Contractor
  update   BadgeMaster_Contractor
  set      BMSyncDate = @RIGHTNOW
  where    CardId in( select CardId from inserted )

--print 'tr_bm_contractor_update'
--print '-b_x_bc_trigger:  ' + cast(isnull(SESSION_CONTEXT(N'b_x_bc_trigger'), 'NULL') as varchar(32))
  if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_bm_contractor_update'

    update b
    set      LastName = i.LastName, 
		     FirstName = i.FirstName, 
			 CardType = i.CardType,
		     CardStatus = i.CardStatus, 
		     LostCardCode = i.LostCardCode,
			 CardCreateDate = i.CardCreateDate,	-- < CardCreateDate added
		     ExpirationDate = i.ExpirationDate, 
			 Affiliation = i.Affiliation,
		     BMSyncDate = @RIGHTNOW, 
		     Organization = i.Organization, 
		     Telephone = i.Telephone, 
		     RequestorLastName = i.RequestorLastName, 
		     RequestorFirstName = i.RequestorFirstName, 
		     RequestorOrganization = i.RequestorOrganization, 
		     RequestorTelephone = i.RequestorTelephone, 
		     AccessRequested = i.AccessRequested, 
		     FirstNamePrefSub = i.FirstName, 
		     FullNameofRecord = i.FirstName + ' ' + i.LastName, 
		     UNCPictureFileName = i.UNCPictureFileName
    FROM BadgeMaster b
    INNER JOIN Badgemaster_BC_CardNumber bc
    on b.IdentNo = bc.IdentNo
    INNER JOIN INSERTED i
    on  bc.CardId = i.CardId

  end
  else
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', null
  end
end
GO

ALTER TABLE [dbo].[BadgeMaster_Contractor] ENABLE TRIGGER [tr_bm_contractor_update]
GO

