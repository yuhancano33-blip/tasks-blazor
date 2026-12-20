using System.ComponentModel.DataAnnotations;

namespace TasksBlazor.Models;

// Mirrors the contracts of https://github.com/yuhancano33-blip/tasks-api

public enum TaskState
{
    Pending,
    InProgress,
    Done
}

public sealed record AuthResponse(string Token, DateTime ExpiresAt, string Email);

public sealed record TaskItem(
    int Id,
    string Title,
    string? Description,
    TaskState State,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

public sealed record CreateTaskRequest(string Title, string? Description, DateTime? DueDate);

public sealed record UpdateTaskRequest(string Title, string? Description, DateTime? DueDate, TaskState State);

/// <summary>Form model for sign in and sign up, validated with data annotations.</summary>
public sealed class CredentialsModel
{
    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your password.")]
    [MinLength(8, ErrorMessage = "Use at least 8 characters.")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Form model for a new task.</summary>
public sealed class NewTaskModel
{
    [Required(ErrorMessage = "Write what you need to do.")]
    [MaxLength(200, ErrorMessage = "Keep the title under 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }
}
