@echo off
REM ============================================================================
REM SmartTimbra - Execute Training/Certification Test Data
REM ============================================================================

echo SmartTimbra - Loading Training and Certification Test Data
echo ============================================================================
echo.

REM Try MySQL 9.0 first
if exist "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" (
    echo Using MySQL 9.0...
    "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < training-certification-test-data.sql
    if %errorlevel% equ 0 (
        echo.
        echo ============================================================================
        echo SUCCESS: Test data loaded successfully!
        echo ============================================================================
        goto :verify
    ) else (
        echo.
        echo ERROR: Failed to load test data
        goto :error
    )
)

REM Try MySQL 8.0 as fallback
if exist "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" (
    echo Using MySQL 8.0...
    "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < training-certification-test-data.sql
    if %errorlevel% equ 0 (
        echo.
        echo ============================================================================
        echo SUCCESS: Test data loaded successfully!
        echo ============================================================================
        goto :verify
    ) else (
        echo.
        echo ERROR: Failed to load test data
        goto :error
    )
)

echo ERROR: MySQL not found in standard installation paths
echo Please check MySQL installation
goto :error

:verify
echo.
echo Running verification queries...
echo.

REM Determine which MySQL version to use for verification
if exist "C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" (
    set MYSQL_PATH="C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe"
) else (
    set MYSQL_PATH="C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe"
)

echo --- Record Counts ---
%MYSQL_PATH% -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB -e "SELECT 'CertificationTypes' AS Entity, COUNT(*) AS Count FROM CertificationTypes UNION ALL SELECT 'Courses', COUNT(*) FROM Courses UNION ALL SELECT 'Skills', COUNT(*) FROM Skills UNION ALL SELECT 'EmployeeCertifications', COUNT(*) FROM EmployeeCertifications UNION ALL SELECT 'EmployeeSkills', COUNT(*) FROM EmployeeSkills;"

echo.
echo --- Certifications Expiring Soon (Next 30 Days) ---
%MYSQL_PATH% -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB -e "SELECT u.FirstName, u.LastName, ct.Name AS Certification, ec.ExpiryDate, DATEDIFF(ec.ExpiryDate, CURDATE()) AS DaysLeft FROM EmployeeCertifications ec JOIN Users u ON ec.UserId = u.Id JOIN CertificationTypes ct ON ec.CertificationTypeId = ct.Id WHERE ec.Status = 'Valid' AND ec.ExpiryDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY) ORDER BY ec.ExpiryDate;"

echo.
echo ============================================================================
echo Test data loaded and verified successfully!
echo ============================================================================
goto :end

:error
echo.
echo ============================================================================
echo ERROR: Failed to execute test data script
echo ============================================================================
exit /b 1

:end
pause
