using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;

namespace MediaStudio.Module6.Rendering;

public class WebRenderer : ExportRenderer
{
    public WebRenderer(int stepDelayMs = 400) : base(stepDelayMs)
    {
    }

    protected override string RenderLabel(ExportJob job)
        => job.Settings.IsAudioOnly ? "Encoding MP3" : "Encoding WebM";

    protected override string FinishLabel(ExportJob job) => "Optimizing for streaming";

    protected override void AddWarnings(ExportJob job, List<string> warnings)
    {
        var source = job.Project.Settings;
        var output = job.Settings;

        if (!output.IsAudioOnly && (source.Width != output.Width || source.Height != output.Height))
            warnings.Add(
                $"Scaled down from {source.Width}x{source.Height} to {output.Width}x{output.Height}");
    }
}
