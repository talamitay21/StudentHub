using StudentHub.Endpoints.Students.Create;
using StudentHub.Endpoints.Students.Page;
using StudentHub.Endpoints.Students.Delete;
using StudentHub.Endpoints.Students.GetAll;
using StudentHub.Endpoints.Students.GetById;
using StudentHub.Endpoints.Students.GetByName;
using StudentHub.Endpoints.Students.Update;

namespace StudentHub.Endpoints.Students;

public static class StudentEndpoints
{
  public static IEndpointRouteBuilder MapStudentEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapGroup("student")
      .WithTags("Students")
      .MapGetAllStudents()
      .MapGetStudentsPage()
      .MapGetByIdStudent()
      .MapGetByNameStudent()
      .MapPostCreateStudent()
      .MapPutUpdateStudent()
      .MapDeleteStudent();
    return app;
  }
}
