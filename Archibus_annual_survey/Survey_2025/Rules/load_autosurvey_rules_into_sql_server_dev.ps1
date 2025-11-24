$strName = $env:username
$csvfile ="C:\Users\$strName\Documents\Archibus\FY2025_Annual_Survey_Autopopulate_and_Autosurvey_Rules-FINAL_5_8_25.csv"
$sqlserver = "managespacedb-Test.wustl.edu"
$database = "WusmArchibus_dev"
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
Write-Host "Autosurvey load complete"