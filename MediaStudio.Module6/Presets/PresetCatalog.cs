using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Presets;

/// <summary>The presets the app offers. The GUI lists these in a drop-down.</summary>
public static class PresetCatalog
{
    private static readonly IExportPreset[] _all =
    {
        new SocialPreset(),
        new WebPreset(),
        new ArchivePreset()
    };

    public static IReadOnlyList<IExportPreset> All => _all;

    public static IExportPreset Get(PresetKind kind) => _all.First(p => p.Kind == kind);
}
