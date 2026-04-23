namespace WebApp.ViewModels;

public class HomeDashboardViewModel
{
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int ActivePrograms { get; set; }
    public int OpenTasks { get; set; }
    public int GameplayReviews { get; set; }
    public IReadOnlyList<string> RecentMessages { get; set; } = [];
}

public class AdminDashboardViewModel
{
    public int Users { get; set; }
    public int Games { get; set; }
    public int Programs { get; set; }
    public int ActiveEnrollments { get; set; }
}

public class AdminGameViewModel
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameEt { get; set; } = string.Empty;
    public int ProgramCount { get; set; }
}
