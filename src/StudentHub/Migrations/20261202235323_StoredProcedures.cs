using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentHub.Migrations
{
    /// <inheritdoc />
    public partial class StoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Paginated, filterable user search. Prefix search on FullName keeps the index usable.
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.usp_SearchUsers
  @Role NVARCHAR(20) = NULL,
  @Search NVARCHAR(100) = NULL,
  @Page INT = 1,
  @PageSize INT = 20,
  @TotalCount INT = NULL OUTPUT
AS
BEGIN
  SET NOCOUNT ON;
  IF @Page < 1 SET @Page = 1;
  IF @PageSize NOT BETWEEN 1 AND 500 SET @PageSize = 20;

  DECLARE @Pattern NVARCHAR(102) = CASE
    WHEN @Search IS NULL OR LTRIM(RTRIM(@Search)) = N'' THEN NULL
    ELSE LTRIM(RTRIM(@Search)) + N'%' END;

  SELECT @TotalCount = COUNT(*)
  FROM dbo.Users AS u
  WHERE (@Role IS NULL OR u.Role = @Role)
    AND (@Pattern IS NULL OR u.FullName LIKE @Pattern)
  OPTION (RECOMPILE);

  SELECT u.Id, u.Email, u.FullName, u.Role
  FROM dbo.Users AS u
  WHERE (@Role IS NULL OR u.Role = @Role)
    AND (@Pattern IS NULL OR u.FullName LIKE @Pattern)
  ORDER BY u.FullName, u.Id
  OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY
  OPTION (RECOMPILE);
END");

            // Enrollment workflow in one transaction. The course row is locked (UPDLOCK, HOLDLOCK) so two
            // concurrent requests cannot both take the last free seat.
            // Result codes: 0 = enrolled, 1 = student not found, 2 = course not found, 3 = already enrolled, 4 = course full.
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.usp_EnrollStudent
  @StudentId INT,
  @CourseId INT,
  @EnrollmentId INT = NULL OUTPUT,
  @ResultCode INT = NULL OUTPUT
AS
BEGIN
  SET NOCOUNT ON;
  SET XACT_ABORT ON;
  SET @EnrollmentId = NULL;
  SET @ResultCode = 0;

  BEGIN TRANSACTION;

  IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Id = @StudentId AND Role = N'Student')
  BEGIN
    SET @ResultCode = 1;
    COMMIT TRANSACTION;
    RETURN;
  END

  DECLARE @Capacity INT;
  SELECT @Capacity = c.Capacity
  FROM dbo.Courses AS c WITH (UPDLOCK, HOLDLOCK)
  WHERE c.Id = @CourseId;

  IF @Capacity IS NULL
  BEGIN
    SET @ResultCode = 2;
    COMMIT TRANSACTION;
    RETURN;
  END

  IF EXISTS (SELECT 1 FROM dbo.Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId)
  BEGIN
    SET @ResultCode = 3;
    COMMIT TRANSACTION;
    RETURN;
  END

  IF (SELECT COUNT(*) FROM dbo.Enrollments WHERE CourseId = @CourseId) >= @Capacity
  BEGIN
    SET @ResultCode = 4;
    COMMIT TRANSACTION;
    RETURN;
  END

  INSERT INTO dbo.Enrollments (StudentId, CourseId, EnrolledOn)
  VALUES (@StudentId, @CourseId, SYSUTCDATETIME());
  SET @EnrollmentId = SCOPE_IDENTITY();

  COMMIT TRANSACTION;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_EnrollStudent");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_SearchUsers");
        }
    }
}
