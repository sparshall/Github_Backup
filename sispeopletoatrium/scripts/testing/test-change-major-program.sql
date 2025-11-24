set nocount on

declare @wupeopleid int = 1353601133 -- a student for this test

-- reset everyone
update [atrmt_people] set atmp_last_load_dt = atmp_last_data_chg_dt

-- reset test case (as needed)
--update at_major_program set mp_status = 1 where mp_id_id_no = ( select atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid )
--delete from atrmt_people where atmp_wupid = @wupeopleid 

-- choose your test case!

-- #1: Active to LOA 
-- update at_major_program set mp_status = 3 where mp_id_id_no = ( select atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid )

-- #2 Return from LOA
--update at_major_program set mp_status = 1 where mp_id_id_no = ( select atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid )

-- #3: No longer current, start grace period
-- update at_major_program set mp_status = 2 where mp_id_id_no = ( select atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid )

-- #4: almost end grace period (no change expected)
--update atrmt_people set atmp_grace_start_dt = DATEADD(day,-365,GETDATE()) where atmp_wupid = @wupeopleid 

-- #5: end grace period (status to inactive)
--update atrmt_people set atmp_grace_start_dt = DATEADD(day,-366,GETDATE()) where atmp_wupid = @wupeopleid 

-- #6 Return to university
--update at_major_program set mp_status = 1 where mp_id_id_no = ( select atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid )

-- #7 update badgemaster lost card count
--update badgemaster set LostCardCode = LostCardCode + 1 where studentid = ( select atmp_sisid from atrmt_people where atmp_wupid = @wupeopleid )

EXEC [dbo].[atrmp_load_people] @keyword = N'updatedata'
select * from atrmt_people where atmp_wupid = @wupeopleid

