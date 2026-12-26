# Sets up the local database. Safe to run again: it keeps the existing password and data.
# Needs: .NET 10 SDK and Docker Desktop (running).

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$envFile = Join-Path $root '.env'
$api = Join-Path $root 'src/Tender.Api'
$infrastructure = Join-Path $root 'src/Tender.Infrastructure'

function Assert-LastCommand([string]$what) {
    if ($LASTEXITCODE -ne 0) { throw "$what failed (exit code $LASTEXITCODE)." }
}

Push-Location $root
try {
    # 1. Create a random password once. The .env file is ignored by Git.
    if (-not (Test-Path $envFile)) {
        $bytes = New-Object byte[] 24
        $random = [System.Security.Cryptography.RandomNumberGenerator]::Create()
        $random.GetBytes($bytes)
        $random.Dispose()
        # SQL Server wants upper case, lower case and a digit, so add one of each.
        $password = ([BitConverter]::ToString($bytes) -replace '-', '').ToLower() + 'Aa1'
        [System.IO.File]::WriteAllText($envFile, "MSSQL_SA_PASSWORD=$password`n")
        Write-Host '1/4 Created a database password in .env'
    }
    else {
        $line = Get-Content $envFile | Where-Object { $_ -like 'MSSQL_SA_PASSWORD=*' } | Select-Object -First 1
        if (-not $line) { throw 'The .env file has no MSSQL_SA_PASSWORD line.' }
        $password = $line.Substring('MSSQL_SA_PASSWORD='.Length).Trim()
        Write-Host '1/4 Using the database password already in .env'
    }

    # 2. Give the app its connection string through .NET user secrets, outside the project folder.
    $connection = "Server=127.0.0.1,1433;Database=TenderAssistant;User Id=sa;Password=$password;Encrypt=True;TrustServerCertificate=True"
    @{ 'ConnectionStrings:TenderDb' = $connection } | ConvertTo-Json | dotnet user-secrets set --project $api | Out-Null
    Assert-LastCommand 'Saving the connection string'
    Write-Host '2/4 Saved the connection string in .NET user secrets'

    # 3. Start SQL Server and wait until it answers.
    Write-Host '3/4 Starting SQL Server (the first time takes about a minute)'
    docker compose up -d --wait
    Assert-LastCommand 'Starting SQL Server'

    # 4. Create the database and its tables.
    Write-Host '4/4 Creating the database tables'
    dotnet tool restore | Out-Null
    Assert-LastCommand 'Restoring the database tool'
    dotnet ef database update --project $infrastructure --startup-project $api
    Assert-LastCommand 'Creating the database tables'

    Write-Host 'Done. The TenderAssistant database is ready.'
}
finally {
    Pop-Location
}
