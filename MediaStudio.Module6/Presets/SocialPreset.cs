using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Presets;

/// <summary>Strategy: short vertical video for social posts, capped at 90 seconds.</summary>
public class SocialPreset : IExportPreset
{
    public PresetKind Kind => PresetKind.Social;

    public string Name => "Social";

    public string Description => "Vertical 1080x1920 MP4 for short social posts (max 90 seconds)";

    public ExportSettings CreateSettings(Project project)
    {
        var max = TimeSpan.FromSeconds(90);

        if (project.Settings.IsAudioOnly)
            return new ExportSettings("mp3", 0, 0, 0, 0, 128, max, false);

        return new ExportSettings("mp4", 1080, 1920, 30, 8000, 128, max, false);
    }

    public long EstimateSizeBytes(ExportSettings settings, TimeSpan duration)
        => PresetMath.EstimateBytes(settings, duration);

    public string BuildFileName(Project project)
        => PresetMath.FileName(project, "social", CreateSettings(project).Container);
}
