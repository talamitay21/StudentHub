# StudentHub SQL Server benchmarks

Measured by `tools/StudentHub.Benchmarks`. Each query runs 3 warm-up and 30 measured times on SQL Server 2022 (Docker, local).
Times are client-side wall-clock milliseconds, including reading all rows. Lower is better.

Data set (both phases): Users 100,000, Courses 2,000, Enrollments 284,850.

| Query | Rows | Before median (ms) | Before p95 (ms) | After median (ms) | After p95 (ms) | Median change |
|---|---:|---:|---:|---:|---:|---:|
| Users: role + name prefix search (usp_SearchUsers, page 1) | 20 | 28.25 | 36.00 | 13.40 | 14.77 | -52.6% |
| Users: name prefix search across roles (usp_SearchUsers, page 1) | 20 | 29.63 | 34.95 | 13.64 | 16.21 | -54.0% |
| Enrollments: students of one course, ordered by name | 142 | 1.30 | 1.55 | 1.04 | 2.25 | -19.3% |
| Courses: enrolled count per course (full catalogue) | 2,000 | 33.32 | 36.90 | 26.58 | 29.59 | -20.2% |
| Courses: courses taught by one teacher | 1 | 0.58 | 0.79 | 0.55 | 0.75 | -5.0% |
| Enrollments: courses of one student (control, unique index) | 3 | 0.60 | 0.99 | 0.58 | 0.75 | -4.1% |

Indexes before: Courses.IX_Courses_Code, Courses.IX_Courses_TeacherId, Courses.PK_Courses, Enrollments.IX_Enrollments_CourseId, Enrollments.IX_Enrollments_StudentId_CourseId, Enrollments.PK_Enrollments, Users.IX_Users_Email, Users.PK_Users

Indexes after: Courses.IX_Courses_Code, Courses.IX_Courses_TeacherId, Courses.PK_Courses, Enrollments.IX_Enrollments_CourseId, Enrollments.IX_Enrollments_StudentId_CourseId, Enrollments.PK_Enrollments, Users.IX_Users_Email, Users.IX_Users_FullName, Users.IX_Users_Role_FullName, Users.PK_Users

Measured at (UTC): before 2026-12-02 23:56, after 2026-12-02 23:56.
