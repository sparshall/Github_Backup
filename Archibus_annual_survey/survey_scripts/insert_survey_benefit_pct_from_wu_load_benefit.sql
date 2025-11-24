USE [WusmArchibus]
GO

INSERT INTO [afm].[survey_benefit_pct]
           ([benefit_bl]
           ,[benefit_fl]
           ,[benefit_rm]
           ,[benefit_dv_id]
           ,[benefit_dp_id]
           ,[serv_rm_id])
    SELECT  [bl_id]
      ,[fl_id]
      ,[rm_id]
      ,[dv_id]
      ,[dp_id]
      ,[serv_rm_id]
  FROM [WusmArchibus].[afm].[wu_test_data_benefit]
GO


