USE [WusmArchibus_dev]
GO
--select * from [afm].[survey_pct]
delete from [afm].[survey_rmuse]
set identity_insert [afm].[survey_rmuse] on

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [survey_rmuse_surveyed_by]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [survey_rmuse_rm_use]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [survey_rmuse_fl_id]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [survey_rmuse_bl_id]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [FK__survey_rm__surve__21A4EF77]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [DF__survey_rm__saved__3B64C17A]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [DF_survey_rmuse_survey_state]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [df_pct_space]
GO

ALTER TABLE [afm].[survey_rmuse] DROP CONSTRAINT [DF__survey_rm__compl__3D4D09EC]
GO

INSERT INTO [afm].[survey_rmuse]
           ([bl_id]
           ,[fl_id]
           ,[rm_id]
           ,[completed]
           ,[date_surveyed]
           ,[rm_use]
           ,[pct_space]
           ,[survey_pct_id]
           ,[survey_proj_id]
           ,[survey_state]
           ,[surveyed_by]
           ,[pct_space_calc]
           ,[pct_space_prior_year]
		   ,[survey_rmuse_id]
           ,[saved])
    SELECT  [bl_id]
      ,[fl_id]
      ,[rm_id]
      ,try_convert(int, [completed]) as 'completed'  
      ,try_convert(datetime, [date_surveyed]) as 'date_surveyed'
      ,[rm_use]
      ,try_convert(float, [pct_space] ) as 'pct_space'
      ,try_convert(int, [survey_pct_id]) as 'survey_pct_id'
      ,[survey_proj_id]
      ,[survey_state]
      ,[surveyed_by]
      ,try_convert(float, [pct_space_calc]) as 'pct_space_calc'
      ,try_convert(float, [pct_space_prior_year]) as 'pct_space_prior_year'
      ,try_convert(int, [survey_rmuse_id]) as 'survey_rmuse_id'
      ,try_convert(int, [saved]) as 'saved'
  FROM [WusmArchibus].[afm].[survey_rmuse_bkup]
GO

ALTER TABLE [afm].[survey_rmuse] ADD  DEFAULT ((0)) FOR [completed]
GO

ALTER TABLE [afm].[survey_rmuse] ADD  CONSTRAINT [df_pct_space]  DEFAULT ((0.0)) FOR [pct_space]
GO

ALTER TABLE [afm].[survey_rmuse] ADD  CONSTRAINT [DF_survey_rmuse_survey_state]  DEFAULT ('N') FOR [survey_state]
GO

ALTER TABLE [afm].[survey_rmuse] ADD  DEFAULT ((0)) FOR [saved]
GO

ALTER TABLE [afm].[survey_rmuse]  WITH CHECK ADD FOREIGN KEY([survey_proj_id])
REFERENCES [afm].[survey_proj] ([survey_proj_id])
GO

ALTER TABLE [afm].[survey_rmuse]  WITH CHECK ADD  CONSTRAINT [survey_rmuse_bl_id] FOREIGN KEY([bl_id])
REFERENCES [afm].[bl] ([bl_id])
GO

ALTER TABLE [afm].[survey_rmuse] CHECK CONSTRAINT [survey_rmuse_bl_id]
GO

ALTER TABLE [afm].[survey_rmuse]  WITH CHECK ADD  CONSTRAINT [survey_rmuse_fl_id] FOREIGN KEY([bl_id], [fl_id])
REFERENCES [afm].[fl] ([bl_id], [fl_id])
GO

ALTER TABLE [afm].[survey_rmuse] CHECK CONSTRAINT [survey_rmuse_fl_id]
GO

ALTER TABLE [afm].[survey_rmuse]  WITH CHECK ADD  CONSTRAINT [survey_rmuse_rm_use] FOREIGN KEY([rm_use])
REFERENCES [afm].[rmuse] ([rm_use])
GO

ALTER TABLE [afm].[survey_rmuse] CHECK CONSTRAINT [survey_rmuse_rm_use]
GO

ALTER TABLE [afm].[survey_rmuse]  WITH CHECK ADD  CONSTRAINT [survey_rmuse_surveyed_by] FOREIGN KEY([surveyed_by])
REFERENCES [afm].[em] ([em_id])
GO

ALTER TABLE [afm].[survey_rmuse] CHECK CONSTRAINT [survey_rmuse_surveyed_by]
GO

