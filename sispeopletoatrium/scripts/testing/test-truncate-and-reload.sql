set nocount on
truncate table atrmt_people
DECLARE	@return_value int
declare @totalcount int
declare @count int

EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @totalcount = count(*) from atrmt_people
if @totalcount < 10000 print 'FAILED: did not load enough people' else print 'SUCCESS: loaded enough'

select @count = count(*) from atrmt_people where atmp_atrium_flag <> 'New'
if @count > 0 print 'FAILED: expected all NEW on first run' else print 'SUCCESS: all are New'

EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @count = count(*) from atrmt_people where atmp_atrium_flag <> 'New'
if @count > 0 print 'FAILED: expected all NEW on second run without change' else print 'SUCCESS: all are still new'

update atrmt_people set atmp_fname = 'XYZZY' where atmp_load_flag <> 'Historic data'
EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
select @count = count(*) from atrmt_people where atmp_atrium_flag <> 'Change' and atmp_load_flag <> 'Historic data'
if @count > 0 print 'FAILED: expected all Change with first name changed' else print 'SUCCESS: all are changed'

-- select * from atrmt_people where atmp_atrium_flag <> 'Change'
-- select * from atrmt_people where atmp_load_flag <> 'Historic data'



