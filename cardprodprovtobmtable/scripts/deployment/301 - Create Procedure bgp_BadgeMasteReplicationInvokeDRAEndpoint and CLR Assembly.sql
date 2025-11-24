/*	Script to create bgp_BadgeMasterReplicationInvokeDRAEndpoint and register CLR assembly

	History
	2024-01-12	svf	Created
*/

USE [BadgeMasterDB]
GO

--DROP PROCEDURE [dbo].[bgp_BadgeMasterReplicationInvokeDRAEndpoint]
--DROP ASSEMBLY BadgeMasterReplicationCLR
GO

CREATE ASSEMBLY BadgeMasterReplicationCLR FROM 'D:\BadgeMasterReplicationCLR\BadgeMasterReplication.dll' WITH PERMISSION_SET = UNSAFE
GO

CREATE PROCEDURE [dbo].[bgp_BadgeMasterReplicationInvokeDRAEndpoint]
		@address [nvarchar](max),
		@cardId [nvarchar](max)
	WITH EXECUTE AS CALLER
	AS EXTERNAL NAME [BadgeMasterReplicationCLR].[BadgeMasterReplication].[InvokeDRAEndpoint]
GO


