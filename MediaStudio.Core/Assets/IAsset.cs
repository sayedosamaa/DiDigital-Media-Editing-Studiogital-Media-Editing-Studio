namespace MediaStudio.Core.Assets;

/// <summary>
/// Shared contract (owned by Module 2). Every imported file - image, audio, video or text -
/// is seen by the rest of the app only through this interface:
///   Module 3 puts it in the composition tree as a leaf,
///   Module 4 edits it, Module 6 exports it.
/// </summary>
public interface IAsset
{
    Guid Id { get; }

    string Name { get; }

    AssetType Type { get; }

    /// <summary>Full path of the source file on disk.</summary>
    string SourcePath { get; }

    AssetMetadata Metadata { get; }

    DateTime ImportedAt { get; }

    /// <summary>One-line summary for lists and previews, e.g. "Image 1920x1080 PNG, 240 KB".</summary>
    string Describe();
}
