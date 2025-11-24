/*	Script to configure database for CLR

	History
	2024-01-12	svf	Created
*/

USE [BadgeMasterDB]
GO

-- configure datebase for CLR

ALTER DATABASE [BadgeMasterDB] SET TRUSTWORTHY ON
GO

EXECUTE [dbo].[sp_configure] 'clr enabled', 1;
EXECUTE [dbo].[sp_configure] 'CLR strict security', 0;
GO

RECONFIGURE;
GO
