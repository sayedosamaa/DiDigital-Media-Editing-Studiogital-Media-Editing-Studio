using MediaStudio.Core.Accounts;
using MediaStudio.Core.Observers;
using MediaStudio.Core.Projects;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Presets;
using MediaStudio.Module6.Rendering;

namespace MediaStudio.Module6.Demo;

/// <summary>Stage 3: the queue runs jobs one after another on a background thread.</summary>
public static class Stage3Queue
{
    public static void Run(Project project, User user)
    {
        Console.WriteLine("=== Stage 3: export queue (background worker) ===");
        Console.WriteLine();

        // The renderer fails the Archive job until we "fix the problem".
        var failArchive = true;
        var renderer = new SimulatedRenderer(
            stepDelayMs: 150,
            problem: j => (failArchive && j.Preset.Kind == PresetKind.Archive)
                ? "Disk is full"
                : null);

        using var queue = new ExportQueue(renderer);

        var social = NewJob(project, user, PresetKind.Social);
        var web = NewJob(project, user, PresetKind.Web);
        var archive = NewJob(project, user, PresetKind.Archive);
        var late = NewJob(project, user, PresetKind.Web);

        Console.WriteLine($"Main thread is {Environment.CurrentManagedThreadId}");
        queue.Enqueue(social);
        queue.Enqueue(web);
        queue.Enqueue(archive);
        queue.Enqueue(late);

        Console.WriteLine("Cancel the last job while it is still waiting:");
        queue.Cancel(late);

        queue.WaitForAll();
        Console.WriteLine();
        Console.WriteLine($"Archive: {archive.Status} - {archive.ErrorMessage}");

        Console.WriteLine("Fix the problem and retry the archive:");
        failArchive = false;
        queue.Retry(archive);
        queue.WaitForAll();

        Console.WriteLine();
        Console.WriteLine("Cancel a job while it is running:");
        var slow = NewJob(project, user, PresetKind.Web);
        queue.Enqueue(slow);
        Thread.Sleep(250);
        queue.Cancel(slow);
        queue.WaitForAll();

        Console.WriteLine();
        Console.WriteLine("All jobs:");
        foreach (var item in queue.Jobs)
        {
            Console.WriteLine($"  {item} -> {item.Status}");
        }

        Console.WriteLine();
    }

    private static ExportJob NewJob(Project project, User user, PresetKind kind)
    {
        var job = new ExportJob(
            project,
            PresetCatalog.Get(kind),
            user,
            TimeSpan.FromSeconds(45));

        job.Attach(new LiveObserver());
        return job;
    }

    /// <summary>Prints every change, and on which thread it happened.</summary>
    private class LiveObserver : IObserver
    {
        public void Update(ISubject subject)
        {
            if (subject is not ExportJob job)
                return;

            var thread = Environment.CurrentManagedThreadId;
            var name = job.Preset.Name;

            Console.WriteLine(
                $"  {name,-8} [{job.Status}] {job.Progress}% {job.CurrentStep} (thread {thread})");
        }
    }
}