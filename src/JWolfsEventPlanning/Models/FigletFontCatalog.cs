namespace JWolfsEventPlanning.Models;

public sealed class FigletFontCatalog
{
    public FigletFontCatalog(IWebHostEnvironment environment)
    {
        var fontDirectory = Path.Combine(environment.WebRootPath, "js", "figlet", "fonts");

        Fonts = Directory.Exists(fontDirectory)
            ? Directory.GetFiles(fontDirectory, "*.js")
                .Select(Path.GetFileNameWithoutExtension)
                .Where(font => font is not null)
                .Cast<string>()
                .Distinct()
                .OrderBy(font => font)
                .ToArray()
            : Array.Empty<string>();
    }

    public IReadOnlyList<string> Fonts { get; }
}
