using System.ComponentModel.DataAnnotations;
using App.Domain;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.ViewModels;

public class AdminProgramListItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Game { get; set; } = string.Empty;
    public string Coach { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Lessons { get; set; }
    public int Enrollments { get; set; }
}

public class AdminProgramFormViewModel
{
    public Guid Id { get; set; }

    [Required, Display(Name = "English title")]
    public string TitleEn { get; set; } = string.Empty;

    [Display(Name = "Estonian title")]
    public string TitleEt { get; set; } = string.Empty;

    [Display(Name = "Russian title")]
    public string TitleRu { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0, 9999)]
    public decimal Price { get; set; }

    [Required]
    public CoachingLevel Level { get; set; } = CoachingLevel.Beginner;

    [Required, Display(Name = "Game")]
    public Guid GameId { get; set; }

    [Required, Display(Name = "Coach")]
    public Guid CoachId { get; set; }

    public IReadOnlyList<SelectListItem> Games { get; set; } = [];
    public IReadOnlyList<SelectListItem> Coaches { get; set; } = [];
    public IReadOnlyList<SelectListItem> Levels { get; set; } = [];
}

public class AdminLessonListItemViewModel
{
    public Guid Id { get; set; }
    public Guid ProgramId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public DateTime? ScheduledAtUtc { get; set; }
}

public class AdminLessonFormViewModel
{
    public Guid Id { get; set; }

    [Required, Display(Name = "Program")]
    public Guid CoachingProgramId { get; set; }

    [Required, Display(Name = "English title")]
    public string TitleEn { get; set; } = string.Empty;

    [Display(Name = "Estonian title")]
    public string TitleEt { get; set; } = string.Empty;

    [Display(Name = "Russian title")]
    public string TitleRu { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Scheduled at UTC")]
    public DateTime? ScheduledAtUtc { get; set; }

    public IReadOnlyList<SelectListItem> Programs { get; set; } = [];
}

public class AdminEnrollmentListItemViewModel
{
    public Guid Id { get; set; }
    public string Student { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public string Coach { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class AdminEnrollmentIndexViewModel
{
    public string? Search { get; set; }
    public Guid? StudentId { get; set; }
    public Guid? ProgramId { get; set; }
    public EnrollmentStatus? Status { get; set; }
    public int TotalCount { get; set; }
    public int FilteredCount { get; set; }
    public IReadOnlyList<AdminEnrollmentListItemViewModel> Items { get; set; } = [];
    public IReadOnlyList<SelectListItem> Students { get; set; } = [];
    public IReadOnlyList<SelectListItem> Programs { get; set; } = [];
    public IReadOnlyList<SelectListItem> Statuses { get; set; } = [];
}

public class AdminEnrollmentFormViewModel
{
    public Guid Id { get; set; }

    [Required, Display(Name = "Student")]
    public Guid StudentId { get; set; }

    [Required, Display(Name = "Program")]
    public Guid CoachingProgramId { get; set; }

    [Required]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

    public IReadOnlyList<SelectListItem> Students { get; set; } = [];
    public IReadOnlyList<SelectListItem> Programs { get; set; } = [];
    public IReadOnlyList<SelectListItem> Statuses { get; set; } = [];
}
