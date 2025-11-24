USE [WusmArchibus]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW  afm.Complete_Survey_Application_vw as
			SELECT 
			STUFF((SELECT DISTINCT '|' + rtrim(em.name_display) FROM afm.em 
			JOIN afm.survey_pct t ON t.em_id = em.em_id 		
			WHERE t.bl_id = survey_rm.bl_id AND survey_rm.fl_id = survey_rm.fl_id AND t.rm_id = survey_rm.rm_id   and t.survey_proj_id = survey_rm.survey_proj_id         
			FOR XML PATH ('')), 1, 1, '')  AS piNames,
			
			(SELECT COUNT(1) FROM afm.survey_pct t WHERE t.bl_id = survey_rm.bl_id and t.fl_Id = survey_rm.fl_id and t.rm_id = survey_rm.rm_id and t.survey_proj_id = survey_rm.survey_proj_id) as splitTotal,
			
			survey_rm.survey_proj_id,survey_rm.bl_id,survey_rm.fl_id,survey_rm.rm_id,survey_rm.dv_id,survey_rm.dp_id,survey_rm.rm_cat,survey_rm.rm_type,survey_rm.area,
			survey_rm.status,survey_rm.proposed_rm_cat,survey_rm.proposed_rm_type,survey_rm.proposed_rm_use,survey_rm.rm_use,bl.name as bl_name,dp.name as dp_name,
			rmtype.description as rmtype_desc,survey_proj.year as survey_proj_year,survey_proj.survey_type isBaseYear,
			(case when survey_rm.rm_type IN ('253','254','255','256','257','258','259','260','315','325','335','345','355','575','579','885') 
			AND EXISTS (SELECT 1 from afm.survey_serv_rm serv WHERE survey_rm.bl_id = serv.survey_bl AND survey_rm.fl_id = serv.survey_fl AND survey_rm.rm_id = serv.survey_rm 
			AND survey_rm.survey_proj_id = serv.survey_proj_id) THEN 1 ELSE 0 END ) AS cap_em,
			rm.qcode AS qcode,
			(select service_rm_eligible from afm.rmtype where rmtype.rm_cat = survey_rm.rm_cat and rmtype.rm_type = survey_rm.rm_type) AS service_rm_eligible,
			(CASE WHEN EXISTS (SELECT 1 from afm.survey_benefit_pct ben WHERE 
			ben.serv_rm_id = serv.serv_rm_id) THEN 1 ELSE 0 END) benefit_room,
			(select TOP 1 recharge_center from afm.rmpct where rmpct.bl_id = survey_rm.bl_id and rmpct.fl_id = survey_rm.fl_id and rmpct.rm_id = survey_rm.rm_id and rmpct.date_end is null) recharge_center,
			STUFF((SELECT DISTINCT '|' + rtrim(recharge_center) FROM  afm.survey_pct t WHERE t.bl_id = survey_rm.bl_id AND t.fl_id = survey_rm.fl_id AND t.rm_id = survey_rm.rm_id 
          FOR XML PATH ('')), 1, 1, '')  AS rechargeCenterList,
			CASE WHEN EXISTS (SELECT 1 FROM afm.survey_benefit_pct pct WHERE pct.benefit_bl  = survey_rm.bl_id and pct.benefit_fl = survey_rm.fl_id and pct.benefit_rm = survey_rm.rm_id) THEN 1 ELSE 0 END is_benefit_rm,
			survey_rm.comments, survey_rm.surveyed_by, survey_rm.completed_by, survey_rm.date_surveyed
			FROM afm.survey_rm 
			LEFT OUTER JOIN afm.bl ON survey_rm.bl_id=bl.bl_id 
			LEFT OUTER JOIN afm.dp ON survey_rm.dv_id=dp.dv_id AND survey_rm.dp_id=dp.dp_id 
			LEFT OUTER JOIN afm.rmtype ON survey_rm.rm_cat=rmtype.rm_cat AND survey_rm.rm_type=rmtype.rm_type 
			LEFT OUTER JOIN afm.survey_proj ON survey_rm.survey_proj_id=survey_proj.survey_proj_id 
			LEFT OUTER JOIN afm.survey_serv_rm serv ON survey_rm.bl_id = serv.survey_bl and survey_rm.fl_id = serv.survey_fl and survey_rm.rm_id = serv.survey_rm
			LEFT OUTER JOIN afm.rm ON rm.bl_id = survey_rm.bl_id and rm.fl_id = survey_rm.fl_id and rm.rm_id = survey_rm.rm_id
			where afm.rmtype.service_rm_eligible = 1