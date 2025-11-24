USE [BadgeMasterDB]
GO
-- 506586/1353693693
update BadgeMaster set UNCPictureFileName = null, CloudCardDownloadDt = NULL where identno = 281261
select identno,cardid, lastname, FirstName, CloudCardDownloadDt, UNCPictureFileName from BadgeMaster where lastname = 'Kovachevich' and FirstName = 'Jody'

DECLARE @RC int
DECLARE @WuPeopleId varchar(12) = '1353693693'
DECLARE @UNCPictureFilename varchar(255) = '\\files.wustl.edu\Shares\CARD\BADGEMASTER\TEST\qw\wubadge\SR12004\YZPZDGNN.jpg'
EXECUTE @RC = [dbo].[bgp_badgemaster_cloudcard_update] @WuPeopleId,@UNCPictureFilename
GO
select identno,cardid, lastname, FirstName, CloudCardDownloadDt, UNCPictureFileName from BadgeMaster where lastname = 'Kovachevich' and FirstName = 'Jody'
GO


