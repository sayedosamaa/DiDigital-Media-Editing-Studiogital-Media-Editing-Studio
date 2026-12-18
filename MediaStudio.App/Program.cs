using MediaStudio.App.Forms;
using MediaStudio.Module1;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;
using MediaStudio.Module3.Services;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Services;
using MediaStudio.Module6.Jobs;
using MediaStudio.Module6.Rendering;
using MediaStudio.Module6.Services;
using MediaStudio.Module6.Validation;

namespace MediaStudio.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(e.Exception.Message, "Unexpected error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // Composition root: everything is created once here and passed to the forms.
        var users = new UserRepository();
        var projects = new ProjectRepository();
        SeedData.Load(users, projects);

        var accounts = new AccountService(users);

        // The GUI only ever sees the proxy, never ProjectService directly.
        IProjectService projectService =
            new ProjectServiceProxy(new ProjectService(projects, users, new ProjectTemplateDirector()));

        // Module 2: importing assets into a project.
        IAssetService assetService = new AssetService(new ImporterFactory());

        // Module 3: one timeline per project, kept for the whole run.
        ITimelineService timelineService = new TimelineService();

        // Module 4: one editing session (edits + undo/redo) per project.
        var editingSessions = new EditingSessions();

        // Module 5: review workflow; the notifier observes every project's review.
        IReviewService reviewService = new ReviewService(new ReviewNotifier());

        // Module 6: export presets, checks and a background queue.
        using var exportQueue = new ExportQueue(new RendererRouter());
        var exportChecks = new PermissionCheck();
        exportChecks.SetNext(new ReviewStatusCheck(p => reviewService.GetReview(p).Status))
                    .SetNext(new AssetsCheck())
                    .SetNext(new DurationCheck());
        // The export length is the timeline length; a project with no clips falls back to its assets.
        IExportService exportService = new ExportFacade(exportQueue, exportChecks, project =>
        {
            var timeline = timelineService.DurationOf(project);
            return timeline > TimeSpan.Zero ? timeline : ProjectDuration.Of(project);
        });

        while (true)
        {
            using var login = new LoginForm(accounts);
            if (login.ShowDialog() != DialogResult.OK)
                return;

            using var main = new ProjectsForm(accounts, projectService, assetService, reviewService, exportService,
                                             timelineService, editingSessions);
            main.ShowDialog();
            if (!main.LoggedOut)
                return;
        }
    }
}