USE
wusmarchibus
SELECT 	
bl.site_id
,sp.[bl_id]
     ,sp.[fl_id]
	  ,sp.[rm_id]
	   ,sp.[rm_type]
	    ,sp.[rm_cat]    
      ,sp.[dp_id]
	,dp.name as 'Department_name'
      ,sp.[dv_id]
	  ,dv.name as 'Division_name'
      ,sp.[em_id] as 'Pi'
	  ,e.name as 'pi_Name'
	--  ,coalesce(dm.unassignable_sw, d.unassignable_sw, rtm.unassignable_sw, rt.unassignable_sw ,rc.unassignable_sw, rcm.unassignable_sw) as 'unassignable_sw'  
	 ,[recharge_center]
	  ,sp.[status]
      ,srm.rm_use  
	  ,rmuse.description as 'rmuse_description'
      ,sp.[pct_space]  
     
  FROM [afm].[survey_pct] as sp  
  left outer join afm.survey_rmuse as srm  on sp.survey_pct_id = srm.survey_pct_id
  left join afm.dp as dp on dp.dp_id = sp.dp_id
   left join afm.dv as dv on dv.dv_id = sp.dv_id 
   left join afm.em as e on e.em_id = sp.em_id 
   left join afm.rmuse as rmuse on rmuse.rm_use = srm.rm_use
  left join afm.bl as bl on sp.bl_id = bl.bl_id