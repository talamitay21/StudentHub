using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StudentHub.Models;

namespace StudentHub.Auth;

/// <summary>
/// Issues signed JWT access tokens for users. The token carries the user id ("sub"), email, name and role.
/// </summary>
public sealed class TokenService(IOptions<JwtOptions> options)
{
  public const string RoleClaimType = "role";
  public const string NameClaimType = "name";

  private readonly JwtOptions _options = options.Value;

  public (string Token, int ExpiresInSeconds) CreateToken(User user)
  {
    DateTime expires = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes);
    SigningCredentials credentials = new(
      new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
      SecurityAlgorithms.HmacSha256);

    JwtSecurityToken token = new(
      issuer: _options.Issuer,
      audience: _options.Audience,
      claims:
      [
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(NameClaimType, user.FullName),
        new Claim(RoleClaimType, user.Role.ToString())
      ],
      expires: expires,
      signingCredentials: credentials);

    return (new JwtSecurityTokenHandler().WriteToken(token), _options.ExpiryMinutes * 60);
  }

  public static TokenValidationParameters ValidationParameters(JwtOptions options) => new()
  {
    ValidateIssuer = true,
    ValidIssuer = options.Issuer,
    ValidateAudience = true,
    ValidAudience = options.Audience,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
    ValidateLifetime = true,
    ClockSkew = TimeSpan.FromSeconds(30),
    NameClaimType = NameClaimType,
    RoleClaimType = RoleClaimType
  };
}
