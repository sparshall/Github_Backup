USE [WusmArchibus]
GO

--1
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_workers]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_workers]
GO
WAITFOR DELAY '00:00:02'

--2
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_phonenumber]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_phonenumber]
GO
WAITFOR DELAY '00:00:02'


--3
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_organization]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_organization]
GO
WAITFOR DELAY '00:00:02'

--4
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_name]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_name]
GO
WAITFOR DELAY '00:00:02'

--5
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentprofile]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_employmentprofile]
GO
WAITFOR DELAY '00:00:02'

--6
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentposition]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_employmentposition]
GO
WAITFOR DELAY '00:00:02'

--7
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_email]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_email]
GO
WAITFOR DELAY '00:00:02'

--8
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_contact]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_contact]
GO
WAITFOR DELAY '00:00:02'

-- create worker synonyms
--1
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_phonenumber]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_phonenumber] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[phonenumber]
GO
WAITFOR DELAY '00:00:02'

--2
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_organization]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_organization] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[organization]
GO
WAITFOR DELAY '00:00:02'

--3
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_workers]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_workers] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[Workers]
GO
WAITFOR DELAY '00:00:02'

--4
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_name]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_name] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[name]
GO
WAITFOR DELAY '00:00:02'

--5
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentprofile]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_employmentprofile] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[employmentprofile]
GO
WAITFOR DELAY '00:00:02'

--6
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentposition]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_employmentposition] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[employmentposition]
GO
WAITFOR DELAY '00:00:02'

--7
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_email]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_email] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[email]
GO
WAITFOR DELAY '00:00:02'

--8
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_contact]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_contact] FOR [wdhrstutoarchperslDestination_Prod].[eamworker].[contact]
GO
WAITFOR DELAY '00:00:02'