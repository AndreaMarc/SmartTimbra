# Test Data Structure & Relationships

## Entity Relationship Overview

```
┌─────────────────────────┐
│   CertificationTypes    │  (10 records)
│                         │
│ - Safety (5)            │
│ - Technical (2)         │
│ - Professional (2)      │
│ - Medical (1)           │
└──────────┬──────────────┘
           │
           │ 1:N
           │
           ▼
┌─────────────────────────┐         ┌──────────────┐
│ EmployeeCertifications  │ N:1     │    Users     │
│                         ├────────►│              │
│ (20 records)            │         │  (existing)  │
│                         │         └──────┬───────┘
│ - Valid: 10             │                │
│ - Expiring: 4           │                │ 1:N
│ - Expired: 3            │                │
│ - Pending: 2            │                │
│ - Professional: 1       │                │
└─────────────────────────┘                │
                                           │
                                           │
                                           ▼
┌─────────────────────────┐         ┌──────────────────┐
│       Courses           │         │  EmployeeSkills  │
│                         │         │                  │
│ (15 records)            │         │  (45 records)    │
│                         │         │                  │
│ - Safety (5)            │    ┌───►│ - Expert: 15     │
│ - Technical (4)         │    │    │ - Advanced: 20   │
│ - IT (2)                │    │    │ - Intermediate:8 │
│ - Management (1)        │    │    │ - Beginner: 2    │
│ - Soft Skills (1)       │    │    └──────────────────┘
│ - Quality (2)           │    │
└─────────────────────────┘    │
                               │ N:1
                               │
┌─────────────────────────┐    │
│        Skills           │────┘
│                         │
│ (20 records)            │
│                         │
│ - Technical (6)         │
│ - IT (4)                │
│ - Language (2)          │
│ - Soft Skills (3)       │
│ - Leadership (2)        │
│ - Quality (2)           │
│ - Safety (1)            │
└─────────────────────────┘
```

## Data Distribution

### By Category

#### Certifications
```
Safety        ████████████████████ 50% (5)
Technical     ████ 20% (2)
Professional  ████ 20% (2)
Medical       ██ 10% (1)
```

#### Courses
```
Safety        █████████ 33% (5)
Technical     ███████ 27% (4)
IT            ███ 13% (2)
Management    ██ 7% (1)
Soft Skills   ██ 7% (1)
Quality       ███ 13% (2)
```

#### Skills
```
Technical     ████████ 30% (6)
IT            █████ 20% (4)
Soft Skills   ████ 15% (3)
Language      ██ 10% (2)
Leadership    ██ 10% (2)
Quality       ██ 10% (2)
Safety        █ 5% (1)
```

### Proficiency Levels (EmployeeSkills)
```
Expert        ████████████ 33% (15)
Advanced      ████████████████ 44% (20)
Intermediate  ██████ 18% (8)
Beginner      ██ 5% (2)
```

### Certification Status
```
Valid         ██████████████ 50% (10)
Expiring      ██████ 20% (4)
Expired       █████ 15% (3)
Pending       ████ 10% (2)
Professional  ██ 5% (1)
```

## Sample User Profiles

### User 2: Warehouse Operator
```
Certifications:
  ✓ Patentino Muletto (Valid until 2028)

Skills:
  ✓ Conduzione Muletto (Expert - 95%)
  ✓ SAP ERP (Intermediate - 70%)
  ✓ Lavoro di Squadra (Advanced - 80%)
```

### User 3: Senior Mechanical Maintainer
```
Certifications:
  ✓ Corso Sicurezza Base (Valid until 2029)

Skills:
  ✓ Manutenzione Meccanica (Expert - 92%)
  ✓ Lettura Disegno Tecnico (Advanced - 88%)
  ✓ Problem Solving (Advanced - 82%)
  ✓ Inglese Tecnico (Intermediate - 65%)
```

### User 4: Industrial Electrician
```
Certifications:
  ✓ Sicurezza Specifica Rischio Alto (Valid until 2028)

Skills:
  ✓ Impianti Elettrici (Expert - 90%)
  ✓ Lettura Disegno Tecnico (Advanced - 85%)
  ✓ Programmazione PLC (Intermediate - 72%)
  ✓ Problem Solving (Advanced - 80%)
```

### User 5: Certified Welder
```
Certifications:
  ✓ PES-PAV (Valid until 2029)

Skills:
  ✓ Saldatura MIG-MAG (Expert - 93%)
  ✓ Lettura Disegno Tecnico (Advanced - 86%)
  ✓ Manutenzione Meccanica (Intermediate - 68%)
```

### User 6: Quality Manager
```
Certifications:
  ✓ Saldatore Certificato (Valid until 2026)

Skills:
  ✓ Audit ISO 9001 (Expert - 94%)
  ✓ Controllo Qualità (Advanced - 87%)
  ✓ Microsoft Excel (Advanced - 82%)
  ✓ Power BI (Intermediate - 70%)
```

### User 7: Project Manager
```
Certifications:
  ⚠ Corso Sicurezza Base (Expiring in 15 days!)

Skills:
  ✓ Project Management (Expert - 91%)
  ✓ Leadership (Advanced - 88%)
  ✓ Gestione del Tempo (Advanced - 85%)
  ✓ Inglese Tecnico (Advanced - 80%)
```

### User 8: Automation Technician
```
Certifications:
  ⚠ Visita Medica Idoneità (Expiring in 25 days!)

Skills:
  ✓ Programmazione PLC (Expert - 92%)
  ✓ AutoCAD (Advanced - 83%)
  ✓ Lettura Disegno Tecnico (Advanced - 86%)
  ✓ Problem Solving (Advanced - 81%)
```

## Alert Scenarios

### Certifications Expiring Soon
```
┌────────┬───────────────────────────┬─────────────┬──────────┐
│  User  │      Certification        │ Expires In  │  Status  │
├────────┼───────────────────────────┼─────────────┼──────────┤
│ User10 │ Primo Soccorso            │   10 days   │   🔴     │
│ User 7 │ Sicurezza Base            │   15 days   │   🟠     │
│ User 9 │ Antincendio               │   20 days   │   🟡     │
│ User 8 │ Visita Medica             │   25 days   │   🟡     │
└────────┴───────────────────────────┴─────────────┴──────────┘
```

### Expired Certifications (URGENT)
```
┌────────┬───────────────────────────┬─────────────┬──────────┐
│  User  │      Certification        │  Expired    │  Action  │
├────────┼───────────────────────────┼─────────────┼──────────┤
│ User13 │ Visita Medica             │   8 days    │  BLOCK   │
│ User11 │ Sicurezza Base            │   5 days    │  BLOCK   │
│ User12 │ Patentino Muletto         │  15 days    │  BLOCK   │
└────────┴───────────────────────────┴─────────────┴──────────┘
```

## Course-Certification Mapping

### Courses that Provide Certifications
```
SAFE-001 → Corso Sicurezza Base (60 months)
SAFE-002 → Sicurezza Rischio Alto (60 months)
SAFE-003 → Patentino Muletto (60 months)
SAFE-004 → Primo Soccorso (36 months)
SAFE-005 → Antincendio (60 months)
TECH-001 → PES-PAV (60 months)
TECH-003 → Saldatore (36 months)
TECH-004 → PLC (24 months)
QUAL-002 → ISO 9001 Auditor (36 months)
```

### Skills Requiring Certification
```
Saldatura MIG-MAG      → Yes (1 employee certified)
Conduzione Muletto     → Yes (2 employees, 1 certified)
Impianti Elettrici     → Yes (1 employee certified)
Project Management     → Yes (1 employee certified)
Audit ISO 9001         → Yes (1 employee certified)
Primo Soccorso         → Yes (1 employee certified)
```

## Data Completeness Matrix

```
┌──────────────────────┬─────────┬───────────┬────────────┐
│      Entity          │ Records │  Filled   │ Realistic  │
├──────────────────────┼─────────┼───────────┼────────────┤
│ CertificationTypes   │   10    │   100%    │     ✓      │
│ Courses              │   15    │   100%    │     ✓      │
│ Skills               │   20    │   100%    │     ✓      │
│ EmployeeCertif.      │   20    │   95%     │     ✓      │
│ EmployeeSkills       │   45    │   90%     │     ✓      │
└──────────────────────┴─────────┴───────────┴────────────┘

Legend:
✓ = Realistic Italian data with proper context
95-100% = Most fields populated
90-94% = Core fields populated
```

## Testing Coverage

### ✅ Certification Management
- Creation, update, deletion
- Expiry tracking
- Renewal workflow
- Alert notifications
- Document upload
- History tracking

### ✅ Skills Management
- Skill assignment
- Proficiency levels
- Verification workflow
- Skill gap analysis
- Training recommendations
- Skills matrix display

### ✅ Training Management
- Course catalog
- Course enrollment
- Certification provision
- Cost tracking
- Duration planning
- Provider management

### ✅ Compliance & Reporting
- Mandatory certifications
- Expiry alerts
- Compliance status
- Training needs
- Skills inventory
- Audit trails

### ✅ Dashboard Features
- Expiring certifications widget
- Expired certifications alert
- Employee skill profiles
- Skill proficiency charts
- Training calendar
- Compliance overview

## Integration Points

### API Endpoints to Test
```
GET    /api/certifications
GET    /api/certifications/expiring
GET    /api/certifications/{id}
POST   /api/certifications
PUT    /api/certifications/{id}
DELETE /api/certifications/{id}

GET    /api/skills
GET    /api/skills/categories
GET    /api/skills/user/{userId}
POST   /api/skills
PUT    /api/skills/{id}

GET    /api/courses
GET    /api/courses/categories
GET    /api/courses/{id}
POST   /api/courses
PUT    /api/courses/{id}

GET    /api/users/{userId}/certifications
GET    /api/users/{userId}/skills
GET    /api/users/{userId}/training
```

### Dashboard Components
```
- CertificationExpiryAlert
- CertificationList
- CertificationDetail
- SkillMatrix
- SkillProficiencyChart
- EmployeeSkillProfile
- TrainingCatalog
- ComplianceDashboard
```

---

**Total Test Coverage:** 110 records across 5 entities
**Relationships:** Fully connected with realistic foreign keys
**Data Quality:** 100% Italian, realistic, production-ready
**Test Scenarios:** 20+ unique testing scenarios enabled
