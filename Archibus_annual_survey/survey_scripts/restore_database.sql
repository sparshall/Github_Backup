-- Take a "copy only" backup

EXEC ATG_Tools.dbo.util_copyOnlyBackup @databaseName = N'WusmArchibus' -- nvarchar(255)

-- Above creates a new bak file under "D:\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\Backup\"
-- Adjust beloiw with file from above - for later restores from the same PROD refresh

USE [master]
ALTER DATABASE [WusmArchibus] SET SINGLE_USER WITH ROLLBACK IMMEDIATE
RESTORE DATABASE [WusmArchibus] FROM  DISK = N'D:\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\Backup\WusmArchibus_copyOnly_20250602 123323.bak' WITH  FILE = 1,  NOUNLOAD,  REPLACE,  STATS = 5
ALTER DATABASE [WusmArchibus] SET MULTI_USER

GO

EXEC sp_change_users_login 'Auto_Fix', 'DWArchibusUser'

EXEC sp_change_users_login 'Auto_Fix', 'AFM'

EXEC sp_change_users_login 'Auto_Fix', 'AISReadOnly'

EXEC sp_change_users_login 'Auto_Fix', 'ArchibusAutomation'
