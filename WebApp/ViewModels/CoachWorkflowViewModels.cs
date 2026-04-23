using System.ComponentModel.DataAnnotations;
using App.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.ViewModels;

public class CoachSubmissionListItemViewModel
{
    public Guid Id { get; set; }
    public string Student { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Feedback { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CoachSubmissionsIndexViewModel
{
    public SubmissionStatus? Status { get; set; }
    public string? Search { get; set; }
    public int TotalCount { get; set; }
    public int FilteredCount { get; set; }
    public IReadOnlyList<SelectListItem> Statuses { get; set; } = [];
    public IReadOnlyList<CoachSubmissionListItemViewModel> Items { get; set; } = [];
}

public class CoachReviewFormViewModel
{
    public Guid SubmissionId { get; set; }
    public string Student { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Reviewed;

    [Required]
    public string Feedback { get; set; } = string.Empty;

    [Display(Name = "Review video URL")]
    public string? ReviewVideoUrl { get; set; }

    public IReadOnlyList<SelectListItem> Statuses { get; set; } = [];
}

public class CoachTaskListItemViewModel
{
    public Guid Id { get; set; }
    public string Student { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime? DueAtUtc { get; set; }
    public int Submissions { get; set; }
    public IReadOnlyList<CoachTaskSubmissionViewModel> SubmissionItems { get; set; } = [];
}

public class CoachTaskSubmissionViewModel
{
    public Guid Id { get; set; }
    public string TaskTitle { get; set; } = string.Empty;
    public string Student { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CoachFeedback { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CoachTaskSubmissionReviewViewModel
{
    public Guid SubmissionId { get; set; }
    public string Student { get; set; } = string.Empty;
    public string TaskTitle { get; set; } = string.Empty;
    public string StudentNotes { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; }
    public SubmissionStatus Status { get; set; } = SubmissionStatus.Reviewed;

    [Required]
    public string CoachFeedback { get; set; } = string.Empty;

    public IReadOnlyList<SelectListItem> Statuses { get; set; } = [];
}

public class CoachTasksIndexViewModel
{
    public IReadOnlyList<CoachTaskListItemViewModel> Items { get; set; } = [];
}

public class CoachTaskFormViewModel
{
    public Guid Id { get; set; }

    [Required, Display(Name = "Student enrollment")]
    public Guid EnrollmentId { get; set; }

    [Required, Display(Name = "English title")]
    public string TitleEn { get; set; } = string.Empty;

    [Display(Name = "Estonian title")]
    public string TitleEt { get; set; } = string.Empty;

    [Display(Name = "Russian title")]
    public string TitleRu { get; set; } = string.Empty;

    [Required]
    public string Instructions { get; set; } = string.Empty;

    [Display(Name = "Due at UTC")]
    public DateTime? DueAtUtc { get; set; }

    public IReadOnlyList<SelectListItem> Enrollments { get; set; } = [];
}

public class CoachRankProgressIndexViewModel
{
    public IReadOnlyList<CoachRankProgressItemViewModel> Items { get; set; } = [];
}

public class CoachRankProgressItemViewModel
{
    public string Student { get; set; } = string.Empty;
    public string Game { get; set; } = string.Empty;
    public string RankName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateOnly RecordedOn { get; set; }
}

public class CoachRankProgressFormViewModel
{
    [Required, Display(Name = "Student and game")]
    public string StudentGameKey { get; set; } = string.Empty;

    [Required, Display(Name = "Rank")]
    public string RankName { get; set; } = string.Empty;

    [Range(0, 10000)]
    public int Rating { get; set; }

    [Display(Name = "Recorded on")]
    public DateOnly RecordedOn { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public IReadOnlyList<SelectListItem> StudentGames { get; set; } = [];
}
