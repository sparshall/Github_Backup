/*	Script to create BadgeMasterReplicationTrigger and enable it on BadgeMaster

	History
	2024-01-12	svf	Created
*/

-- send message on insert or update of badgemaster table
CREATE TRIGGER [dbo].[BadgeMasterReplicationTrigger]
   ON  [dbo].[BadgeMaster]
   AFTER INSERT,UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	DECLARE @cardId varchar(9) ;
	DECLARE insertedList CURSOR FOR SELECT cardId FROM inserted
	
	OPEN insertedList
	FETCH NEXT FROM insertedList INTO @cardId

	WHILE (@@FETCH_STATUS = 0)
		BEGIN

		INSERT INTO [dbo].[bgt_replication_log]
			([rl_card_id]
           , [rl_timestamp])
	     VALUES
           (@cardId
           ,GetDate());

			DECLARE @dialog_handle UNIQUEIDENTIFIER;
			BEGIN DIALOG @dialog_handle  
				FROM SERVICE [BadgeMasterInitiatorService]
				TO SERVICE 'BadgeMasterReplicationService'
				ON CONTRACT [BadgeMasterReplicationContract]
				WITH ENCRYPTION = OFF;  
 
			SEND ON CONVERSATION @dialog_handle 
				MESSAGE TYPE [BadgeMasterReplicationMessage](@cardId) ;

			FETCH NEXT FROM insertedList INTO @cardId
		END
	
	CLOSE insertedList
	DEALLOCATE insertedList

END
GO

-- ALTER TABLE [dbo].[BadgeMaster] ENABLE TRIGGER [BadgeMasterReplicationTrigger]
GO			
