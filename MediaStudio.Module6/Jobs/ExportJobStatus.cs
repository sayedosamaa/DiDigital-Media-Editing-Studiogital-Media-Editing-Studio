using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Jobs;

public enum ExportJobStatus
{
    Queued,
    Running,
    Completed,
    Failed,
    Cancelled
}
