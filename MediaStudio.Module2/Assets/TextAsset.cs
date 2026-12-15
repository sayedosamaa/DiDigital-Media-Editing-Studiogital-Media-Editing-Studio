using MediaStudio.Core.Assets;

namespace MediaStudio.Module2.Assets;

public sealed class TextAsset : AssetBase
{
    private readonly string _excerpt;

    public TextAsset(string name, string filePath, long sizeBytes, IDictionary<string, string> metadata, string excerpt)
        : base(name, filePath, sizeBytes, metadata)
        => _excerpt = excerpt;

    public override AssetType Type => AssetType.Text;

    public override string GetPreview()
        => $"Text, {Meta(MetadataKeys.Lines)} lines, {Meta(MetadataKeys.Words)} words\n{_excerpt}";
}
