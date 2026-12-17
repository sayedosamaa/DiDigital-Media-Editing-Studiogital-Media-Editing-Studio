using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;

namespace MediaStudio.Module6.Rendering;

public class ArchiveRenderer : ExportRenderer
{
    public ArchiveRenderer(int stepDelayMs = 400) : base(stepDelayMs)
    {
    }

    protected override string RenderLabel(ExportJob job)
        => job.Settings.IsAudioOnly ? "Rendering audio at full quality" : "Rendering at full quality";

    protected override string FinishLabel(ExportJob job)
        => $"Packaging {job.Project.Assets.Count} source asset(s)";

    /// <summary>The archive also contains the original files.</summary>
    protected override long ExtraBytes(ExportJob job)
        => job.Project.Assets.Sum(a => a.Metadata.SizeBytes);
}
