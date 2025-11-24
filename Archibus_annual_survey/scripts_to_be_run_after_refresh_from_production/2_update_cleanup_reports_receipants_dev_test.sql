--select * from afm.wu_ctrl
/**********************************************************
Scott Parshall
5/20/2025

Update recipants list for clean up report and clean up error report

**********************************************************/

use WusmArchibus
update afm.wu_ctrl set ctrl_value = 'heric@wustl.edu; s.grantham@wustl.edu; p.scott@wustl.edu;' where ctrl_id = 1

update afm.wu_ctrl set ctrl_value ='heric@wustl.edu; s.grantham@wustl.edu; p.scott@wustl.edu;' where ctrl_id = 3

use WusmArchibus_dev
update afm.wu_ctrl set ctrl_value = 'heric@wustl.edu; s.grantham@wustl.edu; p.scott@wustl.edu;' where ctrl_id = 1

update afm.wu_ctrl set ctrl_value ='heric@wustl.edu; s.grantham@wustl.edu; p.scott@wustl.edu;' where ctrl_id = 3