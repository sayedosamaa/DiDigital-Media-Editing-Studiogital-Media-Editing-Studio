using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module2.Services;

/// <summary>
/// Everything the GUI can do with a project's assets.
/// </summary>
public interface IAssetService
{
    IReadOnlyList<IAsset> GetAssets(Project project);

    IAsset ImportAsset(Project project, string filePath);

    void RemoveAsset(Project project, Guid assetId);
}