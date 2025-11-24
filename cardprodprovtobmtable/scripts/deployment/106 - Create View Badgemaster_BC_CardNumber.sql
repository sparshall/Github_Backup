USE [BadgeMasterDB]
GO
/*	Script to create [bgt_idt_workday_worker_core_stage]

	*** Validate data types against ida registry

	History
	2024-01-11	svf	Created
*/

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


Create view [dbo].[Badgemaster_BC_CardNumber]
(
IdentNo,
CardId,
UsingBMID
)
as
select IdentNo, CardId, UsingBMID
from Badgemaster
where (CardType like 'C%' or CardType = 'G')
and   BMObsolete = 'N'
and   UsingBMID = 'N'
union
select IdentNo, BadgemasterID, UsingBMID
from Badgemaster
where (CardType like 'C%' or CardType = 'G')
and   BMObsolete = 'N'
and   UsingBMID = 'Y'
GO

