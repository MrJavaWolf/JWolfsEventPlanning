namespace JWolfsEventPlanning.Models;

public sealed class FigletFontCatalog
{
    public FigletFontCatalog(IWebHostEnvironment environment)
    {
        var fontDirectory = Path.Combine(environment.WebRootPath, "js", "figlet", "fonts");

        Fonts = Directory.Exists(fontDirectory)
            ? Directory.GetFiles(fontDirectory, "*.js")
                .Select(path => new
                {
                    Name = Path.GetFileNameWithoutExtension(path),
                    Height = GetHeight(path)
                })
                .Where(font => font.Name is not null)
                .DistinctBy(font => font.Name)
                .OrderBy(font => font.Height)
                .ThenBy(font => font.Name, StringComparer.OrdinalIgnoreCase)
                .Select(font => font.Name)
                .ToArray()
            : Array.Empty<string>();
    }

    public IReadOnlyList<string> Fonts { get; }

    private static int GetHeight(string path)
    {
        var header = File.ReadLines(path).FirstOrDefault();
        if (header is null)
        {
            return int.MaxValue;
        }

        const string figletHeader = "flf2a$";
        var markerIndex = header.IndexOf(figletHeader, StringComparison.Ordinal);
        if (markerIndex < 0)
        {
            return int.MaxValue;
        }

        var fields = header[(markerIndex + figletHeader.Length)..]
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return fields.Length > 0 && int.TryParse(fields[0], out var height)
            ? height
            : int.MaxValue;
    }
}
