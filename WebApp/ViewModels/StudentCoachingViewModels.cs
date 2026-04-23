using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.ViewModels;

public class StudentCoachingIndexViewModel
{
    public IReadOnlyList<StudentEnrollmentViewModel> Enrollments { get; set; } = [];
    public IReadOnlyList<StudentTaskViewModel> Tasks { get; set; } = [];
    public IReadOnlyList<StudentGameplaySubmissionViewModel> GameplaySubmissions { get; set; } = [];
    public IReadOnlyList<StudentRankProgressViewModel> RankProgress { get; set; } = [];
}

public class StudentEnrollmentViewModel
{
    public Guid Id { get; set; }
    public string Program { get; set; } = string.Empty;
    public string Game { get; set; } = string.Empty;
    public string Coach { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class StudentTaskViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public DateTime? DueAtUtc { get; set; }
    public IReadOnlyList<StudentTaskSubmissionViewModel> Submissions { get; set; } = [];
}

public class StudentTaskSubmissionViewModel
{
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CoachFeedback { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}

public class StudentGameplaySubmissionViewModel
{
    public Guid Id { get; set; }
    public string Program { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Feedback { get; set; }
    public string? ReviewVideoUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class StudentTaskSubmitViewModel
{
    public Guid TaskId { get; set; }
    public string TaskTitle { get; set; } = string.Empty;

    [Required]
    public string Notes { get; set; } = string.Empty;
}

public class StudentGameplayCreateViewModel
{
    [Required, Display(Name = "Enrollment")]
    public Guid EnrollmentId { get; set; }

    [Required, Url, Display(Name = "Video URL")]
    public string VideoUrl { get; set; } = string.Empty;

    [Required]
    public string Notes { get; set; } = string.Empty;

    public IReadOnlyList<SelectListItem> Enrollments { get; set; } = [];
}

public class StudentRankProgressViewModel
{
    public string Game { get; set; } = string.Empty;
    public string RankName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateOnly RecordedOn { get; set; }
}
