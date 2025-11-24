USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER TRIGGER [dbo].[tr_badgemaster_update] ON [dbo].[BadgeMaster]
AFTER UPDATE
AS
/************************************************************************/
/*									                                    */
/* This is the update trigger for BadgeMaster.  It updated the 		    */
/* LCCChangeDate whenever the LostCardCode prior to update is greater 	*/
/* than zero.								                            */
/*									                                    */
/* 2007-01-09 jwj Now also sets BMSyncDate on changes to the LCC,   	*/
/*                CardID, StudentID, or EmpID				            */
/* 2007-08-13 jwj Removed updates for StudentID and EmpID, since        */
/*                those are now handled by another process              */
/* 2008-01-02 jwj Added setting NameChangeDt, ADISIDChangeDt, EmpIDChangeDt, */
/*                StudentIdChangeDt columns                             */
/* 2009-08-19 jwj Added setting BMCardSource column                     */
/* 2010-03-17 jwj Added setting EliotFormattedName column               */
/* 2012-11-27 jwj Added setting Expiration and Organization columns     */
/* 2022-06-29 tpt Added support for the UNCPictureFileName > PictureFileName automation */
/* 2022-10-31 tpt Added support for syncing the data between Badgemaster and Badgemaster_Contractor */
/* 2024-01-18 svf Migrated to phys ops hub								*/
/*                                                                      */
/************************************************************************/

IF UPDATE   ( LostCardCode )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.LCCChangeDate  =  getdate()
			,dbo.Badgemaster.BMSyncDate  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.LostCardCode <> Deleted.LostCardCode )  OR 
		  ( Deleted.LostCardCode is Null )   )    
    END
IF UPDATE   ( CardId )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.BMSyncDate  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.CardId <> Deleted.CardId )  OR 
		  ( Deleted.CardId is Null )   )    
    END
IF UPDATE   ( BMCardSource )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.BMSyncDate  =  getdate()
         			,dbo.BadgeMaster.BMCardSourceChangeDt = GETDATE()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )
    END
IF UPDATE   ( LastName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.LastName <> Deleted.LastName )  OR 
		  ( Deleted.LastName is Null )   )    
    END
IF UPDATE   ( FirstName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.FirstName <> Deleted.FirstName )  OR 
		  ( Deleted.FirstName is Null )   )    
    END
IF UPDATE   ( altFirstName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.altFirstName <> Deleted.altFirstName )  OR 
		  ( Deleted.altFirstName is Null )   )    
    END
IF UPDATE   ( altMiddleName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.altMiddleName <> Deleted.altMiddleName )  OR 
		  ( Deleted.altMiddleName is Null )   )    
    END
IF UPDATE   ( Title )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.NameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.Title <> Deleted.Title )  OR 
		  ( Deleted.Title is Null )   )    
    END
IF UPDATE   ( ADISID )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.ADISIDChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.ADISID <> Deleted.ADISID )  OR 
		  ( Deleted.ADISID is Null )   )    
    END
IF UPDATE   ( EmpID )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.EmpIDChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.EmpID <> Deleted.EmpID )  OR 
		  ( Deleted.EmpID is Null )   )    
    END
IF UPDATE   ( StudentId )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.StudentIdChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.StudentId <> Deleted.StudentId )  OR 
		  ( Deleted.StudentId is Null )   )    
    END

IF UPDATE   ( EliotFormattedName )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.EliotFormattedNameChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.EliotFormattedName <> Deleted.EliotFormattedName )  OR 
		  ( Deleted.EliotFormattedName is Null )   )    
    END

IF UPDATE   ( ExpirationDate )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.ExpirationChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.ExpirationDate <> Deleted.ExpirationDate )  OR 
		  ( Deleted.ExpirationDate is Null )   )    
    END

IF UPDATE   ( Organization )
     BEGIN
         UPDATE dbo.BadgeMaster
         	SET      dbo.Badgemaster.OrganizationChangeDt  =  getdate()
	 FROM  dbo.Badgemaster,  Deleted
	 WHERE  ( BadgeMaster.IdentNo = Deleted.IdentNo )  	      AND
		( ( BadgeMaster.Organization <> Deleted.Organization )  OR 
		  ( Deleted.Organization is Null )   )    
    END

-- If UNCPictureFileName and/or PictureFileName are updated - Begin
    DECLARE @SharePath varchar(MAX)
    DECLARE @MappedPath varchar(MAX)
    set @MappedPath = 'G:\'
if @@SERVERNAME = 'WUIT-S-14310'  --Use the test file path if on the test database server
    set @SharePath = '\\files.wustl.edu\Shares\CARD\BadgeMaster\Test\'
ELSE
    set @SharePath = '\\files.wustl.edu\Shares\CARD\BadgeMaster\Prod\';

--CASE 1
--UNCPictureFileName has been changed
--This occurs even when PictureFileName has been changed as well.  UNCPictureFileName gets precedence to PictureFileName
    IF isnull((SELECT 1 
               FROM Badgemaster,          
                    inserted i, 
                    deleted d 
               WHERE Badgemaster.Identno = i.IdentNo 
	           AND i.IdentNo = d.Identno 
                   AND isnull(i.UNCPictureFileName, 'X') <> isnull(d.UNCPictureFileName, 'X') 
              ), 0
             ) = 1
    BEGIN
--Push UNCPictureFileName to PictureFileName
    UPDATE    BadgeMaster
        SET Badgemaster.PictureFileName = REPLACE(i.UNCPictureFileName, @SharePath, @MappedPath)
        FROM BadgeMaster,
             inserted i,
             deleted d
        WHERE    BadgeMaster.IdentNo = i.IdentNo
            AND    i.IdentNo = d.IdentNo
            AND    isnull(i.UNCPictureFileName, 'X') <> isnull(d.UNCPictureFileName, 'X')
    END

--CASE 2
--PictureFileName has been changed but UNCPictureFileName has not
    ELSE IF  isnull((SELECT 1 
                     FROM Badgemaster, 
                         inserted i, 
                         deleted d 
                     WHERE Badgemaster.Identno = i.IdentNo 
	                 AND i.IdentNo = d.Identno 
	                 AND isnull(i.PictureFileName, 'X') <> isnull(d.PictureFileName, 'X') 
	                 AND (isnull(i.PictureFileName, 'X') <> REPLACE(isnull(i.PictureFileName, 'X'), @MappedPath, @SharePath)
					      OR
						  isnull(i.PictureFileName, 'X') = 'X'
						  )
	                 AND isnull(i.UNCPictureFileName, 'X') = isnull(d.UNCPictureFileName, 'X') 
                    ), 0
                   ) = 1
    BEGIN
--Push PictureFileName to UNCPictureFileName
    UPDATE    BadgeMaster
        SET Badgemaster.UNCPictureFileName = REPLACE(i.PictureFileName, @MappedPath, @SharePath)
        FROM BadgeMaster,
             inserted i,
             deleted d
        WHERE    BadgeMaster.IdentNo = i.IdentNo
            AND    i.IdentNo = d.IdentNo
            AND    isnull(i.PictureFileName, 'X') <> isnull(d.PictureFileName, 'X')
            AND    isnull(i.UNCPictureFileName, 'X') = isnull(d.UNCPictureFileName, 'X')
    END
-- If UNCPictureFileName and/or PictureFileName are updated - End

-- sync updates to Contractor cards to Badgemaster_Contractor - Begin
-- use a session_context variable b_x_bc_trigger to determine if the update to the table is local (value NULL) or from the Badgemaster_Contractor update trigger (value 'tr_bm_contractor_update')
-- if it is local, sync the update to Badgemaster_Contractor.  If it is from tr_bm_contractor_update, do not sync it back or an infinite loop will be created
begin
--print 'tr_badgemaster_update'
--print '-b_x_bc_trigger:  ' + cast(isnull(SESSION_CONTEXT(N'b_x_bc_trigger'), 'NULL') as varchar(32))
  if (SESSION_CONTEXT(N'b_x_bc_trigger') is null)
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_badgemaster_update'

    update b
    set      LastName = i.LastName, 
	    	 FirstName = i.FirstName, 
		     CardType = i.CardType, 
		     CardStatus = i.CardStatus, 
		     LostCardCode = i.LostCardCode,
	         CardCreateDate = i.CardCreateDate,	-- < CardCreateDate added
		     ExpirationDate = i.ExpirationDate, 
             Affiliation = i.Affiliation,
		     BMSyncDate = i.BMSyncDate, 
		     Organization = i.Organization, 
		     Telephone = i.Telephone, 
		     RequestorLastName = i.RequestorLastName, 
		     RequestorFirstName = i.RequestorFirstName, 
		     RequestorOrganization = i.RequestorOrganization, 
		     RequestorTelephone = i.RequestorTelephone, 
		     AccessRequested = i.AccessRequested, 
		     UNCPictureFileName = i.UNCPictureFileName
    FROM BadgeMaster_Contractor b
    INNER JOIN Badgemaster_BC_CardNumber bc
    on b.CardId = bc.CardId
    INNER JOIN INSERTED i
    on bc.IdentNo = i.IdentNo

  end
  else
  begin
    EXEC sp_set_session_context 'b_x_bc_trigger', null
  end
end

--if a contractor card is obsoleted in Badgemaster, delete it from Badgemaster_Contractor
IF UPDATE  ( BMObsolete )
BEGIN
  if ((select count(i.IdentNo) 
      from inserted i
	  inner join deleted d
	  on i.IdentNo = d.IdentNo
	  and (i.CardType like 'C%' or i.CardType = 'G')
	  and i.BMObsolete <> d.BMObsolete
      and i.BMObsolete = 'Y'
	  inner join BadgeMaster_Contractor b
	  on (
	      (i.UsingBMID = 'N' and i.CardId = b.CardId)
		  or
	      (i.UsingBMID = 'Y' and i.BadgeMasterID = b.CardId)
         )
	 ) > 0)
  BEGIN
    delete from BadgeMaster_Contractor
	where CardId in(select b.CardId 
                    from inserted i
	                inner join deleted d
	                on i.IdentNo = d.IdentNo
          	        and (i.CardType like 'C%' or i.CardType = 'G')
	                and i.BMObsolete <> d.BMObsolete
                    and i.BMObsolete = 'Y'
	                inner join BadgeMaster_Contractor b
	                on ((i.UsingBMID = 'N' and i.CardId = b.CardId) or (i.UsingBMID = 'Y' and i.BadgeMasterID = b.CardId)))
  END

--if a contractor card is un-obsoleted in Badgemaster, insert it into Badgemaster_Contractor
-- set a session_context variable b_x_bc_trigger to value 'tr_bm_contractor_update' so that the Badgemaster_Contractor insert trigger doesn't fire and try to insert the changed Badgemaster row again
if ((select count(i.IdentNo) 
      from inserted i
	  inner join deleted d
	  on i.IdentNo = d.IdentNo
	  and (i.CardType like 'C%' or i.CardType = 'G')
	  and i.BMObsolete <> d.BMObsolete
      and i.BMObsolete = 'N'
	 ) > 0)
  BEGIN
EXEC sp_set_session_context 'b_x_bc_trigger', 'tr_badgemaster_update'

INSERT Badgemaster_Contractor
(        CardIdAuto,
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
select   cast((CASE
                    WHEN i.UsingBMID = 'N' THEN i.CardId
                    WHEN i.UsingBMID = 'Y' THEN i.BadgeMasterID
               END) as int) as CardIdAuto, 

         CASE
               WHEN i.UsingBMID = 'N' THEN i.CardId
               WHEN i.UsingBMID = 'Y' THEN i.BadgeMasterID
         END as CardId, 
         i.BadgeMasterID,
         i.LastName, 
		 i.FirstName, 
		 i.CardType,
		 i.CardStatus, 
		 i.LostCardCode,
		 i.CardCreateDate,	-- < CardCreateDate added
		 i.ExpirationDate, 
		 i.Affiliation,
		 i.BMSyncDate,
		 i.Organization, 
		 i.Telephone, 
		 i.RequestorLastName, 
		 i.RequestorFirstName, 
		 i.RequestorOrganization, 
		 i.RequestorTelephone, 
		 i.AccessRequested, 
		 i.UNCPictureFileName
      from inserted i
	  inner join deleted d
	  on i.IdentNo = d.IdentNo
	  and (i.CardType like 'C%' or i.CardType = 'G')
	  and i.BMObsolete <> d.BMObsolete
      and i.BMObsolete = 'N'
  END
END
-- sync updates to Contractor cards to Badgemaster_Contractor - End
GO

ALTER TABLE [dbo].[BadgeMaster] ENABLE TRIGGER [tr_badgemaster_update]
GO

