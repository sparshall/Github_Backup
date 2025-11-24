/*	Script to delete messaging objects for queuing

	History
	2024-01-12	svf	Created
*/

USE [BadgeMasterDB]
GO

DROP TRIGGER [dbo].[BadgeMasterReplicationTrigger];
GO

DROP PROCEDURE [dbo].[bgp_BadgeMasterReplicationQueueActivationProc]
GO

DROP PROCEDURE [dbo].[bgp_BadgeMasterReplicationInvokeDRAEndpoint]
GO
DROP ASSEMBLY BadgeMasterReplicationCLR
GO

DROP  SERVICE [BadgeMasterInitiatorService];
GO

DROP QUEUE [BadgeMasterInitiatorQueue];
GO

DROP SERVICE [BadgeMasterReplicationService];
GO

DROP QUEUE [BadgeMasterReplicationQueue];
GO


DROP CONTRACT [BadgeMasterReplicationContract];
GO

DROP MESSAGE TYPE [BadgeMasterReplicationMessage];
GO

