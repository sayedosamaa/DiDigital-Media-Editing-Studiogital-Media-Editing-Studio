using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module6.Validation;

/// <summary>Only the Owner and Publishers may export.</summary>
public class PermissionCheck : ExportCheck
{
    protected override void Verify(ExportRequest request)
    {
        var role = request.Project.GetRoleOf(request.User);

        if (role is ProjectRole.Owner or ProjectRole.Publisher)
            return;

        throw new PermissionDeniedException(
            $"{request.User.Name} ({role?.ToString() ?? "not a member"}) is not allowed to export");
    }
}
