
using MediaStudio.App.Forms;
using MediaStudio.Module1;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;
using MediaStudio.Module5.Notifications;
using MediaStudio.Module5.Services;

namespace MediaStudio.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(
                e.Exception.Message,
                "Unexpected error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

        // Composition root
        var users = new UserRepository();
        var projects = new ProjectRepository();
        SeedData.Load(users, projects);

        // Module 2 demo data
        AssetSeeder.Load(
            projects.GetAll(),
            Path.Combine(AppContext.BaseDirectory, "SampleMedia"));

        var accounts = new AccountService(users);

        // Module 1: Project service with Proxy
        IProjectService projectService =
            new ProjectServiceProxy(
                new ProjectService(
                    projects,
                    users,
                    new ProjectTemplateDirector()));

        // Module 2: Asset service
        IAssetService assetService =
            new AssetService(new ImporterFactory());

        // Module 5: Review workflow
        IReviewService reviewService =
            new ReviewService(new ReviewNotifier());

        while (true)
        {
            using var login = new LoginForm(accounts);

            if (login.ShowDialog() != DialogResult.OK)
                return;

            using var main = new ProjectsForm(
                accounts,
                projectService,
                assetService,
                reviewService);

            main.ShowDialog();

            if (!main.LoggedOut)
                return;
        }
    }
}
