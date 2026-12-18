using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2.Services;
using MediaStudio.Module3.Services;
using MediaStudio.Module5.Services;
using MediaStudio.Module6.Services;

namespace MediaStudio.App.Forms;

/// <summary>
/// Dashboard: the projects the signed-in user can see.
/// </summary>
internal sealed class ProjectsForm : Form
{
    private readonly AccountService _accounts;
    private readonly IProjectService _projects;
    private readonly IAssetService _assets;
    private readonly IReviewService _reviews;
    private readonly IExportService _exports;
    private readonly ITimelineService _timelines;
    private readonly EditingSessions _editing;

    private readonly ListView _list = Ui.Table(
        ("Project", 220), ("Owner", 100), ("Your role", 190), ("Visibility", 90),
        ("Format", 170), ("Versions", 75), ("Last updated", 140));
    private readonly Label _summary = Ui.Hint("");

    public ProjectsForm(AccountService accounts, IProjectService projects, IAssetService assets, IReviewService reviews, IExportService exports,
                        ITimelineService timelines, EditingSessions editing)
    {
        _accounts = accounts;
        _projects = projects;
        _assets = assets;
        _reviews = reviews;
        _exports = exports;
        _timelines = timelines;
        _editing = editing;

        var user = SessionManager.Instance.CurrentUser!;
        Ui.ApplyFormDefaults(this, "Media Studio - Projects", new Size(1060, 600));
        MinimumSize = new Size(820, 450);

        var logout = Ui.SecondaryButton("Log out");
        logout.Click += (_, _) => LogOut();
        var (header, _, _) = Ui.Header("Projects", $"Signed in as {user.Name} ({user.Email})", logout);

        var create = Ui.PrimaryButton("New project");
        create.Click += (_, _) => CreateProject();
        var open = Ui.SecondaryButton("Open");
        open.Click += (_, _) => OpenSelected();
        var delete = Ui.DangerButton("Delete");
        delete.Click += (_, _) => DeleteSelected();
        var refresh = Ui.SecondaryButton("Refresh");
        refresh.Click += (_, _) => LoadProjects(Ui.Selected<Project>(_list));

        _list.DoubleClick += (_, _) => OpenSelected();
        _list.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) OpenSelected();
            if (e.KeyCode == Keys.Delete) DeleteSelected();
        };

        var body = Ui.Column(Ui.Row(create, open, delete, refresh), _list, _summary);
        Controls.Add(Ui.Page(header, body));

        LoadProjects();
    }

    public bool LoggedOut { get; private set; }

    private void LoadProjects(Project? select = null)
    {
        var user = SessionManager.Instance.CurrentUser!;
        IReadOnlyList<Project> projects = Array.Empty<Project>();
        if (!Ui.Run(this, () => projects = _projects.GetVisibleProjects()))
            return;

        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var project in projects.OrderByDescending(p => p.UpdatedAt))
        {
            var item = new ListViewItem(new[]
            {
                project.Name,
                project.Owner.Name,
                Ui.RoleText(project, user),
                project.Visibility.ToString(),
                project.Settings.ToString(),
                project.History.Versions.Count.ToString(),
                Ui.Date(project.UpdatedAt)
            })
            { Tag = project };

            _list.Items.Add(item);
            if (project == select)
                item.Selected = true;
        }
        _list.EndUpdate();

        _summary.Text = $"{projects.Count} project(s) visible to you. " +
                        "Public projects you are not a member of are read-only.";
    }

    private void CreateProject()
    {
        using var dialog = new NewProjectDialog(_projects);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.CreatedProject is null)
            return;

        LoadProjects(dialog.CreatedProject);
        Open(dialog.CreatedProject);
    }

    private void OpenSelected()
    {
        var project = Ui.Selected<Project>(_list);
        if (project is null)
        {
            Ui.Info(this, "Select a project first.", "Open project");
            return;
        }
        Open(project);
    }

    private void Open(Project project)
    {
        using var workspace = new ProjectWorkspaceForm(project, _projects, _accounts, _assets, _reviews, _exports, _timelines, _editing);
        workspace.ShowDialog(this);
        LoadProjects(project);
    }

    private void DeleteSelected()
    {
        var project = Ui.Selected<Project>(_list);
        if (project is null)
        {
            Ui.Info(this, "Select a project first.", "Delete project");
            return;
        }
        if (!Ui.Confirm(this, $"Delete \"{project.Name}\"? This cannot be undone.", "Delete project"))
            return;

        if (Ui.Run(this, () => _projects.DeleteProject(project)))
            LoadProjects();
    }

    private void LogOut()
    {
        _accounts.Logout();
        LoggedOut = true;
        Close();
    }
}