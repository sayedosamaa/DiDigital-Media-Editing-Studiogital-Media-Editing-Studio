using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Presets;

internal static class PresetMath
{
    /// <summary>Size from the bitrates: (video + audio kbps) x seconds / 8.</summary>
    public static long EstimateBytes(ExportSettings settings, TimeSpan duration)
    {
        long bytesPerSecond = (settings.VideoBitrateKbps + settings.AudioBitrateKbps) * 1000L / 8;
        return (long)(bytesPerSecond * duration.TotalSeconds);
    }

    /// <summary>"Summer Promo" + "social" + "mp4" -> "Summer-Promo_social.mp4".</summary>
    public static string FileName(Project project, string tag, string container)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(project.Name
            .Select(c => char.IsWhiteSpace(c) || invalid.Contains(c) ? '-' : c)
            .ToArray());

        return $"{safe}_{tag}.{container}";
    }

    /// <summary>Video encoders need even width and height.</summary>
    public static int Even(double value) => (int)Math.Round(value / 2) * 2;
}
