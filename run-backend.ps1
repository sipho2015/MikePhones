param(
    [switch]$Watch,
    [switch]$NoKill
)

$projectPath = Join-Path $PSScriptRoot "backend\src\MikePhones.API\MikePhones.API.csproj"
$apiMatchTokens = @("MikePhones.API.dll", "MikePhones.API.csproj", "backend\\src\\MikePhones.API")
$apiExePathToken = (Join-Path $PSScriptRoot "backend\src\MikePhones.API\bin\").ToLowerInvariant()

if (-not $NoKill) {
    $staleProcesses = Get-CimInstance Win32_Process |
        Where-Object {
            $name = [string]$_.Name
            $cmd = [string]$_.CommandLine
            $exePath = [string]$_.ExecutablePath

            if ($name -like "MikePhones.API*") {
                return $true
            }

            if ($exePath -and $exePath.ToLowerInvariant() -like "$apiExePathToken*") {
                return $true
            }

            if ($name -ne "dotnet.exe") {
                return $false
            }

            foreach ($token in $apiMatchTokens) {
                if ($cmd -like "*$token*") {
                    return $true
                }
            }

            return $false
        } |
        Select-Object -Unique ProcessId, Name

    if ($staleProcesses.Count -gt 0) {
        Write-Host "Stopping stale MikePhones API processes..."
    }

    foreach ($proc in $staleProcesses) {
        try {
            Stop-Process -Id $proc.ProcessId -Force -ErrorAction Stop
            Write-Host "Stopped stale process: $($proc.Name) (PID $($proc.ProcessId))"
        }
        catch {
            Write-Warning "Could not stop PID $($proc.ProcessId): $($_.Exception.Message)"
        }
    }
}

if ($Watch) {
    dotnet watch --project $projectPath run
}
else {
    dotnet run --project $projectPath
}
