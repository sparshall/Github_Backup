USE [WusmArchibus]
GO

-- Scott Parshall
-- date updated 02/18/2025
-- drop and create Synonym's
--****************************************/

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

--7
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


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_phonenumber]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_phonenumber] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[phonenumber]
GO
WAITFOR DELAY '00:00:02'


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_organization]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_organization] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[organization]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_workers]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_workers] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[Workers]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_name]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_name] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[name]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentprofile]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_employmentprofile] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[employmentprofile]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentposition]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_employmentposition] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[employmentposition]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_email]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_email] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[email]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_contact]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_contact] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[contact]
GO
WAITFOR DELAY '00:00:02'