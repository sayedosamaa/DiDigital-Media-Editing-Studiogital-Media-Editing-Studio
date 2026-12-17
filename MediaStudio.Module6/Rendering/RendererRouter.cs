using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Rendering;

/// <summary>Hands each job to the renderer that matches its preset.</summary>
public class RendererRouter : IExportRenderer
{
    private readonly Dictionary<PresetKind, IExportRenderer> _renderers;

    public RendererRouter(int stepDelayMs = 400)
    {
        _renderers = new Dictionary<PresetKind, IExportRenderer>
        {
            [PresetKind.Social] = new SocialRenderer(stepDelayMs),
            [PresetKind.Web] = new WebRenderer(stepDelayMs),
            [PresetKind.Archive] = new ArchiveRenderer(stepDelayMs)
        };
    }

    public ExportSummary Render(ExportJob job, CancellationToken token)
        => _renderers[job.Preset.Kind].Render(job, token);
}
