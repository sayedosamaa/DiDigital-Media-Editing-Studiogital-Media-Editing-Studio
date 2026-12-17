using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Jobs;

/// <summary>What a finished export produced.</summary>
public record ExportSummary(
    string FileName,
    ExportSettings Settings,
    long SizeBytes,
    TimeSpan MediaDuration,
    TimeSpan RenderTime,
    IReadOnlyList<string> Warnings)
{
    public string Describe()
    {
        var mb = SizeBytes / 1024.0 / 1024.0;
        var text = $"{FileName} - {Settings}, ~{mb:F1} MB";
        text += $", rendered in {RenderTime.TotalSeconds:F1}s";
        text += $", {Warnings.Count} warning(s)";
        return text;
    }
}
