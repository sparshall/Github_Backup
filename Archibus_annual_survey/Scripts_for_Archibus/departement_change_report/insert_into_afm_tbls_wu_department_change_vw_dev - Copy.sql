
USE [WusmArchibus_Dev]
GO
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Scott Parshall
-- date updated 10/11/2023
-- insert value into afm_tbls for wu_usage


INSERT INTO [afm].[afm_tbls]
           ([table_name]
           ,[comments]
           ,[afm_module]
           ,[title]
           ,[is_sql_view]
           ,[title_ch]
           ,[title_de]
           ,[title_es]
           ,[title_fr]
           ,[title_it]
           ,[title_jp]
           ,[title_ko]
           ,[title_nl]
           ,[title_no]
           ,[title_zh]
           ,[title_01]
           ,[title_02]
           ,[title_03]
           ,[default_view]
           ,[table_type]
           ,[transfer_status]
           ,[ds]
           ,[owner])
     VALUES
           ('wu_department_change_vw'
           ,'Department Change Audit View'
           ,1
           ,'Department Change Audit View'
		   ,1
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,NULL
           ,'PROJECT DATA'
           ,'NO CHANGE'
           ,NULL
           ,NULL)
GO


