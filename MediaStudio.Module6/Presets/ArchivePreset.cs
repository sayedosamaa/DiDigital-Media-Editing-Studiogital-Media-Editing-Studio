using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Presets;

/// <summary>Strategy: archive package, the project's own size and top quality, with the source assets inside.</summary>
public class ArchivePreset : IExportPreset
{
    public PresetKind Kind => PresetKind.Archive;

    public string Name => "Archive";

    public string Description => "ZIP package: full quality render plus the original assets";

    public ExportSettings CreateSettings(Project project)
    {
        var s = project.Settings;
        return new ExportSettingsBuilder()
            .Container("zip")
            .VideoSize(s.Width, s.Height, s.FrameRate)
            .VideoBitrate(s.IsAudioOnly ? 0 : 50000)
            .AudioBitrate(320)
            .WithSourceAssets()
            .Build();
    }

    /// <summary>Packaging adds about 5% on top of the render.</summary>
    public long EstimateSizeBytes(ExportSettings settings, TimeSpan duration)
        => (long)(PresetMath.EstimateBytes(settings, duration) * 1.05);

    public string BuildFileName(Project project)
        => PresetMath.FileName(project, "archive", CreateSettings(project).Container);
}
