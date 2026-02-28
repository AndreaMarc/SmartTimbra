# Test Data Execution Checklist

## Pre-Execution Checklist

- [ ] MySQL server is running on 192.168.200.187
- [ ] Can connect to database with credentials (sviluppo / pic16f84-X)
- [ ] Database `BadgeSystemDB` exists
- [ ] Users table has at least 20 active users (IDs 1-20)
- [ ] Tables exist: CertificationTypes, Courses, Skills, EmployeeCertifications, EmployeeSkills
- [ ] MySQL client is installed (9.0 or 8.0) OR have MySQL Workbench available

## Execution Steps

### Step 1: Choose Execution Method
- [ ] Option A: Run `execute-test-data.bat` (Windows)
- [ ] Option B: Run `execute-test-data.ps1` (PowerShell)
- [ ] Option C: Direct MySQL command
- [ ] Option D: MySQL Workbench GUI

### Step 2: Execute SQL File
- [ ] Navigate to C:\Projects\SmartTimbra
- [ ] Run chosen execution method
- [ ] Wait for completion (should take < 5 seconds)
- [ ] Check for any errors in output

### Step 3: Verify Data Insertion
- [ ] Run verification queries (automatic with batch/PS scripts)
- [ ] OR run `verify-test-data.sql` manually
- [ ] Check record counts match expected values

## Expected Results

### Record Counts
- [ ] CertificationTypes: 10 records
- [ ] Courses: 15 records
- [ ] Skills: 20 records
- [ ] EmployeeCertifications: 20 records
- [ ] EmployeeSkills: 45 records

### Data Quality Checks
- [ ] Certifications have realistic Italian names
- [ ] Courses have proper codes (SAFE-001, TECH-001, etc.)
- [ ] Skills have color codes and categories
- [ ] Employee certifications have certificate numbers
- [ ] Employee skills have proficiency levels

### Alert Testing Data
- [ ] Found 4 certifications expiring in next 30 days
- [ ] Found 3 expired certifications
- [ ] Found 2 certifications in PendingRenewal status

## Post-Execution Testing

### Dashboard Testing
- [ ] Open certification dashboard
- [ ] Verify expiring certifications alert shows 4 items
- [ ] Check expired certifications warning
- [ ] View employee skill matrix for Users 2-10
- [ ] Verify skill proficiency displays correctly

### Functional Testing
- [ ] Filter certifications by status (Valid/Expired/Pending)
- [ ] Search for certifications expiring in next 30 days
- [ ] View employee skill profile
- [ ] Filter skills by category
- [ ] View course catalog
- [ ] Filter courses by category

### API Testing
- [ ] GET /api/certifications?status=Valid
- [ ] GET /api/certifications/expiring
- [ ] GET /api/skills
- [ ] GET /api/skills/user/{userId}
- [ ] GET /api/courses
- [ ] GET /api/courses?category=Safety

## Troubleshooting Checklist

### If Execution Fails

**MySQL not found:**
- [ ] Check MySQL installation path
- [ ] Try alternative MySQL version (8.0 vs 9.0)
- [ ] Use MySQL Workbench as alternative

**Connection refused:**
- [ ] Verify database server is running
- [ ] Check network connectivity to 192.168.200.187
- [ ] Verify firewall allows MySQL port 3306
- [ ] Test connection with MySQL Workbench

**Foreign key constraint error:**
- [ ] Query Users table: `SELECT Id FROM Users WHERE IsActive = 1 LIMIT 20`
- [ ] Note which UserIds exist
- [ ] Edit SQL file to use existing UserIds
- [ ] Re-execute

**Duplicate entry error:**
- [ ] Data may already exist
- [ ] Run clean-up queries (see TEST-DATA-README.md)
- [ ] Or continue - duplicates will be skipped
- [ ] Verify data with verification queries

### If Verification Fails

**Wrong record counts:**
- [ ] Check for SQL execution errors
- [ ] Verify all INSERT statements completed
- [ ] Re-run SQL file
- [ ] Check database logs for errors

**Missing data:**
- [ ] Check SQL file executed completely
- [ ] Verify database has all tables
- [ ] Check for migration issues
- [ ] Re-create database and re-execute

## Clean-Up (Optional)

### If you need to remove test data:
- [ ] Backup database first
- [ ] Run clean-up queries from TEST-DATA-README.md
- [ ] Verify deletion
- [ ] Can re-run SQL file to reload

### If you need to start fresh:
- [ ] Backup existing data
- [ ] Drop and recreate tables
- [ ] Run migrations
- [ ] Load test data

## Documentation Review

- [ ] Read QUICK-START.md for quick reference
- [ ] Review TEST-DATA-README.md for complete info
- [ ] Check TEST-DATA-SUMMARY.md for data details
- [ ] Keep EXECUTION-CHECKLIST.md (this file) handy

## Final Verification

### Smoke Test
- [ ] Login to application
- [ ] Navigate to Certifications page
- [ ] See list of certifications
- [ ] See expiring certifications alert
- [ ] Navigate to Skills page
- [ ] See list of skills
- [ ] View employee skill profile
- [ ] Navigate to Training page
- [ ] See course catalog

### Success Criteria
- [ ] All 110 records inserted successfully
- [ ] No SQL errors during execution
- [ ] Verification queries return expected counts
- [ ] Dashboard displays test data correctly
- [ ] Can filter and search data
- [ ] Alerts show expiring certifications
- [ ] Skills matrix displays properly

## Support Information

**Issue:** Can't connect to database
**Solution:** Check connection in TEST-DATA-README.md troubleshooting section

**Issue:** Wrong UserIds
**Solution:** Update SQL file with existing UserIds from your database

**Issue:** Need to customize data
**Solution:** Edit training-certification-test-data.sql before executing

**Issue:** Data already exists
**Solution:** Either skip (use INSERT IGNORE) or clean up first

---

## Completion Sign-Off

- [ ] All test data loaded successfully
- [ ] Verification queries passed
- [ ] Dashboard displays data correctly
- [ ] Ready for testing and development

**Executed by:** ___________________
**Date:** ___________________
**Notes:** ___________________

---

**Quick Reference:**
- Database: 192.168.200.187:3306 / BadgeSystemDB
- User: sviluppo
- Password: pic16f84-X
- Total Records: 110 (10+15+20+20+45)
