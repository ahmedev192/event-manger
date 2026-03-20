@echo off
setlocal

rem Stop services by killing anything listening on the known ports.

echo Stopping ports: 44304 (Master API) and 5101 (Portal)...

powershell -NoProfile -Command ^
  "$ports=@(44304,5101); foreach($p in $ports){ $pids=Get-NetTCPConnection -State Listen -LocalPort $p -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess -Unique; foreach($id in $pids){ if($id){ Stop-Process -Id $id -Force -ErrorAction SilentlyContinue } } }; Write-Host 'Done.'"

endlocal

