USE [CardProduction]

-- truncate table [dbo].[BadgeMasterReplica]

SELECT TOP (1000) *
  FROM [dbo].[BadgeMaster]
  ORDER BY CARDID


SELECT TOP (1000) *
  FROM [dbo].[BadgeMasterReplica]
  ORDER BY CARDID

-- truncate table [dbo].[BadgeMasterReplicationAudit]

UPDATE [dbo].[BadgeMaster] SET LostCardCode = LostCardCode + 1 WHERE CardId = '000088493'

UPDATE [dbo].[BadgeMaster] SET LostCardCode = LostCardCode + 1 WHERE CardId in  (select TOP (100) cardid from BadgeMaster where cardid > '002660112' ORDER BY cardid  )
GO
SELECT TOP (1000) *
  FROM [dbo].[BadgeMasterReplica]
  ORDER BY CARDID

GO
SELECT TOP (1000) * from [dbo].[BadgeMasterReplicationAudit] order by 1 desc
GO

--SELECT TOP (1000) *
--  FROM [dbo].[BadgeMaster]
--  where LastName = 'Foster'
--  ORDER BY CARDID



--DECLARE @dialog_handle UNIQUEIDENTIFIER;
--BEGIN DIALOG @dialog_handle  
--	FROM SERVICE [BadgeMasterInitiatorService]
--	TO SERVICE 'BadgeMasterReplicationService'
--	ON CONTRACT [BadgeMasterReplicationContract]
--	WITH ENCRYPTION = OFF;  
 
--SEND ON CONVERSATION @dialog_handle 
--	MESSAGE TYPE [BadgeMasterReplicationMessage](N'xyzzy');
	 
--END CONVERSATION  @dialog_handle 

SELECT TOP (1000) *, casted_message_body = 
CASE message_type_name WHEN 'BadgeMasterReplicationMessage' 
  THEN CAST(message_body AS VARCHAR(255)) 
  ELSE message_body 
END 
FROM [CardProduction].[dbo].[BadgeMasterReplicationQueue] WITH(NOLOCK)


-- EXEC [dbo].[BadgeMasterReplicationInvokeDRAEndpoint] @address = N'https://localhost:7021/api/DRA1/queueandruntask', @cardId = N'000011745'
-- EXEC [dbo].[BadgeMasterReplicationInvokeDRAEndpoint] @address = N'https://cardprodqueuetosisbmtable-v3-dev.eaint.wustl.edu/api/DRA1/queueandruntask', @cardId = N'000106002'

GO
