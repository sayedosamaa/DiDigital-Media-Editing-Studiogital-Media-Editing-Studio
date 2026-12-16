using MediaStudio.Module2.Metadata;
using MediaStudio.Module2.Validation;


namespace MediaStudio.Module2.Importers;

/// <summary>
/// ABSTRACT FACTORY. One implementation per media type; each creates a whole
/// FAMILY of compatible products: importer + validator + metadata reader.
/// </summary>
public interface IMediaFactory
{
    /// <summary>Does this media family handle the given file (by extension)?</summary>
    bool Supports(string filePath);

    IImporter CreateImporter();

    IAssetValidator CreateValidator();

    IMetadataReader CreateMetadataReader();
}