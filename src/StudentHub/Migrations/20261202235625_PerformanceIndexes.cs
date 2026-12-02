using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentHub.Migrations
{
    /// <inheritdoc />
    public partial class PerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Users: role-filtered and name-prefix searches, covering the returned columns
            migrationBuilder.Sql("CREATE NONCLUSTERED INDEX IX_Users_Role_FullName ON dbo.Users (Role, FullName, Id) INCLUDE (Email);");
            migrationBuilder.Sql("CREATE NONCLUSTERED INDEX IX_Users_FullName ON dbo.Users (FullName, Id) INCLUDE (Email, Role);");

            // Enrollments by course: covering index replaces the single-column FK index
            migrationBuilder.Sql("DROP INDEX IX_Enrollments_CourseId ON dbo.Enrollments;");
            migrationBuilder.Sql("CREATE NONCLUSTERED INDEX IX_Enrollments_CourseId ON dbo.Enrollments (CourseId) INCLUDE (StudentId, EnrolledOn);");

            // Courses by teacher: covering index replaces the single-column FK index
            migrationBuilder.Sql("DROP INDEX IX_Courses_TeacherId ON dbo.Courses;");
            migrationBuilder.Sql("CREATE NONCLUSTERED INDEX IX_Courses_TeacherId ON dbo.Courses (TeacherId) INCLUDE (Code, Title);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IX_Courses_TeacherId ON dbo.Courses;");
            migrationBuilder.Sql("CREATE NONCLUSTERED INDEX IX_Courses_TeacherId ON dbo.Courses (TeacherId);");
            migrationBuilder.Sql("DROP INDEX IX_Enrollments_CourseId ON dbo.Enrollments;");
            migrationBuilder.Sql("CREATE NONCLUSTERED INDEX IX_Enrollments_CourseId ON dbo.Enrollments (CourseId);");
            migrationBuilder.Sql("DROP INDEX IX_Users_FullName ON dbo.Users;");
            migrationBuilder.Sql("DROP INDEX IX_Users_Role_FullName ON dbo.Users;");
        }
    }
}
