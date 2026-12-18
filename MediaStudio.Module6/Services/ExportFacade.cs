using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;
using MediaStudio.Module6.Validation;

namespace MediaStudio.Module6.Services;

/// <summary>
/// Facade: the one entry point for exports. The screen calls Request() and the facade checks the login,
/// measures the project, runs the chain of checks, creates the job and queues it.
/// Only the person who asked, or the project's Owner, may cancel or retry.
/// </summary>
public class ExportFacade : IExportService
{
    private readonly ExportQueue _queue;
    private readonly ExportCheck _checks;
    private readonly Func<Project, TimeSpan> _durationOf;

    public ExportFacade(
        ExportQueue queue,
        ExportCheck checks,
        Func<Project, TimeSpan>? durationOf = null)
    {
        _queue = queue ?? throw new ArgumentNullException(nameof(queue));
        _checks = checks ?? throw new ArgumentNullException(nameof(checks));
        _durationOf = durationOf ?? ProjectDuration.Of;
    }

    public IReadOnlyList<IExportPreset> Presets => PresetCatalog.All;

    public TimeSpan DurationOf(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);
        return _durationOf(project);
    }

    public IReadOnlyList<ExportJob> JobsOf(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);

        return _queue.Jobs.Where(j => j.Project.Id == project.Id).ToList();
    }

    public ExportJob Request(Project project, PresetKind kind, IObserver? observer = null)
    {
        ArgumentNullException.ThrowIfNull(project);

        var user = RequireLogin();
        var preset = PresetCatalog.Get(kind);
        var duration = _durationOf(project);

        _checks.Check(new ExportRequest(project, preset, user, duration));

        var job = new ExportJob(project, preset, user, duration);
        if (observer is not null)
            job.Attach(observer);

        _queue.Enqueue(job);
        return job;
    }

    public void Cancel(ExportJob job)
    {
        RequireOwnerOrRequester(job, "cancel");
        _queue.Cancel(job);
    }

    public void Retry(ExportJob job)
    {
        var user = RequireOwnerOrRequester(job, "retry");

        // The project may have changed since the job failed, so check again.
        _checks.Check(new ExportRequest(job.Project, job.Preset, user, job.MediaDuration));
        _queue.Retry(job);
    }

    // ----- Helpers -----

    private static User RequireLogin()
        => SessionManager.Instance.CurrentUser
           ?? throw new PermissionDeniedException("You must log in first");

    private static User RequireOwnerOrRequester(ExportJob job, string action)
    {
        ArgumentNullException.ThrowIfNull(job);

        var user = RequireLogin();
        var role = job.Project.GetRoleOf(user);

        if (job.RequestedBy.Id == user.Id || role == ProjectRole.Owner)
            return user;

        throw new PermissionDeniedException(
            $"{user.Name} is not allowed to {action} {job.RequestedBy.Name}'s export");
    }
}
