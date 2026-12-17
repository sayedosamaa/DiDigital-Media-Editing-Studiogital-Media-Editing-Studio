using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Presets;

/// <summary>Strategy: web video, keeps the project's shape but never larger than 1920 on the long side.</summary>
public class WebPreset : IExportPreset
{
    public PresetKind Kind => PresetKind.Web;

    public string Name => "Web";

    public string Description => "WebM sized for the web (long side up to 1920, 5 Mbps)";

    public ExportSettings CreateSettings(Project project)
    {
        var s = project.Settings;

        if (s.IsAudioOnly)
            return new ExportSettings("mp3", 0, 0, 0, 0, 192, null, false);

        var scale = Math.Min(1.0, 1920.0 / Math.Max(s.Width, s.Height));
        return new ExportSettings(
            "webm",
            PresetMath.Even(s.Width * scale),
            PresetMath.Even(s.Height * scale),
            Math.Min(s.FrameRate, 60),
            5000, 192, null, false);
    }

    public long EstimateSizeBytes(ExportSettings settings, TimeSpan duration)
        => PresetMath.EstimateBytes(settings, duration);

    public string BuildFileName(Project project)
        => PresetMath.FileName(project, "web", CreateSettings(project).Container);
}
