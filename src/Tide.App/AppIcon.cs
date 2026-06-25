namespace Tide.App;

internal static class AppIcon
{
    private static readonly string[] CandidatePaths =
    [
        Path.Combine(AppContext.BaseDirectory, "Assets", "Tide.ico"),
        Path.Combine(AppContext.BaseDirectory, "Tide.ico")
    ];

    public static bool TryGetIconPath(out string path)
    {
        path = CandidatePaths.FirstOrDefault(File.Exists) ?? CandidatePaths[0];
        return File.Exists(path);
    }
}
