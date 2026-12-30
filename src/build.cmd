@echo off
rem Build the app into ..\build\files (needs only the C# compiler in Windows and the WebView2 package from nuget.org)
cd /d "%~dp0"
set W=%USERPROFILE%\.nuget\packages\microsoft.web.webview2\1.0.4370.26
set O=..\build\files
if not exist %O%\web mkdir %O%\web
copy /y "%W%\lib\net462\Microsoft.Web.WebView2.Core.dll" %O% >nul
copy /y "%W%\lib\net462\Microsoft.Web.WebView2.WinForms.dll" %O% >nul
copy /y "%W%\runtimes\win-x64\native\WebView2Loader.dll" %O% >nul
copy /y "%W%\LICENSE.txt" %O%\WebView2-LICENSE.txt >nul
copy /b /y ..\app.html %O%\web\app.html /b >nul
copy /y readme.txt %O%\readme.txt >nul
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /platform:x64 /codepage:65001 /win32icon:app.ico /out:%O%\MuriyariKeisanki.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:%O%\Microsoft.Web.WebView2.Core.dll /r:%O%\Microsoft.Web.WebView2.WinForms.dll app.cs
