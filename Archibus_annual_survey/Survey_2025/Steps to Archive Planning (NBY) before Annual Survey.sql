------------------------------
-- get counts prior to archive
select count(*) from afm.survey_pct
select count(*) from afm.survey_rm
select count(*) from afm.survey_rmuse
select count(*) from afm.survey_emloc
select count(*) from afm.survey_acct
select count(*) from afm.survey_benefit_pct bp
join afm.survey_serv_rm ssr on ssr.serv_rm_id = bp.serv_rm_id


select * from afm.survey_proj  -- 2021_Planning
select * from afm.hsurvey_proj

/*************************************************************
Keep people out of the survey while we start the new annual.
Back up the security table, delete all rows except for yours.
***************************************************************/
---------------------------------------------------------
-- Create a backup of afm.

select * into afm.em_dp_bk202206 from afm.em_dp  -- 9529
select * from afm.em_dp_bk202206

-- delete all rows from afm.em_dp except for people doing survey work
select em_id from afm.em where email like '%drullat%'  

select * from afm.em_dp where em_id  in ('1508153', '1353443247')                      
--This is all the members of the space team
delete from afm.em_dp where em_id not in ('1508153', '1353443247','1353530766', '1353588319', 
'1353614052','1549532','1353495616','1353662190','1353697890')                      





-------------------------------
-- Delete anything that is not done from survey_pct

delete sr
--select *
from afm.survey_rmuse sr 
join afm.survey_pct sp on sp.survey_pct_id = sr.survey_pct_id
join 
(
select distinct bl_id, fl_id, rm_id
from afm.survey_pct
where status <> 'Available' or survey_state <> 'O'
) spi on spi.bl_Id = sp.bl_id and spi.fl_id = sp.fl_Id and spi.rm_id = sp.rm_id;


delete sr
--select *
from afm.survey_acct sr 
join afm.survey_pct sp on sp.survey_pct_id = sr.survey_pct_id
join 
(
select distinct bl_id, fl_id, rm_id
from afm.survey_pct
where status <> 'Available' or survey_state <> 'O'
) spi on spi.bl_Id = sp.bl_id and spi.fl_id = sp.fl_Id and spi.rm_id = sp.rm_id

delete sr
--select *
from afm.survey_emloc sr 
join afm.survey_pct sp on sp.survey_pct_id = sr.survey_pct_id
join 
(
select distinct bl_id, fl_id, rm_id
from afm.survey_pct
where status <> 'Available' or survey_state <> 'O'
) spi on spi.bl_Id = sp.bl_id and spi.fl_id = sp.fl_Id and spi.rm_id = sp.rm_id



delete sp
--select sp.bl_id, sp.fl_id, sp.rm_id, sp.dp_id, sp.em_id, sp.recharge_center, sp.date_effective, sp.pct_space, sp.status, sp.survey_state
from afm.survey_pct sp
join 
(
select distinct bl_id, fl_id, rm_id
from afm.survey_pct
where status <> 'Available' or survey_state <> 'O'
) spi on spi.bl_Id = sp.bl_id and spi.fl_id = sp.fl_Id and spi.rm_id = sp.rm_id

-- delete survey_rm with missing survey_pct
delete sr
--select * 
from afm.survey_rm sr
join afm.rm on rm.bl_id = sr.bl_id and rm.fl_id = sr.fl_id and rm.rm_id = sr.rm_id and rm.rm_type <> 'REM'
left join 
(
select distinct bl_id, fl_id, rm_id
from afm.survey_pct
--where status <> 'Available' or survey_state <> 'O'
) sp on sp.bl_Id = sr.bl_id and sp.fl_id = sr.fl_Id and sp.rm_id = sr.rm_id
where sp.bl_id is null




/**===============================================
-------------------------------------------------------
ARCHIVE THE SURVEY
In ManageSpace - select the Archive Survey from the menu
**/

-- Check what the next survey should be named
select * from afm.survey_proj 
-- make sure not to create a duplicate survey year.
select * from afm.hsurvey_proj


select count(*) from afm.hsurvey_pct where survey_proj_id = '2021_Planning'
select count(*) from afm.hsurvey_rm where survey_proj_id = '2021_Planning'
select count(*) from afm.hsurvey_rmuse where survey_proj_id = '2021_Planning'
select count(*) from afm.hsurvey_emloc where survey_proj_id = '2021_Planning'
select count(*) from afm.hsurvey_acct where survey_proj_id = '2021_Planning'
select count(*) from afm.hsurvey_benefit_pct bp
	join afm.hsurvey_serv_rm ssr on ssr.serv_rm_id = bp.serv_rm_id
	where survey_proj_id = '2021_Planning'


/**===============================================
-------------------------------------------------------
START THE NEXT BASE/ANNUAL SURVEY
Stay consistent with the naming convention ex: 2020_Annual
In ManageSpace - select Create Survey.  Survey_Type = Base Year, Fiscal Year = year of survey.
This may take several minutes.   If you get a popup telling you that Archibus is unresponsive, continue to select wait. 
It runs in the background so you can't tell it's still doing anything.  Wait 10 minutes and run the following, 

Watch the Apache log: C:\Program Files\Apache Software Foundation\Tomcat 9.0_Tomcat9-archibus\webapps\archibus\WEB-INF\config

there should be over 50,000 rows in the first around 10,000 in the second.  Check the log if you don't get rows.

select count(1) from afm.survey_pct
select count(1) from afm.survey_serv_rm
_____________________________________________________
**/

						

/**===============================================
-------------------------------------------------------
After you have archived and started a new annual survey
**/



-- **** NIGHTSTREAM WILL DO THIS
---------------------------------------------------
-- insert rows were survey is missing.
-- insert into survey_rm
--insert into afm.survey_rm
--(bl_id, fl_id, rm_id, area, cap_em, proposed_cap_em, 
--dp_id, dv_id, rm_cat, rm_type, status, survey_proj_id, qcode)
--select rm.bl_id, rm.fl_id, rm.rm_id, rm.area, 0, 0, 
--rm.dp_id, rm.dv_id, rm.rm_cat, rm.rm_type, 'Available', proj.survey_proj_id, rm.qcode
--from afm.rm 
--join afm.survey_proj proj on proj.date_closed is null
--left outer join afm.survey_rm sr on sr.bl_id =rm.bl_id and sr.fl_id = rm.fl_id and sr.rm_id = rm.rm_id
--where rm.rm_type <> 'REM'
--and sr.rm_id is null;
----and rp.bl_id = '00045'
----and rp.bl_id in ( '00587', '00045')  -- 238 in 00045
----order by rm.bl_id, rm.fl_id, rm.rm_id

--select * from afm.survey_rm sr
--left outer join afm.survey_pct sp on sr.bl_id =sp.bl_id and sr.fl_id = sp.fl_id and sr.rm_id = sp.rm_id
--where sr.rm_type <> 'REM' and sp.bl_id is null



-- **** NIGHTSTREAM WILL DO THIS
---------------------------------------------------
--insert into afm.survey_pct 
--(area_rm, bl_id, completed, dp_id, dv_id, em_id, fl_id, pct_id, pct_space, 
--rm_cat, rm_id, rm_type, submitted, survey_proj_id, survey_state, status, date_effective,
--recharge_center, is_respparty_update)
--select case when isnull(rp.area_rm,0) = 0 then rm.area else rp.area_rm end, 
--rp.bl_id, 0 , rp.dp_id, rp.dv_id, rp.pi_em_id, rp.fl_id, rp.pct_id, rp.pct_space,
--rp.rm_cat, rp.rm_id, rp.rm_type, 0, proj.survey_proj_id, 'O','Available', rp.date_start,
--rp.recharge_center, 0
--from afm.rmpct rp 
--join afm.survey_proj proj on proj.date_closed is null
--join afm.rm on rp.bl_id =rm.bl_id and rp.fl_id = rm.fl_id and rm.rm_id = rp.rm_id
--left outer join afm.survey_pct sp on rp.bl_id = sp.bl_id and rp.fl_id = sp.fl_id and rp.rm_id = sp.rm_id
--where rm.rm_type <> 'REM'
--and rp.date_end is null
--and sp.rm_id is null;

--------------------------------------------------
-- Put occupants back in.
-- THis is not needed.  They are already there.

--select * from afm.survey_emloc

--insert into afm.survey_emloc
--(em_id, calc_relative_fte, adj_relative_fte, relative_work_percent, survey_pct_id, area_comn_Ocup, 
--bl_id, completed, fl_id, grad_students, grad_students_paid, is_pi, rm_id, survey_proj_id
--, survey_state, pct_id, percent_pay_total)
--select ru.em_id, 0, 0, 0, sp.survey_pct_id, 0, sp.bl_id, 0,sp.fl_id,0,0,0,sp.rm_id, sp.survey_proj_id, 'N',rp.pct_id,0
----select  *
--from afm.rmoccpct ru 
--join afm.rmpct rp on rp.pct_id = ru.link_pct_id
--join afm.survey_pct sp on sp.pct_id = rp.pct_id
--left join afm.survey_emloc se on se.survey_pct_id = sp.survey_pct_id and se.em_id = ru.em_id
--where sp.rm_type <> 'REM' and sp.status = 'Available' and sp.survey_state = 'O'
--and rp.date_end is null
--and se.rm_id is null
--;
----and rp.bl_id = '00045'
----and rp.bl_id in ( '00587', '00045')  -- 238 in 00045
----order by rp.bl_id, rp.fl_id, rp.rm_id;





/************************************************************
** Archive current planning data and then update new survey
***************************************/
select * into afm.rmpct_bk20220630 from afm.rmpct
select * into afm.rmusepct_20220630 from afm.rmusepct
select * into afm.rmoccpct_20220630 from afm.rmoccpct

---------------------------------------------
-- execute Nightstream
-- Ingore "Warning: Null value is eliminated by an aggregate or other SET operation."
exec afm.wu_survey_update_control


---------------------------------------------
-- make sure nothing failed!
select * from afm.wu_batch_log_detail order by CreatedDate desc

-- verify CurrentSurveyProject and CurrentPlanningMonth
 select * from afm.wu_ctrl

-- check for splits that don't add to 100
-- should just be a handful (302 for 2022 Annual)
select bl_id, fl_id, rm_id, sum(pct_space)
from afm.survey_pct
group by bl_id, fl_id, rm_id
having sum(pct_space) <> 100


-- Make sure benefitting rooms are back (~14,661 Rows for 2022 Annual)
select * from afm.survey_benefit_pct bp 
join afm.survey_serv_rm sr on sr.serv_rm_id = bp.serv_rm_id

-- check current occ flag (854 for 2022 Annual)
select sp.bl_id, sp.fl_id, sp.rm_id, sp.dp_id, sp.em_id, sp.recharge_center, sp.pct_space, sp.rm_type, sp.status, sp.pct_id, rp.bl_id, rp.rm_id, rp.date_end
, se.em_id, se.current_occ,ro.em_id, ro.current_occ
 from afm.survey_pct sp
 join afm.survey_emloc se on se.survey_pct_id = sp.survey_pct_id
 left join afm.rmpct rp on rp.pct_id = sp.pct_id 
 left join afm.rmoccpct ro on ro.link_pct_id = rp.pct_id and se.em_id = ro.em_id
  where se.current_occ <> 1


----------------------------------------------------------
-- Checking counts in archive tables.

select count(*) from afm.hsurvey_pct where survey_proj_id = '2022_Planning'
select count(*) from afm.hsurvey_rm where survey_proj_id = '2022_Planning'
select count(*) from afm.hsurvey_rmuse where survey_proj_id = '2022_Planning'
select count(*) from afm.hsurvey_emloc where survey_proj_id = '2022_Planning'
select count(*) from afm.hsurvey_acct where survey_proj_id = '2022_Planning'
select count(*) from afm.hsurvey_benefit_pct bp
	join afm.hsurvey_serv_rm ssr on ssr.serv_rm_id = bp.serv_rm_id
	where survey_proj_id = '2022_Planning'

/*****************************************
-- Go into Space and make sure you can get to the new survey
*****************************************/

-- login
-- Space Inventory -> ManageSpace-Gatekeeper -> Complete Survey
-- find a building with lots of splits; 
-- select one with 2 or more and view details.  Should be 100%

-- rooms that had planning changes (in the middle of the year)
-- use this to test annualization
-- pick one and then verify in Space: 
--		Space Inventory -> ManageSpace-Gatekeeper -> Complete Survey; 
--			search by CCH rollup (e.g. CH00462)
--			search by building and room (e.g. 00003, 00504)
--			pick room to see splits (might need to find room that is not a recharge center)
--			view history and compare with details
--			should see splits in the current year that cover a good portion of the year (from start / end dates)

SELECT bl_id, fl_id, rm_id, dp_id, pct_space, date_end
FROM afm.rmpct r1
WHERE date_end BETWEEN '09/01/2021' AND '02/01/2022'
AND pct_space = 100 AND recharge_center IS NULL
AND EXISTS (SELECT 1 FROM afm.rmpct r2 WHERE r2.bl_id = r1.bl_id AND r2.rm_id = r1.rm_id AND r2.dp_id <> r1.dp_id AND r2.date_start >= r1.date_end
	AND r1.dp_id <> '00000' AND r2.dp_id <> '000000')
ORDER BY bl_id, rm_id




/*******************************************
 Put security rows back in.
*****************************************/

--select top 100 * from afm.em_dp

-- give someone access to everything (copied from jennifer lankford); change '[wu people id]' 
--insert into afm.em_dp
--select '[wu people id]' as em_id, bu_id, dv_id, dp_id, contact_type, md_id, school_admin_other, null
--from afm.em_dp ed
--where em_id = '1353495616'                          
--and not exists (select 1 from afm.em_dp ed2 where ed2.em_id = '[wu people id]' and ed2.dp_id = ed.dp_id)

------------------------------------------
-- Process runs and add security back for CA users.  This gets everyone else.
insert into afm.em_dp
select bk.* from afm.em_dp_bk202206 bk
left join afm.em_dp ed on ed.em_Id  = bk.em_id and ed.dp_id = bk.dp_id
where ed.em_id is null

-- Now update contact type for CA users.
update ed set contact_type = bk.contact_type
--select *
from afm.em_dp_bk202206 bk
 join afm.em_dp ed on ed.em_Id  = bk.em_id and ed.dp_id = bk.dp_id
where ed.contact_type <> bk.contact_type



