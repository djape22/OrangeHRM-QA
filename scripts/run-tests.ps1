[CmdletBinding()]
param(
    [string]$BaseUrl,
    [switch]$PrepareOnly,
    [switch]$Headed,
    [string]$Filter
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$previousDate = $env:ORANGEHRM_TEST_RUN_DATE
$previousUrl = $env:ORANGEHRM_BASE_URL

function Invoke-DotNet {
    param([string[]]$Arguments)
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments[0]) failed (exit code $LASTEXITCODE)."
    }
}

Push-Location $repoRoot
try {
    # The same calendar day is used by the provisioning and test processes.
    $env:ORANGEHRM_TEST_RUN_DATE = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd')
    if ($BaseUrl) { $env:ORANGEHRM_BASE_URL = $BaseUrl }

    Invoke-DotNet -Arguments @('build',
        'automation/OrangeHRM.Automation/OrangeHRM.Automation.slnx',
        '--configuration', 'Release')
    Invoke-DotNet -Arguments @('run', '--project',
        'automation/OrangeHRM.Provisioning/OrangeHRM.Provisioning.csproj',
        '--configuration', 'Release', '--no-build')

    if (-not $PrepareOnly) {
        $testArguments = @('test',
            'automation/OrangeHRM.Automation/OrangeHRM.Automation.csproj',
            '--configuration', 'Release', '--no-build',
            '--logger', 'trx;LogFileName=orangehrm-tests.trx',
            '--results-directory', 'TestResults')
        if ($Filter) { $testArguments += @('--filter', $Filter) }
        if ($Headed) {
            $testArguments += @('--', 'Playwright.LaunchOptions.Headless=false',
                'Playwright.LaunchOptions.SlowMo=300')
        }
        Invoke-DotNet -Arguments $testArguments
    }
}
finally {
    $env:ORANGEHRM_TEST_RUN_DATE = $previousDate
    $env:ORANGEHRM_BASE_URL = $previousUrl
    Pop-Location
}
