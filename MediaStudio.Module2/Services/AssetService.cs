using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;
using MediaStudio.Module2.Importers;

namespace MediaStudio.Module2.Services;

/// <summary>
/// Imports files into a project. Picks the right media family, validates the file,
/// imports it, and adds the asset to the project.
/// Only the Owner and Editors may change a project's assets (same rule as Module 1).
/// </summary>
public class AssetService : IAssetService
{
    private readonly ImporterFactory _importers;

    public AssetService(ImporterFactory importers)
    {
        _importers = importers ?? throw new ArgumentNullException(nameof(importers));
    }

    public IReadOnlyList<IAsset> GetAssets(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);

        var user = RequireLogin();
        if (!project.CanView(user))
            throw new PermissionDeniedException($"{user.Name} is not allowed to view this project's assets");

        return project.Assets;
    }

    public IAsset ImportAsset(Project project, string filePath)
    {
        ArgumentNullException.ThrowIfNull(project);
        RequireCanEdit(project, "import assets");

        var asset = _importers.ImportFile(filePath);
        project.AddAsset(asset);
        return asset;
    }

    public void RemoveAsset(Project project, Guid assetId)
    {
        ArgumentNullException.ThrowIfNull(project);
        RequireCanEdit(project, "remove assets");

        project.RemoveAsset(assetId);
    }

    // ----- Helpers -----

    private static User RequireLogin()
        => SessionManager.Instance.CurrentUser
           ?? throw new PermissionDeniedException("You must log in first");

    private static void RequireCanEdit(Project project, string action)
    {
        var user = RequireLogin();
        var role = project.GetRoleOf(user);

        if (role != ProjectRole.Owner && role != ProjectRole.Editor)
            throw new PermissionDeniedException(
                $"{user.Name} ({role?.ToString() ?? "not a member"}) is not allowed to {action}");
    }
}