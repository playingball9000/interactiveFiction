public interface IExaminable
{
    string displayName { get; set; }
    string adjective { get; set; }
    string description { get; set; }
    bool examined { get; set; }

    string GetDescription() => description;
}

public static class ExaminableExtensions
{
    public static string GetDisplayName(this IExaminable examinable)
    {
        return string.IsNullOrEmpty(examinable.adjective)
            ? examinable.displayName
            : examinable.adjective + " " + examinable.displayName;
    }
}