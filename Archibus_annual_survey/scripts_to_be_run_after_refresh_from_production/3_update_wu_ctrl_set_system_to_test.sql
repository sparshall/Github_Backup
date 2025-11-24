USE [WusmArchibus]
GO
/****** Object:  StoredProcedure [afm].[delete_non_space_team_from_em_dp]    Script Date: 3/4/2025 8:50:42 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


update afm.wu_ctrl set ctrl_value = 'Test' where ctrl_id = 4
