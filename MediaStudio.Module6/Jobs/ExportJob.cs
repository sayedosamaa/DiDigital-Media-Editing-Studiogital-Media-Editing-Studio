using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Jobs;

/// <summary>
/// One export request and where it stands. It is the Subject of the
/// Observer pattern: the GUI attaches to a job and hears every change.
/// Moves between statuses follow the Allowed table; anything else is refused.
/// </summary>
public class ExportJob : ISubject
{
    private static readonly Dictionary<ExportJobStatus, ExportJobStatus[]> Allowed = new()
    {
        [ExportJobStatus.Queued] = new[]
        {
            ExportJobStatus.Running,
            ExportJobStatus.Cancelled
        },
        [ExportJobStatus.Running] = new[]
        {
            ExportJobStatus.Completed,
            ExportJobStatus.Failed,
            ExportJobStatus.Cancelled
        },
        [ExportJobStatus.Failed] = new[] { ExportJobStatus.Queued },
        [ExportJobStatus.Cancelled] = new[] { ExportJobStatus.Queued },
        [ExportJobStatus.Completed] = Array.Empty<ExportJobStatus>()
    };

    private readonly List<IObserver> _observers = new();
    private readonly object _lock = new();

    public ExportJob(
        Project project,
        IExportPreset preset,
        User requestedBy,
        TimeSpan mediaDuration)
    {
        Project = project ?? throw new ArgumentNullException(nameof(project));
        Preset = preset ?? throw new ArgumentNullException(nameof(preset));
        RequestedBy = requestedBy ?? throw new ArgumentNullException(nameof(requestedBy));
        MediaDuration = mediaDuration;
        Settings = preset.CreateSettings(project);
    }

    public Guid Id { get; } = Guid.NewGuid();

    public Project Project { get; }

    public IExportPreset Preset { get; }

    public User RequestedBy { get; }

    public TimeSpan MediaDuration { get; }

    public ExportSettings Settings { get; }

    public DateTime CreatedAt { get; } = DateTime.Now;

    public ExportJobStatus Status { get; private set; } = ExportJobStatus.Queued;

    /// <summary>0 to 100.</summary>
    public int Progress { get; private set; }

    public string CurrentStep { get; private set; } = "Waiting";

    public string? ErrorMessage { get; private set; }

    public ExportSummary? Summary { get; private set; }

    public DateTime? StartedAt { get; private set; }

    public DateTime? FinishedAt { get; private set; }

    // ----- Moves between statuses -----

    public void Start() => Change(ExportJobStatus.Running, () =>
    {
        StartedAt = DateTime.Now;
        Progress = 0;
        CurrentStep = "Starting";
    });

    public void Complete(ExportSummary summary) => Change(ExportJobStatus.Completed, () =>
    {
        Summary = summary;
        Progress = 100;
        CurrentStep = "Done";
        FinishedAt = DateTime.Now;
    });

    public void Fail(string message) => Change(ExportJobStatus.Failed, () =>
    {
        ErrorMessage = message;
        CurrentStep = "Failed";
        FinishedAt = DateTime.Now;
    });

    public void Cancel() => Change(ExportJobStatus.Cancelled, () =>
    {
        CurrentStep = "Cancelled";
        FinishedAt = DateTime.Now;
    });

    /// <summary>Put a failed or cancelled job back in the queue to try again.</summary>
    public void Requeue() => Change(ExportJobStatus.Queued, () =>
    {
        Progress = 0;
        CurrentStep = "Waiting";
        ErrorMessage = null;
        Summary = null;
        StartedAt = null;
        FinishedAt = null;
    });

    public void ReportProgress(int percent, string step)
    {
        lock (_lock)
        {
            if (Status != ExportJobStatus.Running)
                throw new InvalidOperationException(
                    $"Progress can only change while running, not {Status}");

            Progress = Math.Clamp(percent, 0, 100);
            CurrentStep = step;
        }

        Notify();
    }

    private void Change(ExportJobStatus next, Action update)
    {
        lock (_lock)
        {
            if (!Allowed[Status].Contains(next))
                throw new InvalidOperationException(
                    $"A {Status} job cannot become {next}");

            update();
            Status = next;
        }

        Notify();
    }

    // ----- Observer: Subject side -----

    public void Attach(IObserver observer)
    {
        lock (_lock)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }
    }

    public void Detach(IObserver observer)
    {
        lock (_lock)
        {
            _observers.Remove(observer);
        }
    }

    public void Notify()
    {
        IObserver[] copy;
        lock (_lock)
        {
            copy = _observers.ToArray();
        }

        foreach (var observer in copy)
            observer.Update(this);
    }

    public override string ToString() => $"{Preset.Name} export of {Project.Name}";
}