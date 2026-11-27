# Builds the 64-bit (ARM64) InstLife offline APK with Unity 6 and signs it.
#   .\build-android.ps1                       # uses the default signing folder below
#   .\build-android.ps1 -SigningDir D:\keys   # or point it somewhere else
# Output: builds\android\InstLife-<version>.apk     Log: build-android.log
# The signing folder holds instlife-offline.keystore + keystore.properties and is NEVER committed.
param(
    [string]$SigningDir = 'C:\Users\tyqua\S\instlife-mod\signing'
)
$ErrorActionPreference = 'Stop'
$buildDir = $PSScriptRoot
$unity    = 'C:\Program Files\Unity\Hub\Editor\6000.5.6f1\Editor\Unity.exe'
$project  = Join-Path $buildDir 'unity-project'
$log      = Join-Path $buildDir 'build-android.log'

$props = @{}
Get-Content (Join-Path $SigningDir 'keystore.properties') | ForEach-Object {
    $k, $v = $_ -split '=', 2
    if ($k) { $props[$k.Trim()] = $v }
}

New-Item -ItemType Directory -Force (Join-Path $buildDir 'gradle-home'), (Join-Path $buildDir 'tmp') | Out-Null
$vars = @{
    INSTLIFE_KEYSTORE      = $props['keystore']
    INSTLIFE_KEY_ALIAS     = $props['alias']
    INSTLIFE_KEYSTORE_PASS = $props['password']
    # Existing Android tools on this PC (instead of Unity Hub's copies)
    INSTLIFE_ANDROID_SDK   = "$env:LOCALAPPDATA\Android\Sdk"
    INSTLIFE_ANDROID_NDK   = "$env:LOCALAPPDATA\Android\Sdk\ndk\27.2.12479018"
    INSTLIFE_JDK           = 'C:\Program Files\Java\jdk-17'
    # Keep Gradle downloads and temp files next to the project (C: is nearly full)
    GRADLE_USER_HOME       = Join-Path $buildDir 'gradle-home'
    TEMP                   = Join-Path $buildDir 'tmp'
    TMP                    = Join-Path $buildDir 'tmp'
}
$saved = @{}
foreach ($k in $vars.Keys) { $saved[$k] = [Environment]::GetEnvironmentVariable($k); [Environment]::SetEnvironmentVariable($k, $vars[$k]) }

try {
    & $unity -batchmode -quit -nographics -projectPath $project -buildTarget Android `
        -executeMethod InstLifeBuild.BuildAndroid -logFile $log | Out-Null
    $code = $LASTEXITCODE
} finally {
    foreach ($k in $vars.Keys) { [Environment]::SetEnvironmentVariable($k, $saved[$k]) }
}

Select-String -Path $log -Pattern '\[InstLifeBuild\]|error CS|BuildFailedException|CommandInvokationFailure|FAILURE:' | ForEach-Object { $_.Line }
if ($code -ne 0) { Write-Error "Unity exited with code $code - see $log" }
