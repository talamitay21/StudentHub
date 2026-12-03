using StudentHub.Endpoints.Auth.ForgotPassword;
using StudentHub.Endpoints.Auth.Login;
using StudentHub.Endpoints.Auth.ResetPassword;

namespace StudentHub.Endpoints.Auth;

public static class AuthEndpoints
{
  public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
  {
    app.MapGroup("auth")
      .WithTags("Auth")
      .MapPostLogin()
      .MapPostForgotPassword()
      .MapPostResetPassword();
    return app;
  }
}
