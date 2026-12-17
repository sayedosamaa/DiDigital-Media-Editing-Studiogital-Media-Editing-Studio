using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Jobs;

namespace MediaStudio.Module6.Rendering;

/// <summary>Does the work of one export job.</summary>
public interface IExportRenderer
{
    /// <summary>
    /// Reports progress on the job while it works and returns the summary.
    /// Stops with OperationCanceledException when the token is cancelled.
    /// </summary>
    ExportSummary Render(ExportJob job, CancellationToken token);
}
