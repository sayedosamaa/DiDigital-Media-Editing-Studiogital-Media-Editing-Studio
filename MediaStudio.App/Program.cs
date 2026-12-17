using MediaStudio.App.Forms;
using MediaStudio.Module1;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;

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

        // Module 2 demo data: sample picture, sound and text in the seeded project.
        AssetSeeder.Load(projects.GetAll(), Path.Combine(AppContext.BaseDirectory, "SampleMedia"));

        var accounts = new AccountService(users);

        // The GUI only ever sees the proxy, never ProjectService directly.
        IProjectService projectService =
            new ProjectServiceProxy(new ProjectService(projects, users, new ProjectTemplateDirector()));

        // Module 2: importing assets into a project.
        IAssetService assetService = new AssetService(new ImporterFactory());

        while (true)
        {
            using var login = new LoginForm(accounts);
            if (login.ShowDialog() != DialogResult.OK)
                return;

            using var main = new ProjectsForm(accounts, projectService, assetService);
            main.ShowDialog();
            if (!main.LoggedOut)
                return;
        }
    }
}