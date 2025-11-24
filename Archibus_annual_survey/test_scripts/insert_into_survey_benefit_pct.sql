USE [WusmArchibus]
GO

INSERT INTO [afm].[survey_benefit_pct]
           ([benefit_bl]
           ,[benefit_fl]
           ,[benefit_rm]
           ,[benefit_dv_id]
           ,[benefit_dp_id]
           ,[serv_rm_id])
    (SELECT 
      [benefit_bl]
      ,[benefit_fl]
      ,[benefit_rm]
      ,[benefit_dv_id]
      ,[benefit_dp_id]
      ,[serv_rm_id]
  FROM [WusmArchibus].[afm].[survey_benefit_pct_bk20240516])
GO


