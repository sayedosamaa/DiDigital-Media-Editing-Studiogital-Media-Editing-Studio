namespace MediaStudio.Module2.Importers;

/// <summary>One place that says which extensions belong to which media type.</summary>
public static class MediaExtensions
{
    // .webp is not listed: System.Drawing cannot read it, so it would pass validation and then fail.
    public static readonly string[] Image = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };
    public static readonly string[] Audio = { ".mp3", ".wav", ".aac", ".ogg", ".flac", ".m4a" };
    public static readonly string[] Video = { ".mp4", ".avi", ".mov", ".mkv", ".wmv", ".webm" };
    public static readonly string[] Text = { ".txt" };

    public static bool Matches(IEnumerable<string> extensions, string filePath)
        => extensions.Contains(Path.GetExtension(filePath), StringComparer.OrdinalIgnoreCase);
}