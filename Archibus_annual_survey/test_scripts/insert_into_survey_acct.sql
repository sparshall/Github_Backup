USE [WusmArchibus]
GO

INSERT INTO [afm].[survey_acct]
           ([survey_pct_id]
           ,[survey_acct]
           ,[survey_em_id]
           ,[survey_payroll_pct]
           ,[survey_proj_id]
           ,[surveyed_by])
     (
          SELECT 
      [survey_pct_id]
      ,[survey_acct]
      ,[survey_em_id]
      ,[survey_payroll_pct]
      ,[survey_proj_id]
      ,[surveyed_by]
  FROM [WusmArchibus].[afm].[survey_acct_bk20240516])
GO

update [afm].[survey_acct] set [survey_proj_id] = '2024_Annual'

