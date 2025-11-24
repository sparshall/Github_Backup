/*	Script to setup service broker queing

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

-- enable service broker (only once)
ALTER DATABASE [BadgeMasterDB] SET ENABLE_BROKER WITH ROLLBACK IMMEDIATE;
GO
