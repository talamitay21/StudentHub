using System.ComponentModel.DataAnnotations;

namespace StudentHub.Models;

/// <summary>
/// A single-use password reset. Only a SHA-256 hash of the token is stored, never the token itself.
/// </summary>
public class PasswordResetToken
{
  [Key]
  public int Id { get; set; }

  public int UserId { get; set; }

  public User User { get; set; } = null!;

  [Required]
  [StringLength(64)]
  public string TokenHash { get; set; } = string.Empty;

  public DateTime ExpiresAt { get; set; }

  public DateTime? UsedAt { get; set; }
}
