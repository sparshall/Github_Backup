USE [WUSMArchibus]
GO
/****** Object:  StoredProcedure [afm].[wu_survey_pct_resplit]    Script Date: 6/6/2024 1:50:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/**********************************************************
THis stored proc takes resplit rooms that have been previously loaded into
afm.wu_survey_pct_staging and uses them to resplit afm.survey_pct.

It checks the data in the staging table for obvious errors.  It will generate an audit
report and will not perform the update until the audit comes back clean.


06/05/2018		Kevin Howe		Physops- 64E Space Consolidation Survey Replacement
		Implement stored proc
09/14/2020		Emily Asbury	EA-3286 WD Remove hardcode dp values to be ready for Workday CCH Rollups.  
								-- Use dp's in wu_survey_autosurvey_ctrl table for holding space
								-- and rmcat.occupiable = 0 instead of '000000'
								-- Also check that the dp_id is an active dp.
**********************************************************/
ALTER PROCEDURE [afm].[wu_survey_pct_resplit]
	@TryUpdate bit=1,
	@SendEmail bit=1
AS
BEGIN
	set nocount on;

	declare @SurveyType int = (select top 1 survey_type from afm.survey_proj where date_closed is null) --0: Planning, 1: Annual
	declare @StartTranCount   int = @@TRANCOUNT,
		@StartDetailId    int = null,
		@Step	          varchar(50),
		@Step1	          varchar(50),
		@BatchId          int,
		@sql			varchar(1000),
		@bkem			varchar(50),
		@bkem1					varchar(50)
	--IF OBJECT_ID('tempdb..#Log', 'U') is not null
	--	drop table #Log
exec @BatchId=afm.wu_log_open 'wu_survey_pct_resplit';

set @bkem = 'afm.survey_pct_resplit_Log' 
set @bkem1 = 'survey_pct_resplit_Log' 

--set @sql = 'IF  EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N''' + @bkem1 + ''')'  
--set @sql = @SQL + 'BEGIN ' 
--set @sql = @sql + 'DROP TABLE ' + @bkem + ' ' 
--set @sql = @SQL + 'END' 
--print @sql

Begin transaction
exec (@sql)
commit


	--create table afm.survey_pct_resplit_Log
	--(
	--	 log_id				int				identity(1,1) primary key
	--	,error_type			varchar(50)		null
	--	,error_desc			varchar(2000)	null
	--	,bl_id				char(8)			not null
	--	,fl_id				char(4)			not null
	--	,rm_id				char(8)			not null
	--	,dp_id				char(16)		not null
	--	,emplid				varchar(12)		null
	--	,recharge_center	varchar(100)	null
	--	,date_entered		datetime		null
	--)

	
	set @step = 'update afm.wu_survey_pct_staging'
	exec @StartDetailId=afm.wu_log_write 'Starting initialize fields', 'INFO', @Step, @BatchId
	--initialize the fields we'll be fiddling with
	update afm.wu_survey_pct_staging
	set emplid			= NULLIF(RTRIM(emplid),''),
		recharge_center	= NULLIF(RTRIM(recharge_center),''),
		survey_pct_id	= null,
		pct_id			= null,
		esa_status		= null,
		last_processed	= GETDATE()
	exec @StartDetailId=afm.wu_log_write 'Update rm_cat rm.type and survey_proj_id', 'INFO', @Step, @BatchId	
	update ss
	set ss.rm_cat         = sr.rm_cat,
		ss.rm_type        = sr.rm_type,
		ss.survey_proj_id = sr.survey_proj_id
	-- select * 
	from afm.wu_survey_pct_staging ss
	join afm.survey_rm sr on ss.bl_id=sr.bl_id and ss.fl_id=sr.fl_id and ss.rm_id=sr.rm_id

	exec @StartDetailId=afm.wu_log_write 'update em_id from emplid in staging table', 'INFO', @Step, @BatchId	
	-- update em_id from emplid in staging table
	update ss
	set ss.em_id = e.em_id
	-- select *
	from afm.wu_survey_pct_staging ss
	left join afm.em e on ss.emplid = e.em_number --and e.[status]='Active'

	exec @StartDetailId=afm.wu_log_write 'use the same survey_pct_id if the keys match', 'INFO', @Step, @BatchId	
	exec @StartDetailId=afm.wu_log_write 'update the service and benefitting flags', 'INFO', @Step, @BatchId	
	-- use the same survey_pct_id if the keys match.  
	-- update the service and benefitting flags.
	update ss
	set ss.survey_pct_id  = sp.survey_pct_id,
		-- select 
		ss.is_service     = IIF(sr.serv_rm_id in (select serv_rm_id from afm.survey_benefit_pct), 1, 0),
		ss.is_benefitting = IIF(1 = (select 1 from afm.survey_benefit_pct br 
		                              where br.benefit_bl = sp.bl_id and br.benefit_fl = sp.bl_id and br.benefit_rm = sp.rm_id), 1, 0)
	from afm.wu_survey_pct_staging ss
	left join afm.survey_pct sp on exists
		(
			select ss.bl_id, ss.fl_id, ss.rm_id, ss.dp_id, ss.em_id, ss.recharge_center --note: em_id may be erroneously null
		intersect
			select sp.bl_id, sp.fl_id, sp.rm_id, sp.dp_id, sp.em_id, sp.recharge_center
		)
	left join afm.survey_serv_rm sr on ss.bl_id=sr.survey_bl and ss.fl_id=sr.survey_fl and ss.rm_id=sr.survey_rm

	exec @StartDetailId=afm.wu_log_write 'use the same pct_id if the keys match back to rmpct', 'INFO', @Step, @BatchId
	-- use the same pct_id if the keys match back to rmpct
	update ss
	set ss.pct_id = rp.pct_id
	from afm.wu_survey_pct_staging ss
	join afm.rmpct rp on exists
		(
			select ss.bl_id, ss.fl_id, ss.rm_id, ss.dp_id, ss.em_id, ss.recharge_center --note: em_id may be erroneously null
		intersect
			select rp.bl_id, rp.fl_id, rp.rm_id, rp.dp_id, rp.pi_em_id, rp.recharge_center
		)
	where rp.date_end is null
	

exec @StartDetailId=afm.wu_log_write 'calculate area_rm from room area * %space, with tweaked rounding so that at 100%, sum(area_rm) = room area', 'INFO', @Step, @BatchId
	--calculate area_rm from room area * %space, with tweaked rounding so that at 100%, sum(area_rm) = room area.
	update b
	set area_rm = case	when tot_err > 0 and tot_err > threshold_minus then calcArea + err - 0.01
						when tot_err < 0 and tot_err < threshold_plus  then calcArea + err + 0.01
						else                                                calcArea + err        end 
	from
	(
		select s.area_rm, a.calcArea, b.err
			,( 0.5-ROW_NUMBER() over (partition by s.bl_id, s.fl_id, s.rm_id order by err asc ))*0.01 as threshold_plus
			,(-0.5+ROW_NUMBER() over (partition by s.bl_id, s.fl_id, s.rm_id order by err desc))*0.01 as threshold_minus
			,SUM(err) over (partition by s.bl_id, s.fl_id, s.rm_id) as tot_err
		from afm.wu_survey_pct_staging s
		join afm.rm rm on s.bl_id=rm.bl_id and s.fl_id=rm.fl_id and s.rm_id = rm.rm_id
		cross apply (select rm.area * pct_space * 0.01 as calcArea) a
		cross apply (select ROUND(a.calcArea, 2)-a.calcArea as err) b
	) b

	insert into afm.survey_pct_resplit_Log
	select 'Duplicate Keys', 'Multiple counts of this split key (x'+cast(count(1) as varchar)+')', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from afm.wu_survey_pct_staging
	group by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center
	having count(1) > 1
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log
	select 'FK error', 'Room not found', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from afm.wu_survey_pct_staging s
	where not exists (select 1 from afm.survey_rm r 
						where s.bl_id=r.bl_id and s.fl_id=r.fl_id and s.rm_id=r.rm_id)
	
	insert into afm.survey_pct_resplit_Log
	select 'FK error', 'Department not found or not active', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center,getdate()
	from afm.wu_survey_pct_staging s
	where not exists (select 1 from afm.dp dp where s.dp_id=dp.dp_id and dp.active = 1)
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log
	select 'FK error', 'Employee not found or is inactive', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from afm.wu_survey_pct_staging
	where isnull(emplid,'') > '' and em_id is null
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log
	select 'FK error', 'Recharge center not found', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from afm.wu_survey_pct_staging s
	where not exists (select 1 from afm.wu_recharge_ctr c where s.recharge_center = c.wu_recharge_center)
	and   s.recharge_center is not null
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log
	select 'Service Room', 'Splits cannot be manually assigned to an active service room.', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from afm.wu_survey_pct_staging
	where is_service=1
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log
	select 'Holding Space', 'For Holding space the split% must be 100 on a single split. Actual: '+cast(pct_space as varchar)+'%', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from afm.wu_survey_pct_staging s
	-- EA 3203
	--where s.dp_id in ('000010','003895','003690')
	where s.dp_id in (select ctrl_value from afm.wu_ctrl where ctrl_name = 'HoldingDp')
	and   pct_space <> 100
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log
	select 'Unassignable', 'For Unassignable space the dept and assignee dept must match and the split% must be 100 on a single split. Actual: '+cast(pct_space as varchar)+'%, assignee dept: '+RTRIM(sr.dp_id), s.bl_id, s.fl_id, s.rm_id, s.dp_id, s.emplid, s.recharge_center, getdate()
	from afm.wu_survey_pct_staging s
	join afm.survey_rm sr on s.bl_id=sr.bl_id and s.fl_id=sr.fl_id and s.rm_id=sr.rm_id
	-- EA 3203
	left join afm.wu_ctrl c on c.ctrl_name = 'UnassignableDp' and c.ctrl_value = s.dp_id
	left join afm.wu_ctrl cr on cr.ctrl_name = 'UnassignableDp' and cr.ctrl_value = sr.dp_id
	where (c.ctrl_value is not null or cr.ctrl_value is not null)
	and   (s.dp_id <> sr.dp_id or s.pct_space <> 100)
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center

	insert into afm.survey_pct_resplit_Log 
	select 'Invalid %', 'Space in room must sum to 100%. Actual: '+cast(sum_space as varchar)+'% over '+cast(num_splits as varchar)+' split(s)', bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
	from
	(
		select *
			, SUM(pct_space) over (partition by bl_id, fl_id, rm_id) as sum_space
			, COUNT(1) over (partition by bl_id, fl_id, rm_id) as num_splits
		from afm.wu_survey_pct_staging
	) a
	where sum_space <> 100.00
	order by bl_id, fl_id, rm_id, dp_id, emplid, recharge_center


	
	IF @SurveyType = 0 --PLANNING SURVEY
	BEGIN
		--ensure that effdt is 2+day greater than greatest active effdt of rmpct
		insert into afm.survey_pct_resplit_Log
		select 'Effective Date', 'Effective date effective must be non-null and match for all splits in room. Actual: '+ISNULL(convert(varchar, date_effective, 101),'NULL'), bl_id, fl_id, rm_id, dp_id, emplid, recharge_center, getdate()
		from
		(
			select *
				,max(date_effective) over (partition by bl_id, fl_id, rm_id) as maxDate
				,min(date_effective) over (partition by bl_id, fl_id, rm_id) as minDate
			from afm.wu_survey_pct_staging ss
		) a
		where maxDate is null or maxDate<>minDate
		
		insert into afm.survey_pct_resplit_Log
		select 'Effdt unavailable', 'Next effective date for this room must be at least '+ convert(varchar, DATEADD(day, 2, rp.date_start), 101)+'. Actual: ' + convert(varchar, ss.date_effective, 101), ss.bl_id, ss.fl_id, ss.rm_id, ss.dp_id, ss.emplid, ss.recharge_center, getdate()
		from afm.wu_survey_pct_staging ss
		join
		(
			select bl_id, fl_id, rm_id, MAX(date_start) as date_start
			from afm.rmpct
			where date_end is null
			group by bl_id, fl_id, rm_id
		) rp on ss.bl_id=rp.bl_id and ss.fl_id=rp.fl_id and ss.rm_id=rp.rm_id
		where DATEADD(day, 2, rp.date_start) > ss.date_effective

	END

	exec @StartDetailId=afm.wu_log_write 'This is the room that actually causes an error', 'INFO', @Step, @BatchId
	-------------------------------------------------
	-- This is the room that actually causes an error
	update s
	set esa_status = 'REJECTED (Direct)'
	from afm.wu_survey_pct_staging s
	where exists
	(
		select s.bl_id, s.fl_id, s.rm_id, s.dp_id, s.emplid, s.recharge_center
	intersect
		select l.bl_id, l.fl_id, l.rm_id, l.dp_id, l.emplid, l.recharge_center from afm.survey_pct_resplit_Log l
	)

	exec @StartDetailId=afm.wu_log_write 'These are other splits of the error causing room', 'INFO', @Step, @BatchId
	----------------------------------------------
	-- These are other splits of the error causing room.
	update s
	set esa_status = 'REJECTED (Indirect)'
	from afm.wu_survey_pct_staging s
	where exists
	(
		select s.bl_id, s.fl_id, s.rm_id
	intersect
		select l.bl_id, l.fl_id, l.rm_id from afm.survey_pct_resplit_Log l
	)
	and esa_status is null


	exec @StartDetailId=afm.wu_log_write 'If there are no error, set the esa_status =OK', 'INFO', @Step, @BatchId
	---------------------------------------
	-- If there are no error, set the esa_status ='OK'
	update afm.wu_survey_pct_staging
	set esa_status = 'OK'
	where esa_status is null

	declare @ErrorCount int = (select count(1) from afm.survey_pct_resplit_Log)

	exec @StartDetailId=afm.wu_log_write 'If there are not errors then run the update', 'INFO', @Step, @BatchId
	------------------------------------------------------
	-- If there are not errors then run the update.
	IF @TryUpdate = 1 and @ErrorCount=0
	BEGIN
		declare @DeleteList table (survey_pct_id int)
		insert into @DeleteList(survey_pct_id)
		select survey_pct_id
		from afm.survey_pct sp
		where exists
		(
			select 1
			from afm.wu_survey_pct_staging s
			where sp.bl_id = s.bl_id and sp.fl_id=s.fl_id and sp.rm_id = s.rm_id
			and s.esa_status='OK'
		)

		exec @StartDetailId=afm.wu_log_write 'delete from afm.survey_benefit_pct where benefit_survey_pct_id in (select survey_pct_id from @DeleteList)', 'INFO', @Step, @BatchId
		--delete from afm.survey_benefit_pct where benefit_survey_pct_id in (select survey_pct_id from @DeleteList)
		delete from afm.survey_rmuse where survey_pct_id in (select survey_pct_id from @DeleteList)
		delete from afm.survey_emloc where survey_pct_id in (select survey_pct_id from @DeleteList)
		delete from afm.survey_acct  where survey_pct_id in (select survey_pct_id from @DeleteList)
		delete from afm.survey_pct where survey_pct_id in (select survey_pct_id from @DeleteList)

			exec @StartDetailId=afm.wu_log_write 'insert into survey_pct', 'INFO', @Step, @BatchId

		insert into afm.survey_pct(bl_id, fl_id, rm_id, dp_id, dv_id, em_id, recharge_center, rm_cat, rm_type, survey_proj_id, pct_space, area_rm, date_effective, pct_id, survey_comments)
		select	 bl_id
				,fl_id
				,rm_id
				,dp_id
				,dp_id as dv_id
				,em_id
				,recharge_center
				,rm_cat
				,rm_type
				,survey_proj_id
				,pct_space
				,area_rm
				,date_effective
				,pct_id
				,survey_comments
		from afm.wu_survey_pct_staging
		where esa_status='OK'		

		
			exec @StartDetailId=afm.wu_log_write 'Update the survey_pct_ids from the rows that were just added', 'INFO', @Step, @BatchId
		---------------------------------------
		-- Update the survey_pct_id's from the rows that were just added.
		update ss
		set ss.survey_pct_id  = sp.survey_pct_id		
		from afm.wu_survey_pct_staging ss
		left join afm.survey_pct sp on exists
			(
				select ss.bl_id, ss.fl_id, ss.rm_id, ss.dp_id, ss.em_id, ss.recharge_center
			intersect
				select sp.bl_id, sp.fl_id, sp.rm_id, sp.dp_id, sp.em_id, sp.recharge_center
			)

exec @StartDetailId=afm.wu_log_write 'Always set the status of the newly split rooms to ''Available''', 'INFO', @Step, @BatchId
		------------------------------------------------------------
		-- Always set the status of the newly split rooms to 'Available'
       	update sp
			set sp.pct_id       = ss.pct_id,
				sp.survey_state = 'O',
				sp.[status]     = 'Available'
		  from afm.survey_pct sp
		join afm.wu_survey_pct_staging ss on sp.survey_pct_id = ss.survey_pct_id
		
exec @StartDetailId=afm.wu_log_write 'Planning Survey', 'INFO', @Step, @BatchId
		IF @SurveyType = 0 --PLANNING SURVEY
		BEGIN
			update r
			set date_end = dateadd(day, -1, rm.date_effective)
			from afm.rmpct r
			join
			(
				select bl_id, fl_id, rm_id, max(date_effective) as date_effective
				from afm.wu_survey_pct_staging
				where esa_status = 'OK'
				group by bl_id, fl_id, rm_id
			) rm on r.bl_id=rm.bl_id and r.fl_id=rm.fl_id and r.rm_id=rm.rm_id
			where r.date_end is null
			--and dateadd(day, 2, r.date_start) <= rm.date_effective

			exec @StartDetailId=afm.wu_log_write 'Insert into rmpct', 'INFO', @Step, @BatchId

			insert into afm.rmpct(bl_id,fl_id,rm_id,dp_id,dv_id,pi_em_id,recharge_center,date_start,area_rm,pct_space,rm_cat,rm_type)
			select bl_id
				 , fl_id
				 , rm_id
				 , dp_id
				 , dp_id as dv_id
				 , em_id as pi_em_id
				 , recharge_center
				 , date_effective as date_start
				 , area_rm
				 , pct_space
				 , rm_cat
				 , rm_type
			from afm.wu_survey_pct_staging
			where esa_status = 'OK'

			exec @StartDetailId=afm.wu_log_write 'Update pct_id', 'INFO', @Step, @BatchId
			update ss
			set ss.pct_id  = rp.pct_id
			from afm.wu_survey_pct_staging ss
			left join afm.rmpct rp on exists
				(
					select ss.bl_id, ss.fl_id, ss.rm_id, ss.dp_id, ss.em_id   , ss.recharge_center
				intersect
					select rp.bl_id, rp.fl_id, rp.rm_id, rp.dp_id, rp.pi_em_id, rp.recharge_center
				)
		

		END
		exec @StartDetailId=afm.wu_log_write 'If the update runs then archive this set of splits and truncate the wu_pct_staging table', 'INFO', @Step, @BatchId
		------------------------------------------------------------------
		--If the update runs then archive this set of splits and truncate the wu_pct_staging table.
		insert into afm.hwu_survey_pct_staging
		select getdate(), ps.*
			from afm.wu_survey_pct_staging ps
		
		truncate table afm.wu_survey_pct_staging

	END

	IF @SendEmail=1 and @ErrorCount>0
	BEGIN
		declare  @system varchar(10) = (select top (1) ctrl_value from afm.wu_ctrl where ctrl_name = 'System')
				,@Message_Date varchar(23) = convert(varchar(23),getdate(),121)
				,@Subject varchar(100) = 'WU Archibus Space Survey Bulk Import Failed'
				,@Recipents varchar(4000) = (select top (1) ctrl_value from afm.wu_ctrl where ctrl_name = 'CleanupReptError')


		--set @Recipents = @Recipents+';emily.asbury@wustl.edu'
		--set @Recipents = 'emily.asbury@wustl.edu'

		declare @MessageBody nvarchar(max) =
			'============================================================================================ <br>'+
			'<H2> '+@System+' WU Archibus Space Survey Bulk Import Report - Run on ' + @Message_Date + '</H2>'+
			'============================================================================================ <br>'

		declare @TableHTML nvarchar(max), @Header nvarchar(max), @Rows nvarchar(max)
		select @Header = 'bl_id,fl_id,rm_id,dp_id,emplid,recharge_center,Error Type,Description'
			 , @Rows = (select	 td = RTRIM(bl_id)
								,td = RTRIM(fl_id)
								,td = RTRIM(rm_id)
								,td = RTRIM(dp_id)
								,td = RTRIM(ISNULL(emplid,''))
								,td = RTRIM(ISNULL(recharge_center,''))
								,td = ISNULL(error_type,'')
								,td = ISNULL(error_desc, '')									
						from afm.survey_pct_resplit_Log
						order by log_id
						for XML RAW('tr'), ELEMENTS)
			 , @TableHTML = 
				N'<H3><font color="#990012" font-family="Georgia">' + 
				--N'Survey Staging Errors (x' + cast(@ErrorCount as varchar)+')' + 
				N'</font></H3><table border="1">' +
				N'<tr style="font-size: 14px;font-weight: normal;background: #15317E;font-family: Georgia; color: white"><th>' +
				REPLACE(@Header,',','</th><th>') +
				N'</th></tr>' +
				@Rows +
				N'</table>'

		set @MessageBody = @MessageBody + @TableHTML

		EXEC msdb.dbo.sp_send_dbmail @recipients= @Recipents,
									@subject = @Subject,
									@body = @MessageBody,
									@body_format = 'HTML' 	
	END


	exec afm.wu_log_close @BatchId

END
