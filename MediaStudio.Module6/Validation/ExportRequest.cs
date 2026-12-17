using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Validation;

/// <summary>Everything the checks need to know about one export request.</summary>
public record ExportRequest(
    Project Project,
    IExportPreset Preset,
    User User,
    TimeSpan MediaDuration);
