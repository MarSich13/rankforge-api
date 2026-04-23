using App.Domain;

namespace WebApp.Helpers;

public static class DisplayText
{
    public static string For(CoachingLevel value) => Translate(value.ToString());
    public static string For(EnrollmentStatus value) => Translate(value.ToString());
    public static string For(SubmissionStatus value) => Translate(value.ToString());

    private static string Translate(string value)
    {
        var lang = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
        if (lang != "et") return value;

        return value switch
        {
            nameof(CoachingLevel.Beginner) => "Algaja",
            nameof(CoachingLevel.Intermediate) => "Kesktase",
            nameof(CoachingLevel.Advanced) => "Edasijõudnu",
            nameof(EnrollmentStatus.Pending) => "Ootel",
            nameof(EnrollmentStatus.Active) => "Aktiivne",
            nameof(EnrollmentStatus.Completed) => "Lõpetatud",
            nameof(EnrollmentStatus.Cancelled) => "Tühistatud",
            nameof(SubmissionStatus.Submitted) => "Esitatud",
            nameof(SubmissionStatus.Reviewed) => "Üle vaadatud",
            nameof(SubmissionStatus.Accepted) => "Vastu võetud",
            nameof(SubmissionStatus.NeedsWork) => "Vajab tööd",
            _ => value
        };
    }
}
