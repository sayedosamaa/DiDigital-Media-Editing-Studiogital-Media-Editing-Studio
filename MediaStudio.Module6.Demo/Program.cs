using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
using MediaStudio.Module6.Demo;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;

// Module 6 scenarios.
// Run: dotnet run --project MediaStudio.Module6.Demo

var mona = new User { Name = "Mona", Email = "mona@studio.test" };

var promo = new ProjectBuilder()
    .WithName("Summer Promo")
    .OwnedBy(mona)
    .WithSettings(ProjectSettings.Vertical1080)
    .Build();

var podcast = new ProjectBuilder()
    .WithName("Studio Podcast")
    .OwnedBy(mona)
    .WithSettings(ProjectSettings.AudioOnly)
    .Build();

// ---------- Stage 1: presets (Strategy) ----------
Console.WriteLine("=== Stage 1: export presets (Strategy) ===");
Console.WriteLine();

Show(promo, TimeSpan.FromSeconds(45));
Show(podcast, TimeSpan.FromMinutes(30));

// ---------- Stage 2: jobs (Observer) ----------
Console.WriteLine("=== Stage 2: export jobs (Observer) ===");
Console.WriteLine();

var socialPreset = PresetCatalog.Get(PresetKind.Social);
var exportJob = new ExportJob(promo, socialPreset, mona, TimeSpan.FromSeconds(45));
exportJob.Attach(new ConsoleProgressObserver());

Console.WriteLine($"Job: {exportJob}");
Refused("Complete a job that never started", () => exportJob.Complete(MakeSummary(exportJob)));

exportJob.Start();
exportJob.ReportProgress(30, "Rendering video");
exportJob.ReportProgress(70, "Mixing audio");
exportJob.Fail("Asset 'intro.mp4' is missing");
Refused("Report progress on a failed job", () => exportJob.ReportProgress(80, "x"));

Console.WriteLine("Retry:");
exportJob.Requeue();
exportJob.Start();
exportJob.ReportProgress(50, "Rendering video");
exportJob.ReportProgress(90, "Packaging");
exportJob.Complete(MakeSummary(exportJob));
Console.WriteLine($"Result: {exportJob.Summary!.Describe()}");
Refused("Cancel a finished job", () => exportJob.Cancel());

Console.WriteLine();
Console.WriteLine("Second job, cancelled while waiting:");
var webJob = new ExportJob(promo, PresetCatalog.Get(PresetKind.Web), mona, TimeSpan.FromSeconds(45));
webJob.Attach(new ConsoleProgressObserver());
webJob.Cancel();
Console.WriteLine();

Stage3Queue.Run(promo, mona);
Stage4Validation.Run();
Stage4Service.Run();
Stage5Builder.Run();

// ---------- helpers ----------
static void Show(Project project, TimeSpan duration)
{
    Console.WriteLine($"Project: {project.Name} ({project.Settings}), length {duration}");

    foreach (var preset in PresetCatalog.All)
    {
        var settings = preset.CreateSettings(project);
        var bytes = preset.EstimateSizeBytes(settings, duration);
        var mb = bytes / 1024.0 / 1024.0;
        var file = preset.BuildFileName(project);

        Console.WriteLine($"  [{preset.Name}] {settings}");
        Console.WriteLine($"      file: {file}  ~{mb:F1} MB");

        if (settings.MaxDuration is { } max && duration > max)
        {
            Console.WriteLine($"      ! too long for this preset: max {max.TotalSeconds:F0}s");
        }
    }

    Console.WriteLine();
}

static ExportSummary MakeSummary(ExportJob job)
{
    var bytes = job.Preset.EstimateSizeBytes(job.Settings, job.MediaDuration);

    return new ExportSummary(
        job.Preset.BuildFileName(job.Project),
        job.Settings,
        bytes,
        job.MediaDuration,
        TimeSpan.FromSeconds(2),
        Array.Empty<string>());
}

static void Refused(string what, Action action)
{
    try
    {
        action();
        Console.WriteLine($"  !! {what}: NOT refused (bug)");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"  refused: {what} -> {ex.Message}");
    }
}

// Observer: prints every change of a job. The GUI will do the same with a progress bar.
class ConsoleProgressObserver : IObserver
{
    public void Update(ISubject subject)
    {
        if (subject is not ExportJob job)
            return;

        var line = $"  [{job.Status}] {job.Progress}% {job.CurrentStep}";
        if (job.ErrorMessage is not null)
            line += $" - {job.ErrorMessage}";

        Console.WriteLine(line);
    }
}