using MediaStudio.App.Forms;
using MediaStudio.Module1;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;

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

        while (true)
        {
            using var login = new LoginForm(accounts);
            if (login.ShowDialog() != DialogResult.OK)
                return;

            using var main = new ProjectsForm(accounts, projectService);
            main.ShowDialog();
            if (!main.LoggedOut)
                return;
        }
    }
}
