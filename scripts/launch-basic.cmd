@echo off
rem Run through `runas /trustlevel:0x20000` so Wv2Host starts without admin rights.
set WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS=--remote-debugging-port=9224
set WEBVIEW2_USER_DATA_FOLDER=C:\wv2reports\udf-a2
set WV2_REPORT_DIR=C:\wv2reports\a2
start "" "%~dp0..\out\Wv2Host.exe"
