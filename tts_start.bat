@echo off
title TTS START - SS14 UU
echo ==========================================
echo   SS14 UU - TTS server start (Silero v5)
echo ==========================================
echo.

echo [1/4] Checking Docker...
docker info >nul 2>&1
if %errorlevel%==0 goto docker_ok

echo Docker is not running - starting Docker Desktop...
start "" "C:\Users\user\AppData\Local\Programs\DockerDesktop\Docker Desktop.exe"

echo Waiting for Docker engine to start...
set /a tries=0
:wait_docker
set /a tries+=1
docker info >nul 2>&1
if %errorlevel%==0 goto docker_ok
if %tries% GEQ 90 (
    echo ERROR: Docker did not start in time. Open Docker Desktop manually and run again.
    pause
    exit /b 1
)
timeout /t 2 /nobreak >nul
goto wait_docker

:docker_ok
echo [2/4] Docker engine is up.

echo [3/4] Looking for container "ss14tts"...
docker inspect ss14tts >nul 2>&1
if %errorlevel%==0 goto container_ok

echo Container not found - creating it from image uu-tts:v5...
docker image inspect uu-tts:v5 >nul 2>&1
if not %errorlevel%==0 (
    echo ERROR: image uu-tts:v5 not found. Build it first:
    echo    docker build -t uu-tts:v5 Tools\tts-v5
    pause
    exit /b 1
)
docker run -d --name ss14tts --restart unless-stopped -p 5000:5000 -e apitoken=test uu-tts:v5
if not %errorlevel%==0 (
    echo ERROR: failed to create container.
    pause
    exit /b 1
)
goto wait_ready

:container_ok
docker start ss14tts

:wait_ready
echo [4/4] Waiting for TTS to boot (model load takes ~20-40s)...
set /a tries=0
:wait_health
set /a tries+=1
powershell -NoProfile -Command "try { $r = Invoke-WebRequest -Uri 'http://127.0.0.1:5000/health' -UseBasicParsing -TimeoutSec 3; if ($r.StatusCode -eq 200) { exit 0 } } catch { }; exit 1" >nul 2>&1
if %errorlevel%==0 (
    echo TTS health: OK
    goto done
)
if %tries% GEQ 60 (
    echo TTS health: NOT READY. Check logs: docker logs ss14tts
    pause
    exit /b 1
)
timeout /t 2 /nobreak >nul
goto wait_health

:done
echo.
echo TTS is ready on http://127.0.0.1:5000
pause
