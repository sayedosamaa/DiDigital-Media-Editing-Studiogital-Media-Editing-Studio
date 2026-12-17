using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;

namespace MediaStudio.Module6.Rendering;

public class SocialRenderer : ExportRenderer
{
    public SocialRenderer(int stepDelayMs = 400) : base(stepDelayMs)
    {
    }

    protected override string RenderLabel(ExportJob job)
        => job.Settings.IsAudioOnly ? "Encoding MP3" : "Cropping to vertical and encoding MP4";

    protected override string FinishLabel(ExportJob job) => "Compressing for upload";

    protected override void AddWarnings(ExportJob job, List<string> warnings)
    {
        var source = job.Project.Settings;

        if (!source.IsAudioOnly && source.Height <= source.Width)
            warnings.Add("The project is not vertical: it is cropped to 9:16");
    }
}
