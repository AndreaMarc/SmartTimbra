# ============================================================================
# SmartTimbra - Execute Training/Certification Test Data (PowerShell)
# ============================================================================

Write-Host "SmartTimbra - Loading Training and Certification Test Data" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host ""

# Database connection parameters
$Server = "192.168.200.187"
$Port = "3306"
$Database = "BadgeSystemDB"
$Username = "sviluppo"
$Password = "pic16f84-X"
$SqlFile = "training-certification-test-data.sql"

# Find MySQL executable
$MySqlPath = $null
if (Test-Path "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe") {
    $MySqlPath = "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe"
    Write-Host "Using MySQL 9.0..." -ForegroundColor Green
} elseif (Test-Path "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe") {
    $MySqlPath = "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe"
    Write-Host "Using MySQL 8.0..." -ForegroundColor Green
} else {
    Write-Host "ERROR: MySQL not found in standard installation paths" -ForegroundColor Red
    Write-Host "Please check MySQL installation" -ForegroundColor Red
    exit 1
}

# Check if SQL file exists
if (-not (Test-Path $SqlFile)) {
    Write-Host "ERROR: SQL file '$SqlFile' not found" -ForegroundColor Red
    exit 1
}

# Execute SQL file
Write-Host "Executing SQL file..." -ForegroundColor Yellow
try {
    $arguments = @(
        "-h", $Server,
        "-P", $Port,
        "-u", $Username,
        "-p$Password",
        $Database
    )

    Get-Content $SqlFile | & $MySqlPath @arguments

    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "============================================================================" -ForegroundColor Green
        Write-Host "SUCCESS: Test data loaded successfully!" -ForegroundColor Green
        Write-Host "============================================================================" -ForegroundColor Green
        Write-Host ""

        # Run verification queries
        Write-Host "Running verification queries..." -ForegroundColor Cyan
        Write-Host ""

        # Record counts
        Write-Host "--- Record Counts ---" -ForegroundColor Yellow
        $countQuery = @"
SELECT 'CertificationTypes' AS Entity, COUNT(*) AS Count FROM CertificationTypes
UNION ALL SELECT 'Courses', COUNT(*) FROM Courses
UNION ALL SELECT 'Skills', COUNT(*) FROM Skills
UNION ALL SELECT 'EmployeeCertifications', COUNT(*) FROM EmployeeCertifications
UNION ALL SELECT 'EmployeeSkills', COUNT(*) FROM EmployeeSkills;
"@
        $countQuery | & $MySqlPath @arguments -e $countQuery

        Write-Host ""
        Write-Host "--- Certifications Expiring Soon (Next 30 Days) ---" -ForegroundColor Yellow
        $expiringQuery = @"
SELECT u.FirstName, u.LastName, ct.Name AS Certification, ec.ExpiryDate,
       DATEDIFF(ec.ExpiryDate, CURDATE()) AS DaysLeft
FROM EmployeeCertifications ec
JOIN Users u ON ec.UserId = u.Id
JOIN CertificationTypes ct ON ec.CertificationTypeId = ct.Id
WHERE ec.Status = 'Valid'
  AND ec.ExpiryDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY)
ORDER BY ec.ExpiryDate;
"@
        $expiringQuery | & $MySqlPath @arguments -e $expiringQuery

        Write-Host ""
        Write-Host "============================================================================" -ForegroundColor Green
        Write-Host "Test data loaded and verified successfully!" -ForegroundColor Green
        Write-Host "============================================================================" -ForegroundColor Green

    } else {
        Write-Host ""
        Write-Host "============================================================================" -ForegroundColor Red
        Write-Host "ERROR: Failed to execute test data script" -ForegroundColor Red
        Write-Host "============================================================================" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host ""
    Write-Host "============================================================================" -ForegroundColor Red
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "============================================================================" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Press any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
