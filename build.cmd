@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /lib:"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll /resource:AGREEMENT.txt,AGREEMENT.txt /resource:safelymodule.md,safelymodule.md /r:System.Web.Extensions.dll /target:winexe /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /out:LoliTool.exe src\*.cs




