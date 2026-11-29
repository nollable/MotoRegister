namespace MotoRegister.Infrastructure.Persistence;

public static class LikePattern
{
    public static string Contains(string input)
    {
        var escaped = input.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");

        return $"%{escaped}%";
    }
}
