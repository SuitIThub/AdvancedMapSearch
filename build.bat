@echo off
echo Building Advanced Map Search Plugin...
dotnet build AdvancedMapSearch.sln -c Release
if %ERRORLEVEL% EQU 0 (
    echo.
    echo Build successful!
    echo DLL location: bin\Release\AdvancedMapSearchPlugin.dll
    echo.
    echo Copy this DLL to: [Your HS2 Install]\BepInEx\plugins\
) else (
    echo.
    echo Build failed! Check the error messages above.
)
pause

