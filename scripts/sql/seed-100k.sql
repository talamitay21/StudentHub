/*
  StudentHub seed: 100,000 users, 2,000 courses and about 285,000 enrollments.
  Deterministic (same rows every run), set-based, and safe to re-run (it stops if the seed is already present).

  Users:       50 admins, 5,000 teachers, 94,950 students
  Courses:     2,000, each with capacity 150..350 and a teacher assigned round-robin
  Enrollments: every student takes 3 distinct courses, so no course exceeds its capacity

  Run after the migrations have been applied (see README).
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.Users WHERE Email LIKE N'user%@studenthub.test')
BEGIN
  PRINT 'Seed already present, nothing to do.';
  RETURN;
END

BEGIN TRANSACTION;

;WITH N AS (
  SELECT TOP (100000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
  FROM sys.all_objects AS a CROSS JOIN sys.all_objects AS b
)
INSERT INTO dbo.Users (Email, FullName, Role)
SELECT
  CASE WHEN n <= 50 THEN CONCAT(N'admin', n, N'@studenthub.test')
       ELSE CONCAT(N'user', n, N'@studenthub.test') END,
  CONCAT(
    CHOOSE((n % 30) + 1, N'Alex', N'Maria', N'Liam', N'Sofia', N'Noah', N'Emma', N'Lucas', N'Mia', N'Ethan', N'Ava',
              N'Omar', N'Leila', N'Yuki', N'Ravi', N'Chloe', N'Mateo', N'Ines', N'Kwame', N'Hana', N'Elif',
              N'Oliver', N'Zara', N'Diego', N'Nora', N'Ivan', N'Amara', N'Felix', N'Priya', N'Tomas', N'Lena'),
    N' ',
    CHOOSE(((n / 30) % 30) + 1, N'Smith', N'Garcia', N'Kim', N'Novak', N'Haddad', N'Müller', N'Rossi', N'Silva', N'Okafor', N'Tanaka',
              N'Cohen', N'Dubois', N'Patel', N'Larsen', N'Costa', N'Ivanova', N'Nguyen', N'Murphy', N'Kowalski', N'Aziz',
              N'Brown', N'Lopez', N'Schmidt', N'Haas', N'Park', N'Rivera', N'Sato', N'Adams', N'Reyes'),
    N' #', n),
  CASE WHEN n <= 50 THEN 'Admin' WHEN n <= 5050 THEN 'Teacher' ELSE 'Student' END
FROM N;

-- Courses
;WITH N AS (
  SELECT TOP (2000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
  FROM sys.all_objects AS a CROSS JOIN sys.all_objects AS b
),
Teachers AS (
  SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) - 1 AS t FROM dbo.Users WHERE Role = 'Teacher'
),
TeacherCount AS (SELECT COUNT(*) AS cnt FROM Teachers)
INSERT INTO dbo.Courses (Code, Title, Description, TeacherId, Capacity)
SELECT
  CONCAT(N'CRS-', RIGHT(CONCAT(N'0000', n), 4)),
  CONCAT(CHOOSE((n % 12) + 1, N'Introduction to', N'Advanced', N'Applied', N'Foundations of', N'Practical',
                              N'Topics in', N'Principles of', N'Lab in', N'Seminar on', N'Research in', N'Design of', N'Modelling in'),
         N' ', CHOOSE(((n / 12) % 10) + 1, N'Databases', N'Algorithms', N'Statistics', N'Networks', N'Biology',
                                           N'Literature', N'Physics', N'Economics', N'Compilers', N'Ethics')),
  CONCAT(N'Course number ', n, N' in the StudentHub seed catalogue.'),
  (SELECT Id FROM Teachers WHERE t = (n - 1) % (SELECT cnt FROM TeacherCount)),
  150 + (n % 5) * 50
FROM N;

-- Enrollments: student k (0-based) takes courses (k + j*997) mod 2000 for j = 0, 1, 2, all distinct.
;WITH Students AS (
  SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) - 1 AS k FROM dbo.Users WHERE Role = 'Student'
),
CourseList AS (
  SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) - 1 AS c FROM dbo.Courses
),
Picks AS (
  SELECT s.Id AS StudentId, v.j, ((s.k + v.j * 997) % 2000) AS c, s.k
  FROM Students AS s
  CROSS JOIN (VALUES (0), (1), (2)) AS v(j)
)
INSERT INTO dbo.Enrollments (StudentId, CourseId, EnrolledOn)
SELECT p.StudentId, cl.Id, DATEADD(DAY, -((p.k + p.j) % 365), SYSUTCDATETIME())
FROM Picks AS p
JOIN CourseList AS cl ON cl.c = p.c;

COMMIT TRANSACTION;

SELECT
  (SELECT COUNT(*) FROM dbo.Users)       AS Users,
  (SELECT COUNT(*) FROM dbo.Courses)     AS Courses,
  (SELECT COUNT(*) FROM dbo.Enrollments) AS Enrollments;
