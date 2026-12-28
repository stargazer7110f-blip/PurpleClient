# PurpleClient

Purple-themed Windows Forms UI prototype for Windows 10/11 (.NET 8).

## Build
Install the .NET 8 SDK on Windows, then run:

```powershell
dotnet publish PurpleClient.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The executable is written to `bin/Release/net8.0-windows/win-x64/publish/PurpleClient.exe`.

## Important
This repository contains a **UI prototype only**. ESP, item ESP, movement toggles and teleport are visual settings and are not connected to Secret Neighbor or any game process. No game memory access, injection, anti-cheat bypass or gameplay automation is included. Settings are saved in `%LOCALAPPDATA%\PurpleClient\settings.json`.
