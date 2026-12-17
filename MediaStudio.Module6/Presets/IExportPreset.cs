using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Presets;

/// <summary>
/// Strategy: one export preset = one way to turn a project into output settings.
/// The export code only knows this interface, so a new preset never changes it.
/// </summary>
public interface IExportPreset
{
    PresetKind Kind { get; }

    string Name { get; }

    string Description { get; }

    /// <summary>Format, size and quality this preset produces for the project.</summary>
    ExportSettings CreateSettings(Project project);

    long EstimateSizeBytes(ExportSettings settings, TimeSpan duration);

    string BuildFileName(Project project);
}
