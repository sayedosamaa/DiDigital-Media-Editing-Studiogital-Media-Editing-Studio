using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;

namespace MediaStudio.Module6.Rendering;

/// <summary>
/// Template Method: Render() fixes the steps and their order for every export
/// (check the sources, render, mix audio, finish). Each preset's renderer only
/// fills in the parts that differ: step names, warnings and extra size.
/// </summary>
public abstract class ExportRenderer : IExportRenderer
{
    private readonly int _stepDelayMs;

    protected ExportRenderer(int stepDelayMs)
    {
        _stepDelayMs = stepDelayMs;
    }

    /// <summary>The template method: same steps, same order, for every preset.</summary>
    public ExportSummary Render(ExportJob job, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(job);

        var started = DateTime.Now;
        var warnings = new List<string>();

        Step(job, token, 10, "Checking the sources");
        CheckSources(job);

        Step(job, token, 40, RenderLabel(job));
        AddWarnings(job, warnings);

        Step(job, token, 70, "Mixing audio");
        Step(job, token, 90, FinishLabel(job));

        var bytes = job.Preset.EstimateSizeBytes(job.Settings, job.MediaDuration)
                    + ExtraBytes(job);

        return new ExportSummary(
            job.Preset.BuildFileName(job.Project),
            job.Settings,
            bytes,
            job.MediaDuration,
            DateTime.Now - started,
            warnings);
    }

    // ----- The parts each preset fills in -----

    /// <summary>Name of the main render step.</summary>
    protected abstract string RenderLabel(ExportJob job);

    /// <summary>Name of the last step.</summary>
    protected abstract string FinishLabel(ExportJob job);

    /// <summary>Hook: a preset can add warnings about what it changed.</summary>
    protected virtual void AddWarnings(ExportJob job, List<string> warnings)
    {
    }

    /// <summary>Hook: bytes added on top of the estimate (e.g. the packaged sources).</summary>
    protected virtual long ExtraBytes(ExportJob job) => 0;

    // ----- Steps shared by every preset -----

    private static void CheckSources(ExportJob job)
    {
        foreach (var asset in job.Project.Assets)
        {
            if (!File.Exists(asset.SourcePath))
                throw new InvalidOperationException($"Source file is missing: {asset.Name}");
        }
    }

    private void Step(ExportJob job, CancellationToken token, int percent, string name)
    {
        token.ThrowIfCancellationRequested();
        job.ReportProgress(percent, name);

        // Sleeps, but wakes up at once if the job is cancelled.
        if (_stepDelayMs > 0 && token.WaitHandle.WaitOne(_stepDelayMs))
            token.ThrowIfCancellationRequested();
    }
}
