using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Validation;

/// <summary>The project must have assets, and their files must still exist.</summary>
public class AssetsCheck : ExportCheck
{
    protected override void Verify(ExportRequest request)
    {
        var assets = request.Project.Assets;

        if (assets.Count == 0)
            throw new InvalidOperationException("The project has no assets to export");

        foreach (var asset in assets)
        {
            if (!File.Exists(asset.SourcePath))
                throw new InvalidOperationException(
                    $"The source file of '{asset.Name}' is missing");
        }
    }
}
