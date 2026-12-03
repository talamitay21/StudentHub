using StudentHub.Endpoints.Auth.Login;

namespace StudentHub.Endpoints.Auth;

public static class AuthEndpoints
{
  public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapGroup("auth")
      .WithTags("Auth")
      .MapPostLogin();
    return app;
  }
}
