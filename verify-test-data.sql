-- ============================================================================
-- VERIFICATION QUERIES FOR TRAINING/CERTIFICATION TEST DATA
-- ============================================================================

USE BadgeSystemDB;

-- ============================================================================
-- 1. RECORD COUNTS
-- ============================================================================
SELECT '=== RECORD COUNTS ===' AS '';

SELECT 'CertificationTypes' AS Entity, COUNT(*) AS Count FROM CertificationTypes
UNION ALL
SELECT 'Courses' AS Entity, COUNT(*) AS Count FROM Courses
UNION ALL
SELECT 'Skills' AS Entity, COUNT(*) AS Count FROM Skills
UNION ALL
SELECT 'EmployeeCertifications' AS Entity, COUNT(*) AS Count FROM EmployeeCertifications
UNION ALL
SELECT 'EmployeeSkills' AS Entity, COUNT(*) AS Count FROM EmployeeSkills;

-- ============================================================================
-- 2. CERTIFICATION TYPES BY CATEGORY
-- ============================================================================
SELECT '' AS '';
SELECT '=== CERTIFICATION TYPES BY CATEGORY ===' AS '';

SELECT Category, COUNT(*) AS Count, GROUP_CONCAT(Name SEPARATOR ', ') AS Certifications
FROM CertificationTypes
GROUP BY Category
ORDER BY Category;

-- ============================================================================
-- 3. COURSES BY CATEGORY
-- ============================================================================
SELECT '' AS '';
SELECT '=== COURSES BY CATEGORY ===' AS '';

SELECT Category, COUNT(*) AS Count,
       ROUND(SUM(DurationHours), 1) AS TotalHours,
       ROUND(AVG(DurationHours), 1) AS AvgHours
FROM Courses
WHERE IsActive = 1
GROUP BY Category
ORDER BY Category;

-- ============================================================================
-- 4. SKILLS BY CATEGORY
-- ============================================================================
SELECT '' AS '';
SELECT '=== SKILLS BY CATEGORY ===' AS '';

SELECT Category, COUNT(*) AS Count, GROUP_CONCAT(Name SEPARATOR ', ') AS Skills
FROM Skills
WHERE IsActive = 1
GROUP BY Category
ORDER BY Category;

-- ============================================================================
-- 5. EMPLOYEE CERTIFICATIONS BY STATUS
-- ============================================================================
SELECT '' AS '';
SELECT '=== EMPLOYEE CERTIFICATIONS BY STATUS ===' AS '';

SELECT Status, COUNT(*) AS Count,
       ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM EmployeeCertifications), 1) AS Percentage
FROM EmployeeCertifications
GROUP BY Status
ORDER BY Count DESC;

-- ============================================================================
-- 6. CERTIFICATIONS EXPIRING SOON (Next 30 Days)
-- ============================================================================
SELECT '' AS '';
SELECT '=== CERTIFICATIONS EXPIRING SOON (Next 30 Days) ===' AS '';

SELECT
    u.FirstName,
    u.LastName,
    ct.Name AS Certification,
    ec.CertificateNumber,
    ec.ExpiryDate,
    DATEDIFF(ec.ExpiryDate, CURDATE()) AS DaysUntilExpiry
FROM EmployeeCertifications ec
JOIN Users u ON ec.UserId = u.Id
JOIN CertificationTypes ct ON ec.CertificationTypeId = ct.Id
WHERE ec.Status = 'Valid'
  AND ec.ExpiryDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY)
ORDER BY ec.ExpiryDate;

-- ============================================================================
-- 7. EXPIRED CERTIFICATIONS
-- ============================================================================
SELECT '' AS '';
SELECT '=== EXPIRED CERTIFICATIONS ===' AS '';

SELECT
    u.FirstName,
    u.LastName,
    ct.Name AS Certification,
    ec.ExpiryDate,
    DATEDIFF(CURDATE(), ec.ExpiryDate) AS DaysExpired
FROM EmployeeCertifications ec
JOIN Users u ON ec.UserId = u.Id
JOIN CertificationTypes ct ON ec.CertificationTypeId = ct.Id
WHERE ec.Status = 'Expired'
ORDER BY ec.ExpiryDate DESC;

-- ============================================================================
-- 8. EMPLOYEE SKILLS BY PROFICIENCY LEVEL
-- ============================================================================
SELECT '' AS '';
SELECT '=== EMPLOYEE SKILLS BY PROFICIENCY LEVEL ===' AS '';

SELECT
    ProficiencyLevel,
    COUNT(*) AS Count,
    ROUND(AVG(ProficiencyScore), 1) AS AvgScore,
    ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM EmployeeSkills), 1) AS Percentage
FROM EmployeeSkills
WHERE IsActive = 1
GROUP BY ProficiencyLevel
ORDER BY
    CASE ProficiencyLevel
        WHEN 'Expert' THEN 4
        WHEN 'Advanced' THEN 3
        WHEN 'Intermediate' THEN 2
        WHEN 'Beginner' THEN 1
        ELSE 0
    END DESC;

-- ============================================================================
-- 9. TOP 10 EMPLOYEES BY SKILL COUNT
-- ============================================================================
SELECT '' AS '';
SELECT '=== TOP 10 EMPLOYEES BY SKILL COUNT ===' AS '';

SELECT
    u.FirstName,
    u.LastName,
    COUNT(es.Id) AS SkillCount,
    ROUND(AVG(es.ProficiencyScore), 1) AS AvgProficiency,
    GROUP_CONCAT(DISTINCT s.Category ORDER BY s.Category SEPARATOR ', ') AS Categories
FROM Users u
JOIN EmployeeSkills es ON u.Id = es.UserId
JOIN Skills s ON es.SkillId = s.Id
WHERE es.IsActive = 1
GROUP BY u.Id, u.FirstName, u.LastName
ORDER BY SkillCount DESC
LIMIT 10;

-- ============================================================================
-- 10. VERIFIED VS UNVERIFIED SKILLS
-- ============================================================================
SELECT '' AS '';
SELECT '=== VERIFIED VS UNVERIFIED SKILLS ===' AS '';

SELECT
    CASE WHEN IsVerified = 1 THEN 'Verified' ELSE 'Unverified' END AS VerificationStatus,
    COUNT(*) AS Count,
    ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM EmployeeSkills), 1) AS Percentage
FROM EmployeeSkills
WHERE IsActive = 1
GROUP BY IsVerified;

-- ============================================================================
-- 11. CERTIFICATIONS REQUIRING RENEWAL SOON (Next 60 Days)
-- ============================================================================
SELECT '' AS '';
SELECT '=== CERTIFICATIONS REQUIRING RENEWAL (Next 60 Days) ===' AS '';

SELECT
    ct.Name AS CertificationType,
    COUNT(*) AS EmployeesAffected,
    MIN(ec.ExpiryDate) AS NextExpiry,
    MAX(ec.ExpiryDate) AS LastExpiry
FROM EmployeeCertifications ec
JOIN CertificationTypes ct ON ec.CertificationTypeId = ct.Id
WHERE ec.Status IN ('Valid', 'PendingRenewal')
  AND ec.ExpiryDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 60 DAY)
GROUP BY ct.Id, ct.Name
ORDER BY EmployeesAffected DESC, NextExpiry;

-- ============================================================================
-- 12. COURSES WITH CERTIFICATION
-- ============================================================================
SELECT '' AS '';
SELECT '=== COURSES PROVIDING CERTIFICATION ===' AS '';

SELECT
    Code,
    Name,
    Category,
    DurationHours,
    CertificateValidityMonths,
    CONCAT('€ ', FORMAT(CostPerParticipant, 2)) AS Cost
FROM Courses
WHERE ProvidesCertification = 1 AND IsActive = 1
ORDER BY Category, Name;

-- ============================================================================
-- 13. SKILLS REQUIRING CERTIFICATION
-- ============================================================================
SELECT '' AS '';
SELECT '=== SKILLS REQUIRING CERTIFICATION ===' AS '';

SELECT
    s.Name AS Skill,
    s.Category,
    COUNT(es.Id) AS EmployeesWithSkill,
    SUM(CASE WHEN es.IsVerified = 1 THEN 1 ELSE 0 END) AS VerifiedCount
FROM Skills s
LEFT JOIN EmployeeSkills es ON s.Id = es.SkillId AND es.IsActive = 1
WHERE s.RequiresCertification = 1 AND s.IsActive = 1
GROUP BY s.Id, s.Name, s.Category
ORDER BY EmployeesWithSkill DESC;

-- ============================================================================
-- 14. SUMMARY STATISTICS
-- ============================================================================
SELECT '' AS '';
SELECT '=== SUMMARY STATISTICS ===' AS '';

SELECT
    (SELECT COUNT(*) FROM CertificationTypes WHERE IsActive = 1) AS ActiveCertificationTypes,
    (SELECT COUNT(*) FROM Courses WHERE IsActive = 1) AS ActiveCourses,
    (SELECT COUNT(*) FROM Skills WHERE IsActive = 1) AS ActiveSkills,
    (SELECT COUNT(*) FROM EmployeeCertifications) AS TotalCertifications,
    (SELECT COUNT(*) FROM EmployeeCertifications WHERE Status = 'Valid') AS ValidCertifications,
    (SELECT COUNT(*) FROM EmployeeCertifications WHERE Status = 'Expired') AS ExpiredCertifications,
    (SELECT COUNT(*) FROM EmployeeSkills WHERE IsActive = 1) AS TotalSkillAssignments,
    (SELECT COUNT(DISTINCT UserId) FROM EmployeeSkills WHERE IsActive = 1) AS EmployeesWithSkills,
    (SELECT ROUND(AVG(ProficiencyScore), 1) FROM EmployeeSkills WHERE IsActive = 1) AS AvgProficiencyScore;

-- ============================================================================
SELECT '' AS '';
SELECT '=== VERIFICATION COMPLETE ===' AS '';
