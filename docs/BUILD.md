# Build guide

## Requirements
- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or newer

## Run in development
```
dotnet run
```

## Build
```
dotnet build -c Release
```

## Publish single-file exe
```
dotnet publish -c Release -o publish
```
The result is `publish/FPS BOOST STU.exe` (self-contained, no .NET install needed).

## Regenerate screenshots
```
powershell -ExecutionPolicy Bypass -File tools\take-screenshots.ps1
```
