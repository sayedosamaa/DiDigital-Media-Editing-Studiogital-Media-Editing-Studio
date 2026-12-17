using MediaStudio.Core.Projects;
using MediaStudio.Module2.Importers;

namespace MediaStudio.Module2;

/// <summary>
/// Demo data: imports the sample files of a folder into the given projects, so the
/// Assets tab is not empty right after launch. Files that cannot be imported are skipped.
/// It lives in Module 2 because only Module 2 may add assets to a project.
/// </summary>
public static class AssetSeeder
{
    public static void Load(IEnumerable<Project> projects, string sampleFolder)
    {
        ArgumentNullException.ThrowIfNull(projects);

        if (!Directory.Exists(sampleFolder))
            return;

        var importers = new ImporterFactory();
        var files = Directory.GetFiles(sampleFolder).OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();

        foreach (var project in projects)
        {
            foreach (var file in files)
            {
                try
                {
                    project.AddAsset(importers.ImportFile(file));
                }
                catch (Exception ex) when (ex is InvalidOperationException or NotSupportedException
                                               or ArgumentException or IOException)
                {
                    // A broken sample file must never stop the app from starting.
                }
            }
        }
    }
}