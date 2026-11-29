$ErrorActionPreference = 'Stop'

$repositoryRoot = $PSScriptRoot
$projectPath = Join-Path $repositoryRoot 'MyVaccineAppSln\MyVaccine.WebApi\MyVaccine.WebApi.csproj'
$localDirectory = Join-Path $env:LOCALAPPDATA 'MyVaccine'
$secretPath = Join-Path $localDirectory 'local-secrets.xml'
$toolPath = Join-Path $localDirectory 'tools'
$containerName = 'myvaccine-sql'
$volumeName = 'myvaccine-sql-data'
$apiUrl = 'http://localhost:5133'

New-Item -ItemType Directory -Path $localDirectory -Force | Out-Null

if (Test-Path -LiteralPath $secretPath) {
    $secrets = Import-Clixml -LiteralPath $secretPath
} else {
    $sqlPassword = [Guid]::NewGuid().ToString('N') + 'Aa1!'
    $jwtBytes = New-Object byte[] 32
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $random.GetBytes($jwtBytes)
        $jwtKey = [Convert]::ToBase64String($jwtBytes)
    } finally {
        $random.Dispose()
    }

    $secrets = @{
        SqlPassword = ConvertTo-SecureString $sqlPassword -AsPlainText -Force
        JwtKey = ConvertTo-SecureString $jwtKey -AsPlainText -Force
    }
    $secrets | Export-Clixml -LiteralPath $secretPath
}

function ConvertFrom-LocalSecureString {
    param([Security.SecureString]$Value)

    $pointer = [IntPtr]::Zero
    try {
        $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($Value)
        return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer)
    } finally {
        if ($pointer -ne [IntPtr]::Zero) {
            [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
        }
    }
}

$sqlPassword = ConvertFrom-LocalSecureString $secrets.SqlPassword
$jwtKey = ConvertFrom-LocalSecureString $secrets.JwtKey

if ((docker ps -a --filter "name=^/$containerName$" --format '{{.Names}}') -contains $containerName) {
    $containerStatus = docker inspect --format '{{.State.Status}}' $containerName
    if ($containerStatus -ne 'running') {
        docker start $containerName | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw 'Could not start the existing SQL Server container.'
        }
    }
} else {
    docker volume create $volumeName | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw 'Could not create the persistent SQL Server volume.'
    }

    $portOwner = Get-NetTCPConnection -LocalPort 14330 -State Listen -ErrorAction SilentlyContinue
    if ($portOwner) {
        throw 'Local port 14330 is already in use. Stop the other service or configure its port before starting MyVaccine.'
    }

    $env:MSSQL_SA_PASSWORD = $sqlPassword
    docker run --name $containerName -e ACCEPT_EULA=Y --env MSSQL_SA_PASSWORD -p 14330:1433 -v "${volumeName}:/var/opt/mssql" -d mcr.microsoft.com/mssql/server:2022-latest | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw 'Could not start SQL Server in Docker.'
    }
}

$sqlReady = $false
for ($attempt = 0; $attempt -lt 90; $attempt++) {
    $sqlLogs = docker logs $containerName 2>$null
    if ($sqlLogs -match 'ready for client connections') {
        $sqlReady = $true
        break
    }

    $containerStatus = docker inspect --format '{{.State.Status}}' $containerName
    if ($containerStatus -ne 'running') {
        throw "SQL Server container stopped during startup (state: $containerStatus)."
    }

    Start-Sleep -Seconds 2
}

if (-not $sqlReady) {
    throw 'SQL Server did not become ready within three minutes. Inspect `docker logs myvaccine-sql`.'
}

$existingApiStatus = & curl.exe -s -o NUL -w '%{http_code}' "$apiUrl/swagger/v1/swagger.json"
if ($LASTEXITCODE -eq 0 -and $existingApiStatus -eq '200') {
    Write-Output "MyVaccine API is already responding at $apiUrl/swagger."
    Write-Output "SQL Server is running in Docker with persistent volume '$volumeName'."
    return
}

$env:DOTNET_ROLL_FORWARD = 'Major'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:MY_VACCINE_CONNECTION_STRING = "Server=localhost,14330;Database=MyVaccineAppDb;User Id=sa;Password=$sqlPassword;TrustServerCertificate=True;"
$env:JWT_KEY = $jwtKey

$apiPortOwner = Get-NetTCPConnection -LocalPort 5133 -State Listen -ErrorAction SilentlyContinue
if ($apiPortOwner) {
    throw 'Local port 5133 is already in use by an application that does not serve MyVaccine Swagger.'
}

$efExecutable = Join-Path $toolPath 'dotnet-ef.exe'
if (-not (Test-Path -LiteralPath $efExecutable)) {
    New-Item -ItemType Directory -Path $toolPath -Force | Out-Null
    dotnet tool install --tool-path $toolPath dotnet-ef --version 7.0.12
    if ($LASTEXITCODE -ne 0) {
        throw 'Could not install dotnet-ef 7.0.12.'
    }
}

Push-Location $repositoryRoot
try {
    & $efExecutable database update --project $projectPath --startup-project $projectPath
    if ($LASTEXITCODE -ne 0) {
        throw 'Applying the EF Core migrations failed.'
    }
} finally {
    Pop-Location
}

$standardOutput = Join-Path $localDirectory 'api.stdout.log'
$standardError = Join-Path $localDirectory 'api.stderr.log'
$apiProcess = Start-Process -FilePath 'dotnet' `
    -ArgumentList @('run', '--no-build', '--project', "`"$projectPath`"", '--no-launch-profile', '--urls', $apiUrl) `
    -WorkingDirectory $repositoryRoot `
    -WindowStyle Hidden `
    -RedirectStandardOutput $standardOutput `
    -RedirectStandardError $standardError `
    -PassThru

$apiReady = $false
for ($attempt = 0; $attempt -lt 30; $attempt++) {
    Start-Sleep -Seconds 2
    if ($apiProcess.HasExited) {
        throw "The API exited during startup. Inspect '$standardError'."
    }

    $swaggerStatus = & curl.exe -s -o NUL -w '%{http_code}' "$apiUrl/swagger/v1/swagger.json"
    if ($LASTEXITCODE -eq 0 -and $swaggerStatus -eq '200') {
        $apiReady = $true
        break
    }
}

if (-not $apiReady) {
    throw "Swagger did not become available. Inspect '$standardError'."
}

Write-Output "MyVaccine API is responding at $apiUrl/swagger (PID $($apiProcess.Id))."
Write-Output "SQL Server is running in Docker with persistent volume '$volumeName'."
Write-Output "Local DPAPI-protected credentials are stored outside the repository at '$secretPath'."
