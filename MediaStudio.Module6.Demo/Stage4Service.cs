using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Services;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;
using MediaStudio.Module6.Rendering;
using MediaStudio.Module6.Services;
using MediaStudio.Module6.Validation;

namespace MediaStudio.Module6.Demo;

/// <summary>Stage 4b: the export service, with the real checks and the Template Method renderers.</summary>
public static class Stage4Service
{
    public static void Run()
    {
        Console.WriteLine("=== Stage 4b: export service (Template Method) ===");
        Console.WriteLine();

        var mona = new User { Name = "Mona", Email = "mona@studio.test" };
        var ahmed = new User { Name = "Ahmed", Email = "ahmed@studio.test" };
        var sara = new User { Name = "Sara", Email = "sara@studio.test" };
        var omar = new User { Name = "Omar", Email = "omar@studio.test" };

        var spring = new ProjectBuilder()
            .WithName("Spring Launch")
            .OwnedBy(mona)
            .AddMember(ahmed, ProjectRole.Editor)
            .AddMember(sara, ProjectRole.Reviewer)
            .AddMember(omar, ProjectRole.Publisher)
            .WithSettings(ProjectSettings.Vertical1080)
            .Build();

        var wide = new ProjectBuilder()
            .WithName("Wide Promo")
            .OwnedBy(mona)
            .AddMember(omar, ProjectRole.Publisher)
            .WithSettings(new ProjectSettings(3840, 2160, 30))
            .Build();

        var assets = new AssetService(new ImporterFactory());
        var reviews = new ReviewService(new ReviewNotifier());

        var chain = new PermissionCheck();
        chain.SetNext(new ReviewStatusCheck(p => reviews.GetReview(p).Status))
             .SetNext(new AssetsCheck())
             .SetNext(new DurationCheck());

        using var queue = new ExportQueue(new RendererRouter(stepDelayMs: 150));
        IExportService service = new ExportService(queue, chain);

        var notePath = Path.Combine(Path.GetTempPath(), "export-demo-note.txt");
        File.WriteAllText(notePath, "Notes for the export demo.");

        SessionManager.Instance.Login(ahmed);
        assets.ImportAsset(spring, notePath);
        SessionManager.Instance.Login(mona);
        assets.ImportAsset(wide, notePath);

        Console.WriteLine("Spring Launch (draft, one text file imported):");
        Ask(service, queue, spring, ahmed, PresetKind.Social);
        Ask(service, queue, spring, omar, PresetKind.Archive);
        Ask(service, queue, spring, omar, PresetKind.Social);

        SessionManager.Instance.Login(ahmed);
        reviews.Submit(spring, "Ready");
        SessionManager.Instance.Login(sara);
        reviews.Approve(spring, "Good");
        Console.WriteLine();
        Console.WriteLine("Spring Launch is approved now:");
        Ask(service, queue, spring, omar, PresetKind.Social);

        SessionManager.Instance.Login(mona);
        reviews.Submit(wide, "Ready");
        reviews.Approve(wide, "Good");
        Console.WriteLine();
        Console.WriteLine("Wide Promo (4K, approved):");
        Ask(service, queue, wide, omar, PresetKind.Social);
        Ask(service, queue, wide, omar, PresetKind.Web);

        Console.WriteLine();
        Console.WriteLine("Two archives queued, the source file deleted while they wait:");
        SessionManager.Instance.Login(omar);
        var first = service.Request(spring, PresetKind.Archive, new StatusObserver("first "));
        var second = service.Request(spring, PresetKind.Archive, new StatusObserver("second"));
        Thread.Sleep(350);
        File.Delete(notePath);
        queue.WaitForAll();

        Console.WriteLine("  Omar retries the failed job:");
        try
        {
            service.Retry(second);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"    REFUSED - {ex.Message}");
        }

        Console.WriteLine("  Ahmed cancels Omar's job:");
        SessionManager.Instance.Login(ahmed);
        try
        {
            service.Cancel(first);
        }
        catch (PermissionDeniedException ex)
        {
            Console.WriteLine($"    DENIED  - {ex.Message}");
        }

        SessionManager.Instance.Logout();
        Console.WriteLine();
    }

    private static void Ask(
        IExportService service,
        ExportQueue queue,
        Project project,
        User user,
        PresetKind kind)
    {
        SessionManager.Instance.Login(user);
        Console.WriteLine($"  {user.Name} asks for {kind}");

        try
        {
            var job = service.Request(project, kind, new StatusObserver(kind.ToString()));
            queue.WaitForAll();

            if (job.Summary is { } summary)
            {
                Console.WriteLine($"    result: {summary.Describe()}");
                foreach (var warning in summary.Warnings)
                    Console.WriteLine($"    warning: {warning}");
            }
        }
        catch (PermissionDeniedException ex)
        {
            Console.WriteLine($"    DENIED  - {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"    REFUSED - {ex.Message}");
        }
    }

    /// <summary>Prints each time a job changes status.</summary>
    private class StatusObserver : IObserver
    {
        private readonly string _label;
        private ExportJobStatus? _last;

        public StatusObserver(string label)
        {
            _label = label;
        }

        public void Update(ISubject subject)
        {
            if (subject is not ExportJob job || job.Status == _last)
                return;

            _last = job.Status;

            var line = $"    {_label,-8} {job.Status}";
            if (job.ErrorMessage is not null)
                line += $" - {job.ErrorMessage}";

            Console.WriteLine(line);
        }
    }
}
