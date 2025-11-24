-- https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-service-broker?view=sql-server-ver16
-- https://learn.microsoft.com/en-us/sql/database-engine/service-broker/implementing-internal-activation?view=sql-server-ver16
-- https://learn.microsoft.com/en-us/sql/database-engine/service-broker/lesson-1-creating-the-base-conversation-objects?view=sql-server-ver16
-- https://learn.microsoft.com/en-us/sql/database-engine/service-broker/lesson-2-creating-an-internal-activation-procedure?view=sql-server-ver16

-- https://www.sqlservercentral.com/articles/service-broker-part-1-service-broker-basics
-- https://www.sqlshack.com/using-the-sql-server-service-broker-for-asynchronous-processing/
-- https://minyurov.files.wordpress.com/2019/04/service-broker-guide-v1.2.pdf



-- ALTER DATABASE [BadgeMasterSource] SET ENABLE_BROKER WITH ROLLBACK IMMEDIATE;
-- ALTER DATABASE [BadgeMasterSource] SET TRUSTWORTHY ON

use [BadgeMasterSource]

-- DROP MESSAGE TYPE [CredentialsCreatedMessage]
CREATE MESSAGE TYPE [CredentialsCreatedMessage] VALIDATION = NONE;
GO

-- DROP CONTRACT [CredentialsCreatedContract]
CREATE CONTRACT [CredentialsCreatedContract]
          ( [CredentialsCreatedMessage] SENT BY ANY
		  );
GO

-- DROP QUEUE dbo.CredentialsCreatedInitiatorQueue
CREATE QUEUE dbo.CredentialsCreatedInitiatorQueue;
GO

-- DROP QUEUE dbo.CredentialsCreatedReceiverQueue
CREATE QUEUE dbo.CredentialsCreatedReceiverQueue;
GO

-- DROP SERVICE CredentialsCreatedInitiatorService
--CREATE SERVICE CredentialsCreatedInitiatorService
--	ON QUEUE dbo.CredentialsCreatedInitiatorQueue;
--		([CredentialsCreatedContract]); 
GO

-- DROP SERVICE CredentialsCreatedReceiverService
CREATE SERVICE CredentialsCreatedReceiverService
	ON QUEUE dbo.CredentialsCreatedReceiverQueue
		([CredentialsCreatedContract]); 
GO

-- activation procedure
-- DROP PROCEDURE dbo.bgp_CredentialsCreatedActivationProc
ALTER PROCEDURE dbo.bgp_CredentialsCreatedActivationProc
    AS
      DECLARE @RecvReqDlgHandle UNIQUEIDENTIFIER;
      DECLARE @RecvReqMsg NVARCHAR(100);
      DECLARE @RecvReqMsgName sysname;
	  DECLARE @messagebody VARBINARY(MAX)
	  DECLARE @cardId NVARCHAR(MAX)

      WHILE (1=1)
      BEGIN

        BEGIN TRANSACTION;

        WAITFOR
        ( RECEIVE TOP(1)
            @RecvReqDlgHandle = conversation_handle,
            @RecvReqMsg = message_body,
            @RecvReqMsgName = message_type_name,
			@messagebody = message_body
          FROM dbo.CredentialsCreatedReceiverQueue
        ), TIMEOUT 5000;

        IF (@@ROWCOUNT = 0)
        BEGIN
          ROLLBACK TRANSACTION;
          BREAK;
        END

        IF @RecvReqMsgName = N'CredentialsCreatedMessage'
        BEGIN
			SELECT @cardId = CAST ( @messagebody as VARCHAR(255) ) 

		-- audit what we're doing
			INSERT INTO [dbo].[CredentialsCreatedMessageAudit]
					   ([ReceivedDate]
					   ,[ReceivedMessage])
				 VALUES
					  ( getdate(), 
					  @cardId )


			-- execute HTTP request to Azure function
			EXEC dbo.bgp_PublishCredentialsIssued @cardId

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

ALTER QUEUE dbo.CredentialsCreatedReceiverQueue
        WITH ACTIVATION
        ( STATUS = ON,
          PROCEDURE_NAME = dbo.bgp_CredentialsCreatedActivationProc,
          MAX_QUEUE_READERS = 1,
          EXECUTE AS OWNER
        );

-- send test message

DECLARE @dialog_handle UNIQUEIDENTIFIER;
BEGIN DIALOG @dialog_handle  
FROM SERVICE CredentialsCreatedReceiverService
TO SERVICE 'CredentialsCreatedReceiverService'
ON CONTRACT [CredentialsCreatedContract]
WITH ENCRYPTION = OFF;  
 
SEND ON CONVERSATION @dialog_handle 
	MESSAGE TYPE [CredentialsCreatedMessage]('925165044') ;

-- SELECT TOP 100 * FROM CredentialsCreatedMessageAudit order by 1 desc


-- select top 100 * from sys.transmission_queue order by enqueue_time desc
-- select * from sys.conversation_endpoints;
-- select * from dbo.CredentialsCreatedReceiverQueue

-- exec sp_readerrorlog  
-- C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\Log\SQLAGENT.OUT

--DECLARE  
--    @h UNIQUEIDENTIFIER, 
--    @t sysname, 
--    @b varbinary(MAX) 
 
----Note the semicolon..! 
--;RECEIVE TOP(1)  
--    @h = conversation_handle, 
--    @t = message_type_name, 
--    @b = message_body 
--FROM CredentialsCreatedReceiverQueue
--select CONVERT( VARCHAR(MAX), @b )

