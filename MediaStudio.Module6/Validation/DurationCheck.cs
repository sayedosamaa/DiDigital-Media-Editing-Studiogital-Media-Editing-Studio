using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Validation;

/// <summary>The project must not be longer than the preset allows.</summary>
public class DurationCheck : ExportCheck
{
    protected override void Verify(ExportRequest request)
    {
        var settings = request.Preset.CreateSettings(request.Project);

        if (settings.MaxDuration is not { } limit || request.MediaDuration <= limit)
            return;

        throw new InvalidOperationException(
            $"The project is {request.MediaDuration.TotalSeconds:F0} seconds long, " +
            $"but the {request.Preset.Name} preset allows at most {limit.TotalSeconds:F0} seconds");
    }
}
