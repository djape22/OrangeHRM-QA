$ErrorActionPreference = "Stop"

$composeFile = "compose.ci.yaml"
$envFile = ".env"

# Locally, load values from .env without overwriting
# variables already supplied by GitHub Actions.
if (Test-Path $envFile) {
    foreach ($rawLine in Get-Content $envFile) {
        $line = $rawLine.Trim()

        if ([string]::IsNullOrWhiteSpace($line) -or
            $line.StartsWith("#") -or
            -not $line.Contains("=")) {
            continue
        }

        $parts = $line -split "=", 2
        $name = $parts[0].Trim()
        $value = $parts[1].Trim()

        $existingValue =
            [Environment]::GetEnvironmentVariable($name)

        if ([string]::IsNullOrWhiteSpace($existingValue)) {
            [Environment]::SetEnvironmentVariable(
                $name,
                $value,
                "Process"
            )
        }
    }
}

# Verify that every required secret is available.
$requiredVariables = @(
    "ORANGEHRM_DB_ROOT_PASSWORD",
    "ORANGEHRM_DB_PASSWORD",
    "ORANGEHRM_ADMIN_USERNAME",
    "ORANGEHRM_ADMIN_PASSWORD"
)

foreach ($variableName in $requiredVariables) {
    $value =
        [Environment]::GetEnvironmentVariable($variableName)

    if ([string]::IsNullOrWhiteSpace($value) -or
        $value -eq "change_me") {
        throw "Missing required variable: $variableName"
    }
}

Write-Host "Starting OrangeHRM CLI installation..."

# Answers are supplied in the same order as the CLI questions.
$installerAnswers = @(
    "yes"                                  # License
    "database"                             # Database host
    "3306"                                 # Database port
    "orangehrm_ci"                         # Database name
    "root"                                 # Privileged DB username
    $env:ORANGEHRM_DB_ROOT_PASSWORD        # Privileged DB password
    "no"                                   # Separate application DB user
    "orangehrm_ci"                         # OrangeHRM DB username
    $env:ORANGEHRM_DB_PASSWORD             # OrangeHRM DB password
    "no"                                   # Data encryption
    "OrangeHRM QA Automation"              # Organization
    "serbia and montenegro"                # Country
    "en_US"                                # Language
    "Europe"                               # Timezone group
    "Europe/Belgrade"                      # Timezone
    "QA"                                   # Admin first name
    "Administrator"                        # Admin last name
    "qa.admin@example.test"                # Admin email
    ""                                     # Contact number
    $env:ORANGEHRM_ADMIN_USERNAME          # Admin username
    $env:ORANGEHRM_ADMIN_PASSWORD          # Admin password
    $env:ORANGEHRM_ADMIN_PASSWORD          # Confirm password
    "no"                                   # OrangeHRM registration
    "yes"                                  # Start installer
)

$installerAnswers |
    docker compose -f $composeFile exec -T application `
        php installer/console install:on-new-database --no-ansi

if ($LASTEXITCODE -ne 0) {
    throw "OrangeHRM CLI installation failed with exit code $LASTEXITCODE."
}

Write-Host "OrangeHRM CLI installation completed successfully."