use WusmArchibus


  update [afm].[afm_activity_params] set param_value = 'https://osisreporting-test.wustl.edu/' where param_id = 'Osis_Sync_Host'
  update [afm].[afm_activity_params] set param_value = '64737d4d5a8bff87560ac35b5c4d7004f3ecfa1c' where param_id = 'Osis_Sync_Token'
  
  --select * from [afm].[afm_activity_params]