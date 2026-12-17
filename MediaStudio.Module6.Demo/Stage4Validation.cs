using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Services;
using MediaStudio.Module6.Presets;
using MediaStudio.Module6.Validation;

namespace MediaStudio.Module6.Demo;

/// <summary>Stage 4: the chain of checks that every export request goes through.</summary>
public static class Stage4Validation
{
    public static void Run()
    {
        Console.WriteLine("=== Stage 4: export checks (Chain of Responsibility) ===");
        Console.WriteLine();

        var mona = new User { Name = "Mona", Email = "mona@studio.test" };
        var ahmed = new User { Name = "Ahmed", Email = "ahmed@studio.test" };
        var sara = new User { Name = "Sara", Email = "sara@studio.test" };
        var omar = new User { Name = "Omar", Email = "omar@studio.test" };

        var project = new ProjectBuilder()
            .WithName("Spring Launch")
            .OwnedBy(mona)
            .AddMember(ahmed, ProjectRole.Editor)
            .AddMember(sara, ProjectRole.Reviewer)
            .AddMember(omar, ProjectRole.Publisher)
            .WithSettings(ProjectSettings.Vertical1080)
            .Build();

        var assets = new AssetService(new ImporterFactory());
        var reviews = new ReviewService(new ReviewNotifier());

        // The chain: permission, then review status, then assets, then length.
        var chain = new PermissionCheck();
        chain.SetNext(new ReviewStatusCheck(p => reviews.GetReview(p).Status))
             .SetNext(new AssetsCheck())
             .SetNext(new DurationCheck());

        var min = TimeSpan.FromSeconds(45);

        Console.WriteLine("Project 'Spring Launch' is a draft with no assets:");
        Try(chain, project, ahmed, PresetKind.Social, min, "Social");
        Try(chain, project, omar, PresetKind.Social, min, "Social");
        Try(chain, project, omar, PresetKind.Archive, min, "Archive");

        Console.WriteLine();
        var notePath = Path.Combine(Path.GetTempPath(), "export-demo-note.txt");
        File.WriteAllText(notePath, "Notes for the export demo.");

        SessionManager.Instance.Login(ahmed);
        var asset = assets.ImportAsset(project, notePath);
        Console.WriteLine($"Ahmed imports: {asset.Describe()}");
        Console.WriteLine($"Length of a project with only a text file: {ProjectDuration.Of(project)}");
        Try(chain, project, omar, PresetKind.Archive, min, "Archive");
        Try(chain, project, omar, PresetKind.Web, min, "Web");

        Console.WriteLine();
        SessionManager.Instance.Login(ahmed);
        reviews.Submit(project, "Ready for review");
        SessionManager.Instance.Login(sara);
        reviews.Approve(project, "Looks good");
        Console.WriteLine($"Ahmed submits, Sara approves -> {reviews.GetReview(project).Status}");
        Try(chain, project, omar, PresetKind.Social, min, "Social, 45 s");
        Try(chain, project, omar, PresetKind.Social, TimeSpan.FromMinutes(5), "Social, 5 min");
        Try(chain, project, mona, PresetKind.Web, min, "Web");

        Console.WriteLine();
        File.Delete(notePath);
        Console.WriteLine("The source file was deleted from the disk:");
        Try(chain, project, omar, PresetKind.Web, min, "Web");

        SessionManager.Instance.Logout();
        Console.WriteLine();
    }

    private static void Try(
        ExportCheck chain,
        Project project,
        User user,
        PresetKind kind,
        TimeSpan duration,
        string label)
    {
        SessionManager.Instance.Login(user);
        var request = new ExportRequest(project, PresetCatalog.Get(kind), user, duration);
        var who = $"{user.Name} asks for {label}";

        try
        {
            chain.Check(request);
            Console.WriteLine($"  OK       {who}");
        }
        catch (PermissionDeniedException ex)
        {
            Console.WriteLine($"  DENIED   {who} -> {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  REFUSED  {who} -> {ex.Message}");
        }
    }
}
