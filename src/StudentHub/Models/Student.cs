using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentHub.Models;

/// <summary>
/// Student entity (write model). The API never exposes it directly: requests and responses have their own types.
/// </summary>
public class Student
{
  [Key]
  [Column(Order = 1)]
  [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int Id { get; set; }

  [Required]
  [Column(Order = 2)]
  [StringLength(100)]
  public string Name { get; set; } = string.Empty;

  [Column(Order = 3)]
  public string? Address { get; set; }

  [Required]
  [Column(Order = 4)]
  public string Email { get; set; } = string.Empty;

  [Column(Order = 5)]
  public DateTime? DateOfBirth { get; set; }

  [Column(Order = 6)]
  public bool? Active { get; set; } = true;
}
