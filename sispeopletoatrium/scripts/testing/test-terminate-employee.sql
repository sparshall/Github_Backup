
set nocount on 

declare @wupeopleid int = 1313158 -- employee for our test
declare @emplid int = ( select atmp_emplid from atrmt_people where atmp_wupid = @wupeopleid )

declare @orig_fname varchar(50) = 'Seth'
declare @orig_mname varchar(50) = 'Michael'
declare @orig_lname varchar(50) = 'Davis'
declare @orig_campus varchar(50) = 'Danforth'
declare @orig_paygroup varchar(50) = 'Biweekly'

-- reset everyone
update [atrmt_people] set atmp_last_load_dt = atmp_last_data_chg_dt

-- reset test case (as needed)
-- update [Integrations].[dbo].[PersonName] set FirstName = @orig_fname, MiddleName = @orig_mname, LastName = @orig_lname where EmployeeId  = @emplid
-- update [Integrations].[dbo].PersonEmploymentProfile set Status = 'Active', Campus = @orig_campus where EmployeeId  = @emplid
-- update [Integrations].[dbo].[PersonEmploymentPosition] set PayGroup = @orig_paygroup where EmployeeId  = @emplid
-- delete from atrmt_people where atmp_wupid = @wupeopleid 

-- choose your test case!
-- #1 first name change
-- update [Integrations].[dbo].[PersonName] set FirstName = 'fXyzzy' where EmployeeId  = @emplid

-- #2 middle name change
-- update [Integrations].[dbo].[PersonName] set MiddleName = 'mXyzzy' where EmployeeId  = @emplid

-- #3 last name change
-- update [Integrations].[dbo].[PersonName] set LastName = 'lXyzzy' where EmployeeId  = @emplid

-- #4 campus name
-- update [Integrations].[dbo].PersonEmploymentProfile set Campus = 'Med School' where EmployeeId  = @emplid

-- #5 paygroup to monthly
-- update [Integrations].[dbo].[PersonEmploymentPosition] set PayGroup = 'Monthly' where EmployeeId  = @emplid

-- #6 Active to On Leave
--update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'On Leave' where EmployeeId  = @emplid

-- #7 On Leave back to Active
-- update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'Active' where EmployeeId  = @emplid

-- #8 Active to Terminated
-- update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'Terminated' where EmployeeId  = @emplid

-- #9 Terminated back to Active
-- update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'Active' where EmployeeId  = @emplid

-- #10 Active to Retired
-- update [Integrations].[dbo].[PersonEmploymentProfile] set Status = 'Retired' where EmployeeId  = @emplid

-- #11 Retired to Part-Time????


-- execute proc
EXEC [dbo].[atrmp_load_people] @keyword = N'updatedata'

-- show results
select * from atrmt_people where atmp_wupid = @wupeopleid
--select * from [Integrations].[dbo].[PersonName] where EmployeeId  = @emplid
-- select * from [Integrations].[dbo].[PersonEmploymentProfile] where EmployeeId  = @emplid


--select status,count(*) from [Integrations].[dbo].[PersonEmploymentProfile] group by status
--select WorkerPimaryPositionCount,count(*) from [Integrations].[dbo].[PersonEmploymentProfile] group by WorkerPimaryPosition
