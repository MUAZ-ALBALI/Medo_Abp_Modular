@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"

echo ============================================
echo  .NET Solution Cleanup ^& Build
echo  Folder: %CD%
echo ============================================
echo.

REM ---- Locate solution file (.sln or .slnx) ----
set "SLN="
for %%f in (*.sln *.slnx) do if not defined SLN set "SLN=%%f"

if not defined SLN (
    echo [WARN] No .sln file found in this folder.
    echo        dotnet commands will run on the current directory.
) else (
    echo [INFO] Solution: !SLN!
)
echo.

REM ---- 1 + 2. Delete bin and obj folders ----
echo [1/6] Deleting all BIN and OBJ folders...
set /a DELCOUNT=0
for /d /r . %%d in (bin,obj) do (
    if exist "%%d" (
        rd /s /q "%%d" 2>nul
        if not exist "%%d" (
            set /a DELCOUNT+=1
            echo       deleted: %%d
        ) else (
            echo       [FAILED] locked: %%d
        )
    )
)
echo [OK] !DELCOUNT! folder(s) deleted.
echo.

REM ---- 3. dotnet clean ----
echo [2/6] Running dotnet clean...
dotnet clean !SLN! --verbosity quiet --nologo
if errorlevel 1 (
    echo [WARN] dotnet clean returned errors ^(usually harmless after manual delete^).
) else (
    echo [OK] Clean completed.
)
echo.

REM ---- 4. Restore (needed before format/build) ----
echo [3/6] Running dotnet restore...
dotnet restore !SLN! --nologo
if errorlevel 1 goto :restore_failed
echo [OK] Restore completed.
echo.

REM ---- 5. dotnet format: scoped to whitespace + namespace/using rules only.
REM     NOTE: full "--severity info" sweeps can pull in unrelated style rules
REM     (primary constructors, simple-using, etc.) and on multi-project /
REM     linked-file solutions dotnet format can crash with
REM     "Changing document properties is not supported". Keeping this scoped
REM     is deliberate - review .editorconfig before widening it.
echo [4/6] Running dotnet format (whitespace + namespace sync)...
dotnet format whitespace !SLN! --no-restore --verbosity minimal
if errorlevel 1 echo [WARN] whitespace format reported issues.
dotnet format !SLN! --no-restore --diagnostics IDE0130 IDE0161 --severity info --verbosity minimal
if errorlevel 1 (
    echo [WARN] dotnet format reported issues. Check output above.
    echo        If you see "Changing document properties is not supported",
    echo        a linked/multi-targeted .cs file is the likely cause - see chat notes.
) else (
    echo [OK] Formatting and namespace sync applied.
)
echo.

REM ---- 6. DB async / missing-CancellationToken check (non-blocking) ----
echo [5/6] Scanning for sync DB calls and async calls missing CancellationToken...
if exist "check-db-async.ps1" (
    powershell -NoProfile -ExecutionPolicy Bypass -File "check-db-async.ps1" -Path "%CD%" -ReportPath "../db-async-report.csv"
) else (
    echo       [SKIP] check-db-async.ps1 not found - copy it into the repo to enable this check.
)
echo.

REM ---- 7. Build ----
echo [6/6] Building solution...
echo --------------------------------------------
dotnet build !SLN! --no-restore --nologo --verbosity minimal
set "BUILDRESULT=%errorlevel%"
echo --------------------------------------------
echo.

if "%BUILDRESULT%"=="0" (
    echo ============================================
    echo  BUILD SUCCEEDED
    echo ============================================
) else (
    echo ============================================
    echo  BUILD FAILED - errors listed above
    echo ============================================
    echo.
    echo Re-listing errors only:
    dotnet build !SLN! --no-restore --nologo --verbosity quiet 2>&1 | findstr /i /c:"error"
)

echo.
echo Press any key to close...
pause > nul
exit /b %BUILDRESULT%

:restore_failed
echo [ERROR] dotnet restore failed. Fix package/source issues first.
echo.
pause > nul
exit /b 1