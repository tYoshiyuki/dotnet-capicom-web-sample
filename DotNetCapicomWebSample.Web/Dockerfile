# escape=`
FROM mcr.microsoft.com/dotnet/framework/sdk:4.8-windowsservercore-ltsc2022 AS build

SHELL ["powershell", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

WORKDIR /src
COPY DotNetCapicomWebSample.Web/ ./DotNetCapicomWebSample.Web/
COPY DotNetCapicomWebSample.Web/container-assets/capicom.dll C:/Windows/SysWOW64/capicom.dll
RUN regsvr32 /s C:\Windows\SysWOW64\capicom.dll
RUN nuget restore .\DotNetCapicomWebSample.Web\DotNetCapicomWebSample.Web.csproj
RUN msbuild .\DotNetCapicomWebSample.Web\DotNetCapicomWebSample.Web.csproj /p:Configuration=Release /p:Platform=x86
RUN New-Item -ItemType Directory -Path C:\out | Out-Null; `
    Copy-Item C:\src\DotNetCapicomWebSample.Web\bin -Destination C:\out\bin -Recurse; `
    Copy-Item C:\src\DotNetCapicomWebSample.Web\Global.asax -Destination C:\out\Global.asax; `
    Copy-Item C:\src\DotNetCapicomWebSample.Web\Web.config -Destination C:\out\Web.config; `
    Copy-Item C:\src\DotNetCapicomWebSample.Web\index.html -Destination C:\out\index.html

FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2022

SHELL ["powershell", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

RUN & $env:SystemRoot\System32\inetsrv\appcmd.exe set apppool "DefaultAppPool" /enable32BitAppOnWin64:true

COPY DotNetCapicomWebSample.Web/container-assets/capicom.dll C:/Windows/SysWOW64/capicom.dll
RUN regsvr32 /s C:\Windows\SysWOW64\capicom.dll

WORKDIR /inetpub/wwwroot
COPY --from=build C:/out/ ./

EXPOSE 80
