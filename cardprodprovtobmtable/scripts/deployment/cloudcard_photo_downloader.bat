@echo off
rem cloudcard_photo_downloader.bat
rem 
rem This script executes the cloudcard-photo-downloader jar to download approved pictures from CloudCard for ID cards
rem 
rem Documentation exists at:  https://github.com/online-photo-submission/cloudcard-photo-downloader
rem 

setlocal
set DOWNLOADERPATH=%SIS_BAT%\CloudCard
set CORRETTOJAVA8PATH=C:\Program Files\Amazon Corretto\jre8\bin
set PHOTODIRECTORY=%SIS_SERVER%\Pictures\QW\WUBADGE

rem Get the current year
for /f "tokens=2-4 delims=. " %%i in ('date/t') do set mmddyyyy=%%i%%j%%k
set Year=%mmddyyyy:~6,4%

rem make sure there is a folder for the current year and create it if it doesn't exist
if not exist %PHOTODIRECTORY%\%Year% mkdir %PHOTODIRECTORY%\%Year%

rem as long as there is a folder for the current year, execute the downloader
if exist %PHOTODIRECTORY%\%Year% (
  pushd %DOWNLOADERPATH%
 "%CORRETTOJAVA8PATH%\java" -Ddownloader.photoDirectories=%PHOTODIRECTORY%\%Year% -jar cloudcard-photo-downloader.jar 
) else (
  echo Error - Destination Directory %PHOTODIRECTORY%\%Year% is not available
  exit 999
)

endlocal