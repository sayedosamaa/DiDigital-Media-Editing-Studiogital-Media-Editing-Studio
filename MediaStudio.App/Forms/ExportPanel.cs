using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;
using MediaStudio.Module6.Services;
using MediaStudio.Module6.Validation;

namespace MediaStudio.App.Forms;

/// <summary>
/// The "Export" tab (Module 6): pick a preset, queue an export and follow its jobs.
/// The panel is an Observer of every job it shows, so progress updates by itself.
/// The updates arrive on the export worker thread, so they are handed over to the
/// screen's thread with BeginInvoke.
/// </summary>
internal sealed class ExportPanel : UserControl, IObserver
{
    private readonly Project _project;
    private readonly IExportService _service;
    private readonly HashSet<ExportJob> _watched = new();

    private readonly ComboBox _preset = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly Label _presetInfo = Ui.Hint("", 820);
    private readonly ListView _jobs = Ui.Table(
        ("Preset", 90), ("Status", 90), ("Progress", 80),
        ("Step", 190), ("Requested by", 110), ("Started", 130));
    private readonly ProgressBar _bar = new() { Height = 18, Minimum = 0, Maximum = 100 };
    private readonly Label _details = new() { AutoSize = true, MaximumSize = new Size(820, 0) };
    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Success };

    public ExportPanel(Project project, IExportService service)
    {
        _project = project;
        _service = service;
        Dock = DockStyle.Fill;

        foreach (var preset in _service.Presets)
            _preset.Items.Add(new Choice<PresetKind>(preset.Kind, preset.Name));

        _preset.SelectedIndex = 0;
        _preset.SelectedIndexChanged += (_, _) => ShowPresetInfo();

        var export = Ui.PrimaryButton("Export");
        export.Click += (_, _) => RequestExport();

        var cancel = Ui.DangerButton("Cancel job");
        cancel.Click += (_, _) => WithSelectedJob(job => _service.Cancel(job), "Cancel requested");

        var retry = Ui.SecondaryButton("Retry");
        retry.Click += (_, _) => WithSelectedJob(job => _service.Retry(job), "Queued again");

        _jobs.SelectedIndexChanged += (_, _) => ShowDetails();

        var column = Ui.Column(
            Ui.Hint(
                "Only the Owner and Publishers can export. Social and Web need an approved " +
                "project (see the Review tab). Archive is always allowed.",
                820),
            Ui.Row(Ui.FieldLabel("Preset"), _preset, export),
            _presetInfo,
            Ui.Section("Export jobs"),
            _jobs,
            _bar,
            _details,
            Ui.Row(cancel, retry),
            _status);
        column.Padding = new Padding(8);
        Controls.Add(column);

        foreach (var job in _service.JobsOf(_project))
            Watch(job);

        // The length comes from the timeline, which can change in another tab.
        VisibleChanged += (_, _) =>
        {
            if (Visible)
                ShowPresetInfo();
        };

        ShowPresetInfo();
        RefreshView();
    }

    // ----- Actions -----

    private void RequestExport()
    {
        if (_preset.SelectedItem is not Choice<PresetKind> choice)
            return;

        ExportJob? job = null;
        if (Ui.Run(this, () => job = _service.Request(_project, choice.Value, this)))
        {
            Watch(job!);
            _status.Text = $"Queued: {job}";
        }

        RefreshView();
    }

    private void WithSelectedJob(Action<ExportJob> action, string done)
    {
        var job = Ui.Selected<ExportJob>(_jobs);
        if (job is null)
        {
            Ui.Info(this, "Select an export job first.", "Export");
            return;
        }

        if (Ui.Run(this, () => action(job)))
            _status.Text = $"{done}: {job}";

        RefreshView();
    }

    private void Watch(ExportJob job)
    {
        _watched.Add(job);
        job.Attach(this);
    }

    // ----- Observer: called on the export worker thread -----

    public void Update(ISubject subject)
    {
        // The tab's handle only exists once it has been shown.
        if (IsDisposed || !IsHandleCreated)
            return;

        try
        {
            BeginInvoke(new Action(RefreshView));
        }
        catch (InvalidOperationException)
        {
            // The window is closing.
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RefreshView();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var job in _watched)
                job.Detach(this);

            _watched.Clear();
        }

        base.Dispose(disposing);
    }

    // ----- Showing things -----

    private void ShowPresetInfo()
    {
        if (_preset.SelectedItem is not Choice<PresetKind> choice)
            return;

        var preset = PresetCatalog.Get(choice.Value);
        var settings = preset.CreateSettings(_project);
        var duration = _service.DurationOf(_project);
        var mb = preset.EstimateSizeBytes(settings, duration) / 1024.0 / 1024.0;

        _presetInfo.Text =
            $"{preset.Description}\n" +
            $"Output: {settings}   File: {preset.BuildFileName(_project)}   " +
            $"About {mb:F1} MB for {duration.TotalSeconds:F0} seconds";
    }

    private void RefreshView()
    {
        var selected = Ui.Selected<ExportJob>(_jobs);

        _jobs.BeginUpdate();
        _jobs.Items.Clear();
        foreach (var job in _service.JobsOf(_project).OrderByDescending(j => j.CreatedAt))
        {
            var item = new ListViewItem(new[]
            {
                job.Preset.Name,
                job.Status.ToString(),
                $"{job.Progress}%",
                job.CurrentStep,
                job.RequestedBy.Name,
                job.StartedAt?.ToString("T") ?? "-"
            })
            {
                Tag = job,
                Selected = job == selected
            };
            _jobs.Items.Add(item);
        }
        _jobs.EndUpdate();

        ShowDetails();
    }

    private void ShowDetails()
    {
        var job = Ui.Selected<ExportJob>(_jobs);
        if (job is null)
        {
            _bar.Value = 0;
            _details.ForeColor = Ui.Muted;
            _details.Text = "Select a job to see its details.";
            return;
        }

        _bar.Value = Math.Clamp(job.Progress, 0, 100);

        switch (job.Status)
        {
            case ExportJobStatus.Failed:
                _details.ForeColor = Ui.Danger;
                _details.Text = $"Failed: {job.ErrorMessage}";
                break;

            case ExportJobStatus.Completed when job.Summary is { } summary:
                var text = summary.Describe();
                foreach (var warning in summary.Warnings)
                    text += $"\nWarning: {warning}";

                _details.ForeColor = Ui.Success;
                _details.Text = text;
                break;

            default:
                _details.ForeColor = Ui.Muted;
                _details.Text = $"{job.Status}: {job.CurrentStep}";
                break;
        }
    }
}
