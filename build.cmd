@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /resource:AGREEMENT.txt,AGREEMENT.txt /resource:safelymodule.md,safelymodule.md /r:System.Web.Extensions.dll /target:winexe /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /out:LoliTool.exe src\*.cs





