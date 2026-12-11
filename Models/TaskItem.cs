using System.ComponentModel.DataAnnotations;
using Team_Project.Data;

namespace Team_Project.Models;


/// <summary>
/// Defines urgency levels used to sort and highlight user tasks.
/// </summary>
public enum TaskPriority
{
    Low,
    Medium,
    High
}

/// <summary>
/// Represents an individual user task stored in PostgreSQL and scoped to a single Identity account.
/// </summary>
public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    // Stored in UTC to satisfy PostgreSQL 'timestamp with time zone' requirements
    public DateTime? Deadline { get; set; }

    [StringLength(50)]
    public string Category { get; set; } = "General";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key tying the task strictly to the logged-in ASP.NET Core Identity user
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}