namespace StudentHub.Models;

/// <summary>
/// Role of a user. Stored as text in the database and as a string in the API.
/// </summary>
public enum UserRole
{
  Admin,
  Teacher,
  Student
}
