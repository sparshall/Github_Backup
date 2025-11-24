$strName = $env:username
$csvfile ="C:\Users\$strName\Documents\FY24_Autosurvery_Autopopulate_Rules_Final.csv"
$sqlserver = "managespacedb-Test.wustl.edu"
$database = "WusmArchibus"
$table = "wu_survey_autosurvey_ctrl"
$query = "delete from afm.wu_survey_autosurvey_ctrl"
$csvdelimiter = ","
$firstrowcolumnnames = "true"
$schema = "afm"
Invoke-DbaQuery -SqlInstance $sqlserver -Database $database -Query $query
sleep 5
Set-DbatoolsInsecureConnection -SessionOnly
Import-DbaCsv -path $csvfile -SqlInstance $sqlserver -Database $database -Schema $schema -Table $table -Delimiter $csvdelimiter -AutoCreateTable
sleep 5
$query = "exec afm.update_nulls_in_wu_survey_autosurvey_ctrl"
Invoke-DbaQuery -SqlInstance $sqlserver -Database $database -Query $query
