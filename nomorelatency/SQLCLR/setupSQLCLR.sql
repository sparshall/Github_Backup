USE [BadgeMasterSource]
GO
EXECUTE [dbo].[sp_configure] 'clr enabled', 1;
EXECUTE [dbo].[sp_configure] 'CLR strict security', 0;
GO
RECONFIGURE;
GO

-- DROP ASSEMBLY CardProduction
CREATE ASSEMBLY CardProduction FROM 'C:\SQLCLR\CardProduction.dll' WITH PERMISSION_SET = UNSAFE
GO
-- DROP PROCEDURE bgp_PublishCredentialsIssued
CREATE PROCEDURE bgp_PublishCredentialsIssued (@cardId nvarchar(max))
AS EXTERNAL NAME CardProduction.CardProduction.PublishCredentialsIssued;
GO

-- Test
-- EXEC dbo.bgp_PublishCredentialsIssued '925165044'

