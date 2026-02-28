# SmartTimbra Training & Certification Test Data - DETAILED SUMMARY

## Files Created

| File | Purpose | Size |
|------|---------|------|
| `training-certification-test-data.sql` | Main SQL file with all INSERT statements | ~45 KB |
| `execute-test-data.bat` | Windows batch script for execution | ~3 KB |
| `execute-test-data.ps1` | PowerShell script for execution | ~4 KB |
| `verify-test-data.sql` | Comprehensive verification queries | ~8 KB |
| `TEST-DATA-README.md` | Complete documentation | ~15 KB |
| `QUICK-START.md` | Quick reference guide | ~2 KB |
| `TEST-DATA-SUMMARY.md` | This file - detailed breakdown | ~8 KB |

---

## 1. CERTIFICATION TYPES (10 Records)

### Safety Certifications (5)

| ID | Name | Validity | Alert Days | Mandatory | Issuing Authority |
|----|------|----------|------------|-----------|-------------------|
| 1 | Patentino Muletto | 60 months | 30 days | Yes | INAIL |
| 2 | Corso Sicurezza Base | 60 months | 45 days | Yes | Azienda USL |
| 3 | Corso Sicurezza Specifica Rischio Alto | 60 months | 45 days | Yes | Organismo Paritetico |
| 4 | Primo Soccorso Aziendale | 36 months | 60 days | No | Croce Rossa Italiana |
| 5 | Antincendio Rischio Medio | 60 months | 45 days | Yes | Vigili del Fuoco |

### Technical Certifications (2)

| ID | Name | Validity | Alert Days | Mandatory | Issuing Authority |
|----|------|----------|------------|-----------|-------------------|
| 6 | Abilitazione PES-PAV | 60 months | 30 days | No | CEI 11-27 |
| 7 | Saldatore Certificato | 36 months | 60 days | No | Istituto Italiano Saldatura |

### Professional Certifications (2)

| ID | Name | Validity | Alert Days | Mandatory | Issuing Authority |
|----|------|----------|------------|-----------|-------------------|
| 8 | Certificazione ISO 9001 Lead Auditor | 36 months | 90 days | No | CEPAS |
| 9 | Project Management Professional (PMP) | 36 months | 90 days | No | PMI |

### Medical Certifications (1)

| ID | Name | Validity | Alert Days | Mandatory | Issuing Authority |
|----|------|----------|------------|-----------|-------------------|
| 10 | Visita Medica Idoneità Lavoro | 12 months | 30 days | Yes | Medico Competente Aziendale |

---

## 2. COURSES (15 Records)

### Safety Courses (5)

| Code | Name | Duration | Max Part. | Cost | Provides Cert | Validity |
|------|------|----------|-----------|------|---------------|----------|
| SAFE-001 | Sicurezza sui Luoghi di Lavoro - Formazione Generale | 4h | 25 | €80 | Yes | 60 months |
| SAFE-002 | Sicurezza Specifica Rischio Alto | 12h | 20 | €200 | Yes | 60 months |
| SAFE-003 | Corso Mulettista | 12h | 12 | €350 | Yes | 60 months |
| SAFE-004 | Primo Soccorso Aziendale | 12h | 15 | €180 | Yes | 36 months |
| SAFE-005 | Antincendio Rischio Medio | 8h | 18 | €150 | Yes | 60 months |

### Technical Courses (4)

| Code | Name | Duration | Max Part. | Cost | Provides Cert | Validity |
|------|------|----------|-----------|------|---------------|----------|
| TECH-001 | PES-PAV: Lavori Elettrici in Sicurezza | 16h | 15 | €400 | Yes | 60 months |
| TECH-002 | Manutenzione Preventiva Impianti Industriali | 24h | 10 | €0 | No | - |
| TECH-003 | Saldatura Base MIG-MAG | 40h | 8 | €800 | Yes | 36 months |
| TECH-004 | Programmazione PLC Siemens S7 | 32h | 12 | €1200 | Yes | 24 months |

### IT Courses (2)

| Code | Name | Duration | Max Part. | Cost | Provides Cert | Validity |
|------|------|----------|-----------|------|---------------|----------|
| IT-001 | Microsoft Excel Avanzato | 16h | 20 | €0 | No | - |
| IT-002 | Cybersecurity Awareness | 4h | 50 | €50 | No | - |

### Management & Soft Skills (2)

| Code | Name | Duration | Max Part. | Cost | Provides Cert | Validity |
|------|------|----------|-----------|------|---------------|----------|
| MGMT-001 | Leadership e Gestione del Team | 24h | 15 | €600 | No | - |
| SOFT-001 | Comunicazione Efficace | 8h | 20 | €0 | No | - |

### Quality Courses (2)

| Code | Name | Duration | Max Part. | Cost | Provides Cert | Validity |
|------|------|----------|-----------|------|---------------|----------|
| QUAL-001 | Sistema Qualità ISO 9001:2015 | 8h | 25 | €150 | No | - |
| QUAL-002 | Audit Interni ISO 9001 | 16h | 12 | €450 | Yes | 36 months |

**Total Training Hours:** 204 hours
**Total Courses with Certification:** 9 out of 15

---

## 3. SKILLS (20 Records)

### Technical Skills (6)

| ID | Name | Category | Color | Requires Cert | Verifiable |
|----|------|----------|-------|---------------|------------|
| 1 | Saldatura MIG-MAG | Technical/Mechanical | Orange | Yes | Yes |
| 2 | Programmazione PLC | Technical/Automation | Purple | No | Yes |
| 3 | Manutenzione Meccanica | Technical/Mechanical | Gray | No | Yes |
| 4 | Lettura Disegno Tecnico | Technical/General | Blue | No | Yes |
| 5 | Conduzione Muletto | Technical/Logistics | Red | Yes | Yes |
| 6 | Impianti Elettrici | Technical/Electrical | Yellow | Yes | Yes |

### IT Skills (4)

| ID | Name | Category | Color | Requires Cert | Verifiable |
|----|------|----------|-------|---------------|------------|
| 7 | Microsoft Excel | IT/Office | Green | No | No |
| 8 | SAP ERP | IT/Software | Blue | No | Yes |
| 9 | AutoCAD | IT/Software | Cyan | No | Yes |
| 10 | Power BI | IT/Software | Purple | No | Yes |

### Language Skills (2)

| ID | Name | Category | Color | Requires Cert | Verifiable |
|----|------|----------|-------|---------------|------------|
| 11 | Inglese Tecnico | Language/English | Teal | No | Yes |
| 12 | Tedesco Base | Language/German | Orange | No | Yes |

### Soft Skills (3)

| ID | Name | Category | Color | Requires Cert | Verifiable |
|----|------|----------|-------|---------------|------------|
| 13 | Problem Solving | Soft Skills/Cognitive | Pink | No | No |
| 14 | Lavoro di Squadra | Soft Skills/Interpersonal | Purple | No | No |
| 15 | Gestione del Tempo | Soft Skills/Organizational | Cyan | No | No |

### Leadership Skills (2)

| ID | Name | Category | Color | Requires Cert | Verifiable |
|----|------|----------|-------|---------------|------------|
| 16 | Leadership | Leadership/Management | Orange | No | No |
| 17 | Project Management | Leadership/Management | Green | Yes | Yes |

### Quality & Safety Skills (3)

| ID | Name | Category | Color | Requires Cert | Verifiable |
|----|------|----------|-------|---------------|------------|
| 18 | Audit ISO 9001 | Quality/Compliance | Indigo | Yes | Yes |
| 19 | Controllo Qualità | Quality/Inspection | Lime | No | Yes |
| 20 | Primo Soccorso | Safety/Emergency | Red | Yes | Yes |

---

## 4. EMPLOYEE CERTIFICATIONS (20 Records)

### Status Distribution

| Status | Count | Percentage | Use Case |
|--------|-------|------------|----------|
| Valid (not expiring soon) | 10 | 50% | Normal operations |
| Valid (expiring ≤30 days) | 4 | 20% | Alert testing |
| Expired | 3 | 15% | Compliance tracking |
| PendingRenewal | 2 | 10% | Renewal workflow |
| Valid (professional) | 1 | 5% | Long-term certs |

### Expiring Soon (Next 30 Days)

| User | Certification | Expiry Date | Days Left | Certificate # |
|------|--------------|-------------|-----------|---------------|
| User 10 | Primo Soccorso Aziendale | +10 days | 10 | PRIMSOC-2022-567 |
| User 7 | Corso Sicurezza Base | +15 days | 15 | SAFE-BASE-2020-188 |
| User 9 | Antincendio Rischio Medio | +20 days | 20 | ANTINC-2020-312 |
| User 8 | Visita Medica Idoneità | +25 days | 25 | MEDICO-2024-445 |

### Recently Expired

| User | Certification | Expired | Days Ago | Certificate # |
|------|--------------|---------|----------|---------------|
| User 13 | Visita Medica Idoneità | -8 days | 8 | MEDICO-2023-778 |
| User 11 | Corso Sicurezza Base | -5 days | 5 | SAFE-BASE-2019-299 |
| User 12 | Patentino Muletto | -15 days | 15 | MULETTO-2019-445 |

### Certification Types Distribution

| Certification Type | Assignments | Avg Validity |
|-------------------|-------------|--------------|
| Corso Sicurezza Base | 3 | 60 months |
| Patentino Muletto | 3 | 60 months |
| Visita Medica Idoneità | 3 | 12 months |
| Primo Soccorso | 2 | 36 months |
| PES-PAV | 2 | 60 months |
| Others | 7 | Varies |

---

## 5. EMPLOYEE SKILLS (45 Records)

### Proficiency Distribution

| Level | Count | Percentage | Avg Score | Use Case |
|-------|-------|------------|-----------|----------|
| Expert | 15 | 33% | 91.7 | Senior specialists |
| Advanced | 20 | 44% | 83.4 | Experienced workers |
| Intermediate | 8 | 18% | 68.1 | Developing skills |
| Beginner | 2 | 5% | 47.5 | New learners |

### Skills by Category (Assignments)

| Category | Assignments | Avg Proficiency | Verified % |
|----------|-------------|-----------------|------------|
| Technical | 18 | 82.1 | 67% |
| IT | 8 | 73.8 | 37% |
| Soft Skills | 7 | 77.1 | 0% |
| Language | 2 | 67.5 | 0% |
| Leadership | 3 | 88.0 | 33% |
| Quality | 4 | 85.3 | 50% |
| Safety | 3 | 87.0 | 67% |

### Top 10 User Profiles

| User | Skills | Avg Proficiency | Profile |
|------|--------|-----------------|---------|
| User 8 | 4 | 85.5 | Automation Technician |
| User 3 | 4 | 81.8 | Senior Mechanic |
| User 4 | 4 | 81.8 | Industrial Electrician |
| User 6 | 4 | 83.3 | Quality Manager |
| User 7 | 4 | 86.0 | Project Manager |
| User 5 | 3 | 82.3 | Certified Welder |
| User 10 | 3 | 80.0 | Administrative |
| User 2 | 3 | 81.7 | Warehouse Operator |
| User 9 | 2 | 83.5 | First Aid Responder |
| Others | 1-2 | Varies | Various |

### Verified vs Unverified

| Status | Count | Percentage | Notes |
|--------|-------|------------|-------|
| Verified | 24 | 53% | Validated by managers/certifications |
| Unverified | 21 | 47% | Self-reported or pending verification |

### Acquisition Methods

| Method | Count | Percentage |
|--------|-------|------------|
| Experience | 18 | 40% |
| Training | 15 | 33% |
| Certification | 10 | 22% |
| Self-taught | 2 | 5% |

### Skills Requiring Certification (With Assignments)

| Skill | Requires Cert | Employees | Verified |
|-------|---------------|-----------|----------|
| Saldatura MIG-MAG | Yes | 1 | 100% |
| Conduzione Muletto | Yes | 2 | 50% |
| Impianti Elettrici | Yes | 1 | 100% |
| Project Management | Yes | 1 | 100% |
| Audit ISO 9001 | Yes | 1 | 100% |
| Primo Soccorso | Yes | 1 | 100% |

---

## Test Scenarios Enabled

### 1. Certification Management
- ✅ Expiry alerts (4 certifications expiring soon)
- ✅ Expired certification handling (3 expired)
- ✅ Renewal workflows (2 pending renewal)
- ✅ Multiple certifications per user
- ✅ Certification history tracking

### 2. Skills Matrix
- ✅ Full proficiency range (Beginner to Expert)
- ✅ Multi-category skill profiles
- ✅ Skill verification workflow
- ✅ Acquisition method tracking
- ✅ Experience years tracking

### 3. Training Management
- ✅ Course catalog with 5 categories
- ✅ Certification-providing courses
- ✅ Cost tracking (€0 - €1200)
- ✅ Delivery method variety
- ✅ Duration planning (4-40 hours)

### 4. Compliance & Reporting
- ✅ Mandatory certifications flagged
- ✅ Alert days configuration
- ✅ Issuing authority tracking
- ✅ Certificate number generation
- ✅ Status tracking (Valid/Expired/Pending)

### 5. Dashboard Testing
- ✅ Expiring certifications widget
- ✅ Skill proficiency charts
- ✅ Employee skill profiles
- ✅ Training course catalog
- ✅ Compliance status overview

---

## Data Quality Features

### Realistic Italian Content
- ✅ Italian certification names (Patentino, Sicurezza, Primo Soccorso)
- ✅ Italian issuing bodies (INAIL, Croce Rossa, Vigili del Fuoco)
- ✅ Italian course descriptions
- ✅ Italian skill categories
- ✅ Italian notes and comments

### Date Realism
- ✅ Past issue dates (2019-2024)
- ✅ Future expiry dates with realistic validity periods
- ✅ Mix of expired and valid certifications
- ✅ Acquired dates matching experience years
- ✅ Last used dates for active skills

### Relationship Integrity
- ✅ All foreign keys valid (Users, CertificationTypes, Skills)
- ✅ Logical proficiency scores (45-95)
- ✅ Consistent certification validity periods
- ✅ Appropriate cost ranges for courses
- ✅ Realistic self-ratings (1-5)

---

## Execution Summary

**Database:** BadgeSystemDB @ 192.168.200.187:3306
**Credentials:** sviluppo / pic16f84-X
**UserIds Used:** 2-20 (19 users)
**Total Records:** 110
**Total SQL Lines:** ~500
**Estimated Execution Time:** < 1 second

---

## Next Steps After Loading

1. **Verify Data:**
   ```sql
   SELECT 'CertificationTypes', COUNT(*) FROM CertificationTypes
   UNION ALL SELECT 'Courses', COUNT(*) FROM Courses
   UNION ALL SELECT 'Skills', COUNT(*) FROM Skills
   UNION ALL SELECT 'EmployeeCertifications', COUNT(*) FROM EmployeeCertifications
   UNION ALL SELECT 'EmployeeSkills', COUNT(*) FROM EmployeeSkills;
   ```

2. **Test Certification Alerts:**
   - View certifications expiring in next 30 days
   - Check expired certification warnings
   - Test renewal notification system

3. **Explore Employee Profiles:**
   - View User 2-10 skill matrices
   - Check proficiency levels
   - Verify skill verification workflow

4. **Test Training Catalog:**
   - Filter by category
   - Check certification-providing courses
   - Review cost and duration data

5. **Generate Reports:**
   - Compliance status report
   - Skills gap analysis
   - Training needs assessment
   - Certification expiry forecast

---

**Created:** 2025-12-04
**Version:** 1.0
**Status:** Ready for Execution
