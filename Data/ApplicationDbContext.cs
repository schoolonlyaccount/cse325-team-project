using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using Team_Project.Models;

namespace Team_Project.Data;

/// <summary>
/// Entity Framework Core database context combining ASP.NET Core Identity tables
/// with user-scoped task management entities.
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

}
