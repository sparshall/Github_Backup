--select * into dbo.WorkingSet_EMP2 from Workingset
select top 100 * from workingset where validationstatus = 'Partial' and validationmessage like '%tag 4%'
select top 100 * from workingset where atmp_hasmanybadges = 'N'


select * from workingset 
where atmp_wupid = '1353729164'

select * from workingaudit order by 1 desc


select count(*) from workingset

select (select count(*) from WorkingSet ) as Total,
	(select count(*) from workingset where validationstatus = 'Ready') as IsReady,
	(select count(*) from workingset where validationstatus = 'Invalid') as IsInvalid,
	(select count(*) from workingset where validationstatus = 'Partial') as IsPartial,
	(select count(*) from workingset where validationstatus = 'Failed') as IsFailed,
	(select count(*) from workingset where validationstatus = 'Processed') as IsProcessed

