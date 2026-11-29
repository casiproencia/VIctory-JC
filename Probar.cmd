@echo off
setlocal EnableExtensions DisableDelayedExpansion
title VIctory-JC - Prueba de arranque
pushd "%~dp0" || exit /b 1
if not exist "%~dp0victory.exe" goto :missing
"%~dp0Preparar-Tablas.exe"
if errorlevel 1 goto :failed
if not defined VICTORY_GAME_DIR set "VICTORY_GAME_DIR=D:\GTA VI v1.0.2.1"
if not defined VICTORY_CACHE_DIR set "VICTORY_CACHE_DIR=C:\VIctory-JC-Cache"
if not defined VICTORY_DATA_DIR set "VICTORY_DATA_DIR=%~dp0Data"
if not defined VICTORY_JC_BENCHMARK_DIR set "VICTORY_JC_BENCHMARK_DIR=%~dp0Logs"
set "VICTORY_PANEL=0"
set "VICTORY_JC_AVX2_REFRESH=0"
set "VICTORY_LOG=info"
call "%~dp0Play-4GB-VRAM.cmd"
set "jc_result=%errorlevel%"
popd
exit /b %jc_result%

:missing
echo Falta victory.exe. Descomprime el paquete completo antes de abrir Probar.cmd.
:failed
pause
popd
exit /b 1
