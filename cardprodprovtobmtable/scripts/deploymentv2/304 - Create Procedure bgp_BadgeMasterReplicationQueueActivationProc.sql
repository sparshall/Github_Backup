/*	Script to create bgp_BadgeMasterReplicationQueueActivationProc and assign it as the activation procedure

	History
	2024-01-12	svf	Created
*/

-- https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-service-broker?view=sql-server-ver16
-- https://learn.microsoft.com/en-us/sql/database-engine/service-broker/implementing-internal-activation?view=sql-server-ver16
-- https://learn.microsoft.com/en-us/sql/database-engine/service-broker/lesson-1-creating-the-base-conversation-objects?view=sql-server-ver16
-- https://learn.microsoft.com/en-us/sql/database-engine/service-broker/lesson-2-creating-an-internal-activation-procedure?view=sql-server-ver16

-- https://www.sqlservercentral.com/articles/service-broker-part-1-service-broker-basics
-- https://www.sqlshack.com/using-the-sql-server-service-broker-for-asynchronous-processing/
-- https://minyurov.files.wordpress.com/2019/04/service-broker-guide-v1.2.pdf

USE [BadgeMasterDB]
GO

--DROP PROCEDURE [dbo].[bgp_BadgeMasterReplicationQueueActivationProc]
GO


-- create badgemaster replication queue activiation procedure to process messages received
CREATE PROCEDURE [dbo].[bgp_BadgeMasterReplicationQueueActivationProc]
    AS
      DECLARE @RecvReqDlgHandle UNIQUEIDENTIFIER;
      DECLARE @RecvReqMsg VARBINARY(MAX);
      DECLARE @RecvReqMsgName sysname;
	  DECLARE @cardId NVARCHAR(MAX);
	  
	  -- TODO: Move to some kind of configuration
	  DECLARE @address NVARCHAR(MAX) = 
		case when @@SERVERNAME = 'WUIT-S-14315' 
				then 'https://cardprodqueuetosisbmtable-v3-prod.eaint.wustl.edu/api/DRA1/queueandruntask' 
				else 'https://cardprodqueuetosisbmtable-v3-test.eaint.wustl.edu/api/DRA1/queueandruntask' 
		end;

      WHILE (1=1)
      BEGIN

        BEGIN TRANSACTION;

        WAITFOR
        ( RECEIVE TOP(1)
            @RecvReqDlgHandle = conversation_handle,
            @RecvReqMsg = message_body,
            @RecvReqMsgName = message_type_name
          FROM dbo.[BadgeMasterReplicationQueue]
        ), TIMEOUT 5000;

        IF (@@ROWCOUNT = 0)
        BEGIN
          ROLLBACK TRANSACTION;
          BREAK;
        END

        IF @RecvReqMsgName = N'BadgeMasterReplicationMessage'
        BEGIN
			SELECT @cardId = CAST ( @RecvReqMsg as VARCHAR(255) ) 

			-- audit what we're doing
			PRINT '[BadgeMasterDB].[dbo].[BadgeMasterReplicationQueueActivationProc]: (INFO) Received ' + @RecvReqMsgName + ' for CardId ' + @cardId + '; invoking DRA endpoint at ' + @address

			-- execute HTTP request to DRA endpoint
			EXEC [dbo].[bgp_BadgeMasterReplicationInvokeDRAEndpoint] @address, @cardId

			PRINT '[BadgeMasterDB].[dbo].[BadgeMasterReplicationQueueActivationProc]: (INFO) Processed ' + @RecvReqMsgName + ' for CardId ' + @cardId
        END
        ELSE IF @RecvReqMsgName =
            N'https://schemas.microsoft.com/SQL/ServiceBroker/EndDialog'
        BEGIN
           END CONVERSATION @RecvReqDlgHandle;
        END
        ELSE IF @RecvReqMsgName =
            N'https://schemas.microsoft.com/SQL/ServiceBroker/Error'
        BEGIN
           END CONVERSATION @RecvReqDlgHandle;
        END

        COMMIT TRANSACTION;

      END
GO

-- attach activation procedure to the queue
ALTER QUEUE [dbo].[BadgeMasterReplicationQueue] 
		WITH	STATUS = ON , 
				RETENTION = OFF , 
				ACTIVATION (  
					STATUS = ON , 
					PROCEDURE_NAME = [dbo].[bgp_BadgeMasterReplicationQueueActivationProc] , 
					MAX_QUEUE_READERS = 1 , 
					EXECUTE AS OWNER  ), 
				POISON_MESSAGE_HANDLING (STATUS = ON) 

GO			
