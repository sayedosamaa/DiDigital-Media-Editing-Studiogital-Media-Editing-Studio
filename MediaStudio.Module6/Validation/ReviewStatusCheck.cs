using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Projects;
using MediaStudio.Module5.Review;
using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Validation;

/// <summary>
/// Social and Web exports are for release, so the project must be approved first.
/// Archives are backups and are allowed in any status.
/// </summary>
public class ReviewStatusCheck : ExportCheck
{
    private readonly Func<Project, ReviewStatus> _statusOf;

    /// <param name="statusOf">Asks Module 5 for a project's review status.</param>
    public ReviewStatusCheck(Func<Project, ReviewStatus> statusOf)
    {
        _statusOf = statusOf ?? throw new ArgumentNullException(nameof(statusOf));
    }

    protected override void Verify(ExportRequest request)
    {
        if (request.Preset.Kind == PresetKind.Archive)
            return;

        var status = _statusOf(request.Project);
        if (status is ReviewStatus.Approved or ReviewStatus.Published)
            return;

        throw new InvalidOperationException(
            $"A {request.Preset.Name} export needs an approved project, " +
            $"but this one is {status.ToText()}");
    }
}