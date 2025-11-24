
select * from [afm].[wu_wd_function_to_rmuse_xlat]
  update [afm].[wu_wd_function_to_rmuse_xlat] set rm_use = 89
  where wd_function_code = 'FN00019'

  insert into [afm].[wu_wd_function_to_rmuse_xlat] ([wd_function_code]
      ,[wd_function_name]
      ,[wd_function]
      ,[rm_use]
      ,[rm_use_med]
      ,[include_sw])
	  values --('FN00019', 'Research Administration', 'FN00019 Research Administration', 89, NULL, 1)
			('FN00032', 'Dedicated Research Staff Administration','FN00032 Dedicated Research Staff Administration', 90, NULL, 1)