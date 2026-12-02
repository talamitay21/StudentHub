using StudentHub.Endpoints.Courses.Create;
using StudentHub.Endpoints.Courses.Delete;
using StudentHub.Endpoints.Courses.GetAll;
using StudentHub.Endpoints.Courses.GetById;
using StudentHub.Endpoints.Courses.Update;

namespace StudentHub.Endpoints.Courses;

public static class CourseEndpoints
{
  public static IEndpointRouteBuilder MapCourseEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapGroup("course")
      .WithTags("Courses")
      .MapPostCreateCourse()
      .MapGetAllCourses()
      .MapGetByIdCourse()
      .MapPutUpdateCourse()
      .MapDeleteCourse();
    return app;
  }
}
