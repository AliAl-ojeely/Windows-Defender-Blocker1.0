using System;

namespace WindowsDefenderBlocker_1._0
{
    public static class DefenderScripts
    {
        // ------------------------------------------------------------------
        //  DISABLE SCRIPT – policy keys only
        // ------------------------------------------------------------------
        public static string GetDisableScript()
        {
            return @"
Write-Host '===== DISABLING DEFENDER VIA GROUP POLICY ====='

reg add ""HKLM\Software\Policies\Microsoft\Windows Defender"" /v DisableAntiSpyware /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\Real-Time Protection"" /v DisableRealtimeMonitoring /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\Real-Time Protection"" /v DisableOnAccessProtection /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\Real-Time Protection"" /v DisableScanOnRealtimeEnable /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\Real-Time Protection"" /v DisableBehaviorMonitoring /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\Real-Time Protection"" /v DisableIOAVProtection /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\SpyNet"" /v DisableBlockAtFirstSeen /t REG_DWORD /d 1 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\SpyNet"" /v SpynetReporting /t REG_DWORD /d 0 /f
reg add ""HKLM\Software\Policies\Microsoft\Windows Defender\SpyNet"" /v SubmitSamplesConsent /t REG_DWORD /d 2 /f

Write-Host 'Policies applied. Defender features should be disabled.'
Write-Host 'A reboot may be required for changes to take full effect.'
";
        }

        // ------------------------------------------------------------------
        //  ENABLE SCRIPT – full restore
        // ------------------------------------------------------------------
        public static string GetEnableScript()
        {
            return @"
Write-Host '===== FULLY RE-ENABLING WINDOWS DEFENDER ====='

reg delete ""HKLM\Software\Policies\Microsoft\Windows Defender"" /f 2>$null
reg delete ""HKLM\Software\Policies\Microsoft\Windows Defender\Real-Time Protection"" /f 2>$null
reg delete ""HKLM\Software\Policies\Microsoft\Windows Defender\SpyNet"" /f 2>$null
reg delete ""HKLM\SOFTWARE\Microsoft\Windows Defender"" /v DisableAntiSpyware /f 2>$null
reg delete ""HKLM\SOFTWARE\Microsoft\Windows Defender\Real-Time Protection"" /v DisableRealtimeMonitoring /f 2>$null

sc config WinDefend start= auto 2>$null
sc config WdBoot start= boot 2>$null
sc config WdFilter start= system 2>$null
sc config WdNisDrv start= system 2>$null
sc config WdNisSvc start= auto 2>$null

sc start WinDefend 2>$null
net start WinDefend 2>$null

Set-MpPreference -DisableRealtimeMonitoring $false -Force -ErrorAction SilentlyContinue
Set-MpPreference -DisableScriptScanning $false -Force -ErrorAction SilentlyContinue
Set-MpPreference -DisableBehaviorMonitoring $false -Force -ErrorAction SilentlyContinue
Set-MpPreference -DisableIOAVProtection $false -Force -ErrorAction SilentlyContinue
Set-MpPreference -DisableIntrusionPreventionSystem $false -Force -ErrorAction SilentlyContinue
Set-MpPreference -DisableCloudProtection $false -Force -ErrorAction SilentlyContinue
Set-MpPreference -SubmitSamplesConsent 1 -Force -ErrorAction SilentlyContinue

if (Test-Path ""$env:ProgramFiles\Windows Defender\MpCmdRun.exe"") {
    & ""$env:ProgramFiles\Windows Defender\MpCmdRun.exe"" -WdEnable 2>$null
}
$mpPath = Get-ChildItem ""$env:ProgramData\Microsoft\Windows Defender\Platform\*\MpCmdRun.exe"" -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if ($mpPath) {
    & $mpPath.FullName -WdEnable 2>$null
}

net stop SecurityHealthService 2>$null
net start SecurityHealthService 2>$null

Write-Host 'Defender fully re-enabled.'
";
        }
    }
}