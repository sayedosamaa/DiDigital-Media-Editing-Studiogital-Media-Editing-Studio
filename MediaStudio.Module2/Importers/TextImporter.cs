using MediaStudio.Core.Assets;
using MediaStudio.Module2.Assets;
using MediaStudio.Module2.Metadata;

namespace MediaStudio.Module2.Importers;

public class TextImporter : AssetImporter
{
    private const int ExcerptLength = 120;

    public TextImporter() : this(new TextMetadataReader()) { }

    public TextImporter(IMetadataReader reader) : base(reader) { }

    public override bool CanImport(string filePath)
        => MediaExtensions.Matches(MediaExtensions.Text, filePath);

    protected override IAsset CreateAsset(
        string name, string filePath, long sizeBytes,
        IDictionary<string, string> metadata, TimeSpan? duration)
    {
        var excerpt = string.Join(" ", File.ReadLines(filePath).Take(3)).Trim();
        if (excerpt.Length > ExcerptLength)
            excerpt = excerpt[..ExcerptLength] + "...";

        return new TextAsset(name, filePath, sizeBytes, metadata, excerpt);
    }
}