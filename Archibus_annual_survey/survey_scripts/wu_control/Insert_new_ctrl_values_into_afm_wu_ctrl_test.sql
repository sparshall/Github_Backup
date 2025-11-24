USE [WUSMArchibus]
GO
  --Begin Transaction
  --delete from afm.wu_ctrl where ctrl_id in (26,27,28,34,35,36,37)
  --commit

   Begin Transaction
  INSERT INTO [afm].[wu_ctrl]
           ([ctrl_name]
           ,[ctrl_descr]
           ,[ctrl_value])
     VALUES
           ('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','WUSM0001')
           ,('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','WUSM0002')
		   ,('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','WUSM0003')
         ,('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','UHSP1000')
		   ,('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','CID10000')
		    ,('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','SLCH1000')
		   ,('HoldingDp','A dp value designated as holding.  These are treated differently in autosurvey and audits','BJH10000')
		   commit

		    select * from afm.wu_ctrl
GO