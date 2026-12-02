using StudentHub.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentHub.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
  public DbSet<Student> Students { get; set; } = null!;
}
