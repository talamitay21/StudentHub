using StudentHub.Endpoints.Users.ChangeRole;
using StudentHub.Endpoints.Users.Create;
using StudentHub.Endpoints.Users.Page;
using StudentHub.Endpoints.Users.GetAll;
using StudentHub.Endpoints.Users.GetById;

namespace StudentHub.Endpoints.Users;

public static class UserEndpoints
{
  public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapGroup("user")
      .WithTags("Users")
      .MapPostCreateUser()
      .MapGetAllUsers()
      .MapGetByIdUser()
      .MapPutChangeRole()
      .MapGetUsersPage();
    return app;
  }
}
