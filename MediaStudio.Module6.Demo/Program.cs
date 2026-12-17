using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
using MediaStudio.Module6.Presets;

// Module 6, stage 1: the three export presets (Strategy).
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

Console.WriteLine("=== Module 6, stage 1: export presets (Strategy) ===");
Console.WriteLine();

Show(promo, TimeSpan.FromSeconds(45));
Show(podcast, TimeSpan.FromMinutes(30));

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