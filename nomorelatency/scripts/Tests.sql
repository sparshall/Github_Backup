-- truncate table [BadgeMasterSource].[dbo].BadgeMaster 
-- truncate table [BadgeMasterReplica].[dbo].BadgeMaster 
-- truncate table [BadgeMasterSource].[dbo].[CredentialsCreatedMessageAudit]

-- -------------------------------------------------------
-- single person test (insert and update)
-- -------------------------------------------------------
INSERT INTO [BadgeMasterSource].[dbo].[BadgeMaster]([CardId],[WuPeopleId],[LastName],[FirstName],[LostCardCode],[CardCreateDate])
	VALUES ('925165044',1353693432,'Foster','Stephen',01,getdate() )

UPDATE [BadgeMasterSource].[dbo].[BadgeMaster] SET LostCardCode = LostCardCode + 1 WHERE CardId = '925165044'

-- EXEC [BadgeMasterSource].dbo.bgp_PublishCredentialsIssued '925165044'

select top 1000 * from [BadgeMasterSource].[dbo].BadgeMaster order by 1 desc
select top 1000 * from [BadgeMasterReplica].[dbo].BadgeMaster order by 1 desc

-- -------------------------------------------------------
-- bulk load test
-- -------------------------------------------------------
declare @startwith int = 2000
declare @counter int = @startwith
while (@counter < @startwith + 1000 )
BEGIN
INSERT INTO [BadgeMasterSource].[dbo].[BadgeMaster]([CardId],[WuPeopleId],[LastName],[FirstName],[LostCardCode],[CardCreateDate])
	VALUES ('999' + FORMAT(@counter,'000000'),133000000 + @counter,'Smith' + FORMAT(@counter,'000000'),'John' +FORMAT(@counter,'000000'),01,getdate() )
	SET @counter = @counter + 1
END

SELECT	( SELECT COUNT(*) FROM [BadgeMasterSource].[dbo].BadgeMaster  ) AS SourceCount,
		( SELECT COUNT(*) FROM [BadgeMasterReplica].[dbo].BadgeMaster  ) AS ReplicaCount

-- -------------------------------------------------------
-- bulk update test
-- -------------------------------------------------------
UPDATE [BadgeMasterSource].[dbo].BadgeMaster SET LostCardCode = 1 WHERE LostCardCode <> 1 
UPDATE [BadgeMasterSource].[dbo].[BadgeMaster] SET LostCardCode = LostCardCode + 1 

SELECT	( SELECT COUNT(*) FROM [BadgeMasterSource].[dbo].BadgeMaster WHERE LostCardCode <> 1  ) AS SourceCount,
		( SELECT COUNT(*) FROM [BadgeMasterReplica].[dbo].BadgeMaster WHERE LostCardCode <> 1 ) AS ReplicaCount


