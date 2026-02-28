# SmartTimbra - Training & Certification Test Data

## Overview

This package contains comprehensive test data for the SmartTimbra training and certification modules. The test data is designed to be realistic, in Italian, and useful for testing the training/certification dashboards.

## Files Included

1. **training-certification-test-data.sql** - Main SQL file with all test data
2. **execute-test-data.bat** - Windows batch script to execute the SQL file
3. **execute-test-data.ps1** - PowerShell script alternative
4. **verify-test-data.sql** - Verification queries to check data integrity
5. **TEST-DATA-README.md** - This file

## Test Data Summary

### 1. CertificationTypes (10 records)

**Categories covered:**
- **Safety** (5 types): Patentino Muletto, Corso Sicurezza Base, Corso Sicurezza Specifica, Primo Soccorso, Antincendio
- **Technical** (2 types): PES-PAV, Saldatore Certificato
- **Professional** (2 types): ISO 9001 Lead Auditor, PMP
- **Medical** (1 type): Visita Medica Idoneità

**Key features:**
- Realistic validity periods (12-60 months)
- Appropriate alert days before expiry (30-90 days)
- Mandatory flags for safety certifications
- Italian certification bodies (INAIL, Croce Rossa, VVF, etc.)

### 2. Courses (15 records)

**Categories covered:**
- **Safety** (5 courses): Formazione generale, Rischio alto, Mulettista, Primo soccorso, Antincendio
- **Technical** (4 courses): PES-PAV, Manutenzione impianti, Saldatura, PLC Siemens
- **IT** (2 courses): Excel avanzato, Cybersecurity
- **Management** (1 course): Leadership
- **Soft Skills** (1 course): Comunicazione efficace
- **Quality** (2 courses): ISO 9001, Audit interni

**Key features:**
- Course codes (SAFE-001, TECH-001, IT-001, etc.)
- Realistic duration hours (4-40 hours)
- Mix of delivery methods (Classroom, Online, Blended, On-the-job)
- Cost per participant in EUR
- Certification provision flags
- Italian course names and descriptions

### 3. Skills (20 records)

**Categories covered:**
- **Technical** (6 skills): Saldatura, PLC, Manutenzione, Disegno tecnico, Muletto, Impianti elettrici
- **IT** (4 skills): Excel, SAP, AutoCAD, Power BI
- **Language** (2 skills): Inglese tecnico, Tedesco base
- **Soft Skills** (3 skills): Problem solving, Lavoro squadra, Gestione tempo
- **Leadership** (2 skills): Leadership, Project management
- **Quality** (2 skills): Audit ISO 9001, Controllo qualità
- **Safety** (1 skill): Primo soccorso

**Key features:**
- Color-coded by category
- Icon identifiers
- Certification requirements flags
- Verifiable flags for measurable skills

### 4. EmployeeCertifications (20 records)

**Distribution by status:**
- **Valid** (not expiring soon): 5 certifications
- **Valid but expiring soon** (next 30 days): 4 certifications
- **Expired** (recently): 3 certifications
- **PendingRenewal**: 2 certifications
- **Valid** (long-term professional): 2 certifications
- **Additional varied**: 4 certifications

**Key features:**
- Realistic certificate numbers (MULETTO-2023-001, SAFE-BASE-2024-042, etc.)
- Mix of issue and expiry dates for testing alerts
- Various issuing bodies
- Grades where applicable
- Notes for context

**Use cases covered:**
- Alert testing (certifications expiring in 10, 15, 20, 25 days)
- Expired certification handling
- Renewal tracking
- Long-term professional certifications

### 5. EmployeeSkills (45 records)

**Distribution by proficiency:**
- **Expert**: ~15 assignments
- **Advanced**: ~20 assignments
- **Intermediate**: ~8 assignments
- **Beginner**: ~2 assignments

**Key features:**
- Proficiency scores (0-100)
- Acquisition methods (Training, Experience, Certification, Self-taught)
- Verification status (some verified, some not)
- Years of experience
- Self-ratings (1-5)
- Last used dates
- Notes explaining context

**User profiles created:**
- User 2: Warehouse operator (muletto expert, SAP intermediate)
- User 3: Senior mechanical maintainer (expert in maintenance, advanced in technical drawing)
- User 4: Industrial electrician (PES-PAV expert, PLC intermediate)
- User 5: Certified welder (welding expert, technical drawing advanced)
- User 6: Quality manager (ISO auditor expert, quality control advanced)
- User 7: Project manager (PMP certified, leadership advanced)
- User 8: Automation technician (PLC expert, CAD advanced)
- User 9: First aid responder (primo soccorso advanced)
- User 10: Administrative employee (Excel advanced, SAP intermediate)
- Users 11-20: Various skill levels for diversity

## Database Connection

- **Server**: 192.168.200.187
- **Port**: 3306
- **Database**: BadgeSystemDB
- **Username**: sviluppo
- **Password**: pic16f84-X

## Execution Instructions

### Option 1: Windows Batch Script (Recommended)

1. Open Command Prompt
2. Navigate to the SmartTimbra directory:
   ```cmd
   cd C:\Projects\SmartTimbra
   ```
3. Run the batch script:
   ```cmd
   execute-test-data.bat
   ```

The script will:
- Automatically detect MySQL 9.0 or 8.0
- Execute the SQL file
- Run verification queries
- Display summary statistics

### Option 2: PowerShell Script

1. Open PowerShell
2. Navigate to the SmartTimbra directory:
   ```powershell
   cd C:\Projects\SmartTimbra
   ```
3. Run the PowerShell script:
   ```powershell
   .\execute-test-data.ps1
   ```

### Option 3: Manual MySQL Execution

Using MySQL 9.0:
```cmd
"C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < training-certification-test-data.sql
```

Using MySQL 8.0:
```cmd
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < training-certification-test-data.sql
```

## Verification

After loading the data, run the verification script:

```cmd
"C:\Program Files\MySQL\MySQL Server 9.0\bin\mysql.exe" -h 192.168.200.187 -P 3306 -u sviluppo -p"pic16f84-X" BadgeSystemDB < verify-test-data.sql
```

The verification script will show:
- Record counts for each table
- Certification types by category
- Courses by category
- Skills by category
- Certification status distribution
- Certifications expiring soon
- Expired certifications
- Skills by proficiency level
- Top employees by skill count
- Verified vs unverified skills
- Summary statistics

## Expected Results

After successful execution, you should have:

- **10** Certification Types
- **15** Courses
- **20** Skills
- **20** Employee Certifications
- **45** Employee Skill Assignments

## Testing Scenarios Enabled

### 1. Certification Expiry Alerts
- 4 certifications expiring in the next 30 days
- 3 already expired certifications
- Test alert notifications and color coding

### 2. Certification Renewal Workflow
- 2 certifications marked as "PendingRenewal"
- Test renewal process and status transitions

### 3. Skill Proficiency Visualization
- Full range of proficiency levels (Beginner to Expert)
- Test skill matrix displays and filtering

### 4. Employee Skill Profiles
- Users with multiple skills across categories
- Test comprehensive employee skill dashboards

### 5. Training Course Management
- Courses with different delivery methods
- Courses with and without certification
- Test course catalog and enrollment

### 6. Compliance Tracking
- Mandatory certifications flagged
- Test compliance dashboards and reports

### 7. Skill Gap Analysis
- Skills requiring certification
- Verified vs unverified skills
- Test skill development planning

## Data Integrity Notes

### UserIds
The SQL file uses UserIds 1-20. Ensure these users exist in your Users table before executing. If your database has different UserIds, you may need to:

1. Query existing users:
   ```sql
   SELECT Id, FirstName, LastName FROM Users WHERE IsActive = 1 LIMIT 20;
   ```

2. Update the SQL file with actual UserIds from your database

### Foreign Key Constraints
All foreign keys are properly referenced:
- EmployeeCertifications → Users (UserId)
- EmployeeCertifications → CertificationTypes (CertificationTypeId)
- EmployeeSkills → Users (UserId)
- EmployeeSkills → Skills (SkillId)
- Courses → Users (CreatedByUserId)

### Date Formats
All dates use MySQL-compatible formats:
- `NOW()` for current timestamp
- `CURDATE()` for current date
- `DATE_ADD()` and `DATE_SUB()` for calculated dates

## Troubleshooting

### Error: MySQL command not found
- Verify MySQL is installed
- Check the installation path matches the scripts
- Add MySQL to system PATH

### Error: Access denied for user
- Verify database credentials
- Check user has appropriate permissions on BadgeSystemDB
- Ensure database server is running

### Error: Foreign key constraint fails
- Ensure Users table has records with Ids 1-20
- Check that tables exist in the database
- Run migrations if needed: `dotnet ef database update`

### Error: Duplicate entry
- Data may already exist in tables
- Clear existing test data or use different IDs
- Or skip duplicate errors with `INSERT IGNORE`

## Clean-Up (If Needed)

To remove test data and start fresh:

```sql
-- Delete in reverse order to respect foreign keys
DELETE FROM EmployeeSkills WHERE UserId BETWEEN 2 AND 20;
DELETE FROM EmployeeCertifications WHERE UserId BETWEEN 2 AND 20;
DELETE FROM Skills WHERE Id > 0; -- Adjust based on existing data
DELETE FROM Courses WHERE Code LIKE 'SAFE-%' OR Code LIKE 'TECH-%' OR Code LIKE 'IT-%' OR Code LIKE 'MGMT-%' OR Code LIKE 'SOFT-%' OR Code LIKE 'QUAL-%';
DELETE FROM CertificationTypes WHERE Name LIKE '%Patentino%' OR Name LIKE '%Sicurezza%' OR Name LIKE '%Soccorso%';
```

**WARNING**: Only run clean-up if you're certain you want to remove the test data!

## Support

For issues or questions:
1. Check the verification output for errors
2. Review the SQL file for syntax issues
3. Verify database connection parameters
4. Check MySQL error logs

## Version Information

- **Created**: 2025-12-04
- **Database**: BadgeSystemDB (MySQL)
- **Entity Framework**: .NET 9.0
- **Data Language**: Italian
- **Test Data Version**: 1.0

---

**Note**: This test data is designed for development and testing purposes only. Do not use in production without proper review and customization.
