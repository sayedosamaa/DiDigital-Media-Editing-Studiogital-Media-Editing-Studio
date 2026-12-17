using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;

namespace MediaStudio.Module6.Rendering;

/// <summary>
/// Pretends to render: goes through a few steps, reporting progress and
/// pausing a little on each one. No real codec is involved.
/// </summary>
public class SimulatedRenderer : IExportRenderer
{
    private readonly int _stepDelayMs;
    private readonly Func<ExportJob, string?>? _problem;

    /// <param name="stepDelayMs">How long each step takes.</param>
    /// <param name="problem">Optional: returns an error text to make a job fail.</param>
    public SimulatedRenderer(
        int stepDelayMs = 400,
        Func<ExportJob, string?>? problem = null)
    {
        _stepDelayMs = stepDelayMs;
        _problem = problem;
    }

    public ExportSummary Render(ExportJob job, CancellationToken token)
    {
        var started = DateTime.Now;
        var problem = _problem?.Invoke(job);

        foreach (var (percent, name) in StepsFor(job))
        {
            token.ThrowIfCancellationRequested();

            if (problem is not null && percent >= 70)
                throw new InvalidOperationException(problem);

            job.ReportProgress(percent, name);
            Pause(_stepDelayMs, token);
        }

        var bytes = job.Preset.EstimateSizeBytes(job.Settings, job.MediaDuration);

        return new ExportSummary(
            job.Preset.BuildFileName(job.Project),
            job.Settings,
            bytes,
            job.MediaDuration,
            DateTime.Now - started,
            Array.Empty<string>());
    }

    private static (int Percent, string Name)[] StepsFor(ExportJob job)
    {
        var rendering = job.Settings.IsAudioOnly ? "Rendering audio" : "Rendering video";
        var last = job.Settings.PackageSourceAssets ? "Packaging assets" : "Encoding";

        return new[]
        {
            (10, "Preparing"),
            (40, rendering),
            (70, "Mixing audio"),
            (90, last)
        };
    }

    /// <summary>Sleeps, but wakes up at once if the job is cancelled.</summary>
    private static void Pause(int milliseconds, CancellationToken token)
    {
        if (milliseconds > 0 && token.WaitHandle.WaitOne(milliseconds))
            token.ThrowIfCancellationRequested();
    }
}
