using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Validation;

/// <summary>How long a project's export will be.</summary>
public static class ProjectDuration
{
    /// <summary>A project with only images or text exports as a clip this long.</summary>
    public static readonly TimeSpan StillLength = TimeSpan.FromSeconds(10);

    /// <summary>The sum of the durations of its audio and video assets, or StillLength if there are none.</summary>
    public static TimeSpan Of(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);

        var total = TimeSpan.Zero;
        foreach (var asset in project.Assets)
            total += asset.Metadata.Duration ?? TimeSpan.Zero;

        return total > TimeSpan.Zero ? total : StillLength;
    }
}
