@echo off
rem Run through `runas /trustlevel:0x20000` so Wv2Host starts without admin rights.
set WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS=--remote-debugging-port=9224
set WEBVIEW2_USER_DATA_FOLDER=%TEMP%\wv2-basic
start "" "%~dp0..\out\Wv2Host.exe"
