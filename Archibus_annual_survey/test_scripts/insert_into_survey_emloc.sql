insert into afm.survey_emloc
(em_id, calc_relative_fte, adj_relative_fte, relative_work_percent, survey_pct_id, area_comn_Ocup, 
bl_id, completed, fl_id, grad_students, grad_students_paid, is_pi, rm_id, survey_proj_id
, survey_state, pct_id, percent_pay_total)
select ru.em_id, 0, 0, 0, sp.survey_pct_id, 0, sp.bl_id, 0,sp.fl_id,0,0,0,sp.rm_id, sp.survey_proj_id, 'N',rp.pct_id,0
--select  *
from afm.rmoccpct ru 
join afm.rmpct rp on rp.pct_id = ru.link_pct_id
join afm.survey_pct sp on sp.pct_id = rp.pct_id
left join afm.survey_emloc se on se.survey_pct_id = sp.survey_pct_id and se.em_id = ru.em_id
where sp.rm_type <> 'REM' and sp.status = 'Available' --and sp.survey_state = 'O'
and rp.date_end is null
and se.rm_id is null