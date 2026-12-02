namespace StudentHub.Tests;

/// <summary>
/// Student as the tests read it from JSON, independent of the API's own types
/// </summary>
public sealed record StudentDto(int Id, string Name, string? Address, string Email, DateTime? DateOfBirth, bool? Active);
