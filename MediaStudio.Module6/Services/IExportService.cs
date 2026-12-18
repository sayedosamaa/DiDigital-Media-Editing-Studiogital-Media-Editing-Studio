using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Services;

/// <summary>Everything the GUI can do with exports. Acts as the logged-in user.</summary>
public interface IExportService
{
    IReadOnlyList<IExportPreset> Presets { get; }

    IReadOnlyList<ExportJob> JobsOf(Project project);

    /// <summary>How long the project will be when exported.</summary>
    TimeSpan DurationOf(Project project);

    /// <summary>Checks the request and queues a job. The observer hears the job from its start.</summary>
    ExportJob Request(Project project, PresetKind kind, IObserver? observer = null);

    void Cancel(ExportJob job);

    void Retry(ExportJob job);
}
