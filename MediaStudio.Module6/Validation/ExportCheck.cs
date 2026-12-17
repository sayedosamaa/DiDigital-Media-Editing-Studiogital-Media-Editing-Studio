using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Validation;

/// <summary>
/// Chain of Responsibility: one link of the chain. Each check looks at the
/// request for one thing only: it either refuses (by throwing) or hands the
/// request on to the next check.
/// </summary>
public abstract class ExportCheck
{
    private ExportCheck? _next;

    /// <summary>Sets the check that runs after this one and returns it, so calls can be chained.</summary>
    public ExportCheck SetNext(ExportCheck next)
    {
        _next = next;
        return next;
    }

    /// <summary>Runs this check, then the rest of the chain. Throws when the export must be refused.</summary>
    public void Check(ExportRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Verify(request);
        _next?.Check(request);
    }

    protected abstract void Verify(ExportRequest request);
}
