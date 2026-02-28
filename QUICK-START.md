# SmartTimbra Training & Certification Test Data - QUICK START

## Quick Execution (Choose ONE method)

### Method 1: Windows Batch Script (EASIEST)
```cmd
cd C:\Projects\SmartTimbra
execute-test-data.bat
```

### Method 2: PowerShell Script
```powershell
cd C:\Projects\SmartTimbra
.\execute-test-data.ps1
```

### Method 3: Direct MySQL Command

**MySQL 9.0:**
```cmd
"C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < training-certification-test-data.sql
```

**MySQL 8.0:**
```cmd
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < training-certification-test-data.sql
```

### Method 4: Using MySQL Workbench (GUI)

1. Open MySQL Workbench
2. Connect to: `192.168.200.187:3306` (username: sviluppo, password: pic16f84-X)
3. Select database: `BadgeSystemDB`
4. File → Open SQL Script → Select `training-certification-test-data.sql`
5. Click Execute (⚡ icon)

## What Gets Created

| Entity | Count | Description |
|--------|-------|-------------|
| **CertificationTypes** | 10 | Safety, Technical, Professional, Medical certifications |
| **Courses** | 15 | Training courses across Safety, Technical, IT, Management, Quality |
| **Skills** | 20 | Technical, IT, Language, Soft Skills, Leadership, Quality, Safety |
| **EmployeeCertifications** | 20 | Mix of valid, expiring, expired, and pending renewal |
| **EmployeeSkills** | 45 | Skill assignments with varying proficiency levels |

## Key Test Scenarios

✅ **4 certifications** expiring in next 30 days (for alert testing)
✅ **3 certifications** already expired (for compliance tracking)
✅ **2 certifications** pending renewal (for workflow testing)
✅ Skills across all proficiency levels: Beginner, Intermediate, Advanced, Expert
✅ Realistic Italian names, descriptions, and certification bodies

## Quick Verification

After execution, run:
```cmd
"C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB -e "SELECT 'CertificationTypes' AS Table, COUNT(*) AS Count FROM CertificationTypes UNION ALL SELECT 'Courses', COUNT(*) FROM Courses UNION ALL SELECT 'Skills', COUNT(*) FROM Skills UNION ALL SELECT 'EmployeeCertifications', COUNT(*) FROM EmployeeCertifications UNION ALL SELECT 'EmployeeSkills', COUNT(*) FROM EmployeeSkills;"
```

Expected output:
```
CertificationTypes: 10
Courses: 15
Skills: 20
EmployeeCertifications: 20
EmployeeSkills: 45
```

## Troubleshooting

**Error: MySQL not found**
→ Check MySQL installation path or use MySQL Workbench (Method 4)

**Error: Access denied**
→ Verify database server is running on 192.168.200.187
→ Check credentials: sviluppo / pic16f84-X

**Error: Foreign key constraint**
→ Ensure Users table has records with IDs 1-20
→ If not, update UserIds in the SQL file

## Need More Info?

See **TEST-DATA-README.md** for complete documentation.

---

**Database:** BadgeSystemDB @ 192.168.200.187:3306
**User:** sviluppo
**Password:** pic16f84-X
