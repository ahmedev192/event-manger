@echo off
setlocal

rem Start both apps (Portal + Master API) in the background.
rem Repo root = folder containing this .bat (portable when you copy the project).

cd /d "%~dp0"
set "ROOT=%CD%"
set "MASTER_DIR=%ROOT%\EventMaster-Service\EventMasterService"
set "PORTAL_DIR=%ROOT%\EventManagement\Event"
set "MASTER_SLN=%ROOT%\EventMaster-Service\EventMasterService\EventMasterService.sln"
set "PORTAL_SLN=%ROOT%\EventManagement\Event\Event.sln"
set "EVENTPORTAL_CSPROJ=%ROOT%\EventManagement\EventPortal\EventPortal.csproj"

rem Always rebuild before running.
call "%~dp0stop-eveny-services.bat"

echo Building EventMaster-Service (Release)...
dotnet restore "%MASTER_SLN%"
dotnet build "%MASTER_SLN%" -c Release

echo Building EventManagement Portal (Release)...
dotnet restore "%PORTAL_SLN%"
dotnet build "%PORTAL_SLN%" -c Release

rem Extra safety: build EventPortal project directly as well.
echo Building EventPortal project (Release)...
dotnet build "%EVENTPORTAL_CSPROJ%" -c Release

echo Starting EventMaster-Service (https://localhost:44304)...
pushd "%MASTER_DIR%"
start "" /B cmd /c "dotnet run --no-build -c Release --urls https://localhost:44304"
popd

echo Starting EventManagement Portal (http://127.0.0.1:5101)...
pushd "%PORTAL_DIR%"
start "" /B cmd /c "dotnet run --no-build -c Release --urls http://127.0.0.1:5101"
popd

echo Waiting for ports to open...
set "MASTER_UP="
set "PORTAL_UP="

for /L %%i in (1,1,30) do (
  if not defined MASTER_UP (
    netstat -ano | findstr ":44304" | findstr "LISTENING" >nul && set "MASTER_UP=1"
  )
  if not defined PORTAL_UP (
    netstat -ano | findstr ":5101" | findstr "LISTENING" >nul && set "PORTAL_UP=1"
  )
  if defined MASTER_UP if defined PORTAL_UP goto :ready
  timeout /t 1 /nobreak >nul
)

:ready
echo.
echo Done.
echo Master API : https://localhost:44304
echo Portal     : http://127.0.0.1:5101
echo.
echo Tip: if you changed UI files and still see old content, do a hard refresh (Ctrl+F5).

endlocal

