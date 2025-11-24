$strName = $env:username
$csvfile ="C:\Users\$strName\Documents\em_dp_rst_bk20240605.csv"
$sqlserver = "managespacedb.wustl.edu"
$database = "WusmArchibus"
$table = "em_dp"
#$query = "delete from afm.survey_rmuse"
$csvdelimiter = ","
$firstrowcolumnnames = "true"
$schema = "afm"
#Invoke-DbaQuery -SqlInstance $sqlserver -Database $database -Query $query
#sleep 5
#$query = "set identity_insert [afm].[survey_rmuse] on"
#Invoke-DbaQuery -SqlInstance $sqlserver -Database $database -Query $query
#sleep 5
Set-DbatoolsInsecureConnection -SessionOnly
Import-DbaCsv -path $csvfile -SqlInstance $sqlserver -Database $database -Schema $schema -Table $table -Delimiter $csvdelimiter -AutoCreateTable
sleep 5
#$query = "set identity_insert [afm].[survey_rmuse] off"
#Invoke-DbaQuery -SqlInstance $sqlserver -Database $database -Query $query