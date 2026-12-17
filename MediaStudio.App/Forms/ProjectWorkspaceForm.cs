using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Accounts;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2.Services;
using MediaStudio.Module3.Composite;
using MediaStudio.Module5.Services;
using MediaStudio.Module6.Services;

namespace MediaStudio.App.Forms;

/// <summary>
/// One project's workspace: details, members, versions, assets, timeline and review.
/// Every button goes through IProjectService (the permission proxy), so buttons stay
/// enabled for every role and the proxy decides what is allowed.
/// </summary>
internal sealed class ProjectWorkspaceForm : Form
{
    private readonly Project _project;
    private readonly IProjectService _service;
    private readonly AccountService _accounts;
    private readonly IAssetService _assets;
    private readonly IReviewService _reviews;
    private readonly IExportService _exports;

    private readonly Label _title;
    private readonly Label _subtitle;
    private readonly Label _banner = new()
    {
        AutoSize = false,
        Height = 40,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(12, 0, 12, 0),
        Margin = new Padding(0, 0, 0, 10),
        AutoEllipsis = true
    };
    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Success, Margin = new Padding(0, 8, 0, 0) };

    // Details
    private readonly TextBox _name = new();
    private readonly TextBox _description = new() { Multiline = true, Height = 90, ScrollBars = ScrollBars.Vertical };
    private readonly ComboBox _visibility = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly Label _format = new() { AutoSize = true };
    private readonly Label _dates = Ui.Hint("");

    // Members
    private readonly ListView _members = Ui.Table(("Name", 150), ("Email", 220), ("Role", 110), ("Joined", 160));
    private readonly ComboBox _newMemberEmail = new()
    {
        Width = 230,
        DropDownStyle = ComboBoxStyle.DropDown,
        AutoCompleteMode = AutoCompleteMode.SuggestAppend,
        AutoCompleteSource = AutoCompleteSource.ListItems
    };
    private readonly ComboBox _newMemberRole = RoleCombo();
    private readonly ComboBox _changeRole = RoleCombo();

    // Versions
    private readonly ListView _versions = Ui.Table(("Version", 80), ("Label", 260), ("Saved by", 120), ("Saved at", 160));
    private readonly TextBox _versionLabel = new() { Width = 260, PlaceholderText = "Label, e.g. new title" };

    // Timeline (Module 3) and Editor (Module 4) work on the same scene
    private readonly Scene _scene = BuildSampleScene();

    public ProjectWorkspaceForm(Project project, IProjectService service, AccountService accounts, IAssetService assets, IReviewService reviews, IExportService exports)
    {
        _project = project;
        _service = service;
        _accounts = accounts;
        _assets = assets;
        _reviews = reviews;
        _exports = exports;

        Ui.ApplyFormDefaults(this, "Media Studio", new Size(960, 620));
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(820, 520);
        ShowInTaskbar = false;

        var close = Ui.SecondaryButton("Close");
        close.Click += (_, _) => Close();
        (var header, _title, _subtitle) = Ui.Header("", "", close);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 5) };
        tabs.TabPages.Add(Page("Details", BuildDetailsTab()));
        tabs.TabPages.Add(Page("Members", BuildMembersTab()));
        tabs.TabPages.Add(Page("Versions", BuildVersionsTab()));
        var assetsPanel = new AssetsPanel(_project, _assets);

        var timeline = new TimelineControlForm(_scene, _project, _assets)
        {
            TopLevel = false,
            FormBorderStyle = FormBorderStyle.None,
            Dock = DockStyle.Fill
        };

        assetsPanel.AddToTimelineRequested += timeline.AddAssetToTimeline;

        timeline.Show();

        tabs.TabPages.Add(Page("Assets", assetsPanel));
        tabs.TabPages.Add(Page("Timeline", timeline));
        tabs.TabPages.Add(Page("Editor", new ClipEditorControl(_project, _scene)));
        tabs.TabPages.Add(Page("Review", new ReviewPanel(_project, _reviews)));
        tabs.TabPages.Add(Page("Export", new ExportPanel(_project, _exports)));

        Controls.Add(Ui.Page(header, Ui.Column(_banner, tabs, _status)));

        RefreshAll();
    }

    // ----- Layout -----

    private static TabPage Page(string title, Control content)
    {
        var page = new TabPage(title) { BackColor = Color.White, Padding = new Padding(4) };
        page.Controls.Add(content);
        return page;
    }

    private static ComboBox RoleCombo()
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
        combo.Items.AddRange(new object[] { ProjectRole.Editor, ProjectRole.Reviewer, ProjectRole.Publisher });
        combo.SelectedIndex = 0;
        return combo;
    }

    private Control BuildDetailsTab()
    {
        var rename = Ui.PrimaryButton("Rename");
        rename.Click += (_, _) => Act(() =>
        {
            _service.Rename(_project, _name.Text);
            return "Project renamed.";
        });

        var saveDescription = Ui.PrimaryButton("Save description");
        saveDescription.Click += (_, _) => Act(() =>
        {
            _service.UpdateDescription(_project, _description.Text);
            return "Description saved.";
        });

        _visibility.Items.AddRange(new object[] { ProjectVisibility.Private, ProjectVisibility.Public });
        var applyVisibility = Ui.PrimaryButton("Apply");
        applyVisibility.Click += (_, _) => Act(() =>
        {
            var visibility = (ProjectVisibility)_visibility.SelectedItem!;
            _service.ChangeVisibility(_project, visibility);
            return $"Visibility set to {visibility}.";
        });

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(12), AutoScroll = true };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        AddField(grid, "Name", _name, rename);
        AddField(grid, "Description", _description, saveDescription);
        AddField(grid, "Visibility", _visibility, applyVisibility, stretch: false);
        AddField(grid, "Format", _format, null, stretch: false);
        AddField(grid, "", _dates, null, stretch: false);

        grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return grid;
    }

    private static void AddField(TableLayoutPanel grid, string label, Control input, Control? button, bool stretch = true)
    {
        var row = grid.RowCount++;
        grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var caption = Ui.FieldLabel(label);
        caption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        caption.Margin = new Padding(0, 6, 16, 10);
        grid.Controls.Add(caption, 0, row);

        input.Anchor = stretch ? AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top : AnchorStyles.Left | AnchorStyles.Top;
        input.Margin = new Padding(0, 3, 10, 10);
        grid.Controls.Add(input, 1, row);

        if (button is not null)
        {
            button.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            button.Margin = new Padding(0, 1, 0, 12);
            grid.Controls.Add(button, 2, row);
        }
    }

    private Control BuildMembersTab()
    {
        var add = Ui.PrimaryButton("Add member");
        add.Click += (_, _) => Act(() =>
        {
            var role = (ProjectRole)_newMemberRole.SelectedItem!;
            _service.AddMember(_project, _newMemberEmail.Text, role);
            return $"{_newMemberEmail.Text} added as {role}.";
        });

        var changeRole = Ui.SecondaryButton("Change role");
        changeRole.Click += (_, _) => WithSelectedMember(member => Act(() =>
        {
            var role = (ProjectRole)_changeRole.SelectedItem!;
            _service.ChangeMemberRole(_project, member.User, role);
            return $"{member.User.Name} is now {role}.";
        }));

        var remove = Ui.DangerButton("Remove");
        remove.Click += (_, _) => WithSelectedMember(member =>
        {
            if (Ui.Confirm(this, $"Remove {member.User.Name} from this project?", "Remove member"))
                Act(() =>
                {
                    _service.RemoveMember(_project, member.User);
                    return $"{member.User.Name} removed.";
                });
        });

        var column = Ui.Column(
            _members,
            Ui.Row(Ui.FieldLabel("Add"), _newMemberEmail, Ui.FieldLabel("as"), _newMemberRole, add),
            Ui.Row(Ui.FieldLabel("Selected member: set role to"), _changeRole, changeRole, remove),
            Ui.Hint("Only the Owner can manage members. The Owner cannot be removed or demoted."));
        column.Padding = new Padding(8);
        return column;
    }

    private Control BuildVersionsTab()
    {
        var save = Ui.PrimaryButton("Save new version");
        save.Click += (_, _) => Act(() =>
        {
            var version = _service.SaveVersion(_project, _versionLabel.Text);
            _versionLabel.Clear();
            return $"Saved {version}.";
        });

        var restore = Ui.SecondaryButton("Restore selected");
        restore.Click += (_, _) =>
        {
            var version = Ui.Selected<ProjectVersion>(_versions);
            if (version is null)
            {
                Ui.Info(this, "Select a version first.", "Restore version");
                return;
            }
            if (!Ui.Confirm(this, $"Restore {version}? The current name, description and format will be " +
                                  "replaced. Save a version first if you want to keep them.", "Restore version"))
                return;

            Act(() =>
            {
                _service.RestoreVersion(_project, version.Number);
                return $"Restored {version}.";
            });
        };
        _versions.DoubleClick += (_, _) => restore.PerformClick();

        var column = Ui.Column(
            _versions,
            Ui.Row(Ui.FieldLabel("Label"), _versionLabel, save, restore),
            Ui.Hint("A version captures the name, description and format. Restoring never deletes a version."));
        column.Padding = new Padding(8);
        return column;
    }

    // ----- Actions -----

    /// <summary>
    /// Runs a change through the service, then redraws everything from the project.
    /// On failure the fields are reset too, so the screen always shows the real state.
    /// </summary>
    private void Act(Func<string> action)
    {
        var message = string.Empty;
        var ok = Ui.Run(this, () => message = action());
        RefreshAll();
        _status.Text = ok ? "✓ " + message : string.Empty;
    }

    private void WithSelectedMember(Action<ProjectMember> action)
    {
        var member = Ui.Selected<ProjectMember>(_members);
        if (member is null)
        {
            Ui.Info(this, "Select a member in the list first.", "Members");
            return;
        }
        action(member);
    }

    // ----- Refresh -----

    private void RefreshAll()
    {
        var user = SessionManager.Instance.CurrentUser!;
        var role = _project.GetRoleOf(user);

        Text = $"Media Studio - {_project.Name}";
        _title.Text = _project.Name;
        _subtitle.Text = $"Owner: {_project.Owner.Name}   |   Your role: {Ui.RoleText(_project, user)}   |   " +
                         $"{_project.Visibility}   |   {_project.Settings}";
        ShowBanner(role);

        _name.Text = _project.Name;
        _description.Text = _project.Description;
        _visibility.SelectedItem = _project.Visibility;
        _format.Text = _project.Settings.ToString();
        _dates.Text = $"Created {Ui.Date(_project.CreatedAt)}   |   Last updated {Ui.Date(_project.UpdatedAt)}";

        RefreshMembers();
        RefreshVersions();
    }

    private void ShowBanner(ProjectRole? role)
    {
        var (text, readOnly) = role switch
        {
            ProjectRole.Owner => ("You own this project: you can edit it, manage members and visibility, and restore versions.", false),
            ProjectRole.Editor => ("Editor: you can edit the project and its versions. Members and visibility are managed by the Owner.", false),
            null => ("Public project, you are not a member: view only. Any change you try will be refused.", true),
            _ => ($"{role}: view only in this workspace. Changes are checked by the permission proxy and will be refused.", true)
        };

        _banner.Text = text;
        _banner.BackColor = readOnly ? Ui.WarningBack : Ui.InfoBack;
        _banner.ForeColor = readOnly ? Ui.WarningText : Ui.InfoText;
    }

    private void RefreshMembers()
    {
        var selectedId = Ui.Selected<ProjectMember>(_members)?.User.Id;

        _members.BeginUpdate();
        _members.Items.Clear();
        foreach (var member in _project.Members)
        {
            var item = new ListViewItem(new[]
            {
                member.User.Name, member.User.Email, member.Role.ToString(), Ui.Date(member.JoinedAt)
            })
            { Tag = member };

            if (member.Role == ProjectRole.Owner)
                item.Font = Ui.BoldFont;
            if (member.User.Id == selectedId)
                item.Selected = true;
            _members.Items.Add(item);
        }
        _members.EndUpdate();

        var typed = _newMemberEmail.Text;
        _newMemberEmail.Items.Clear();
        foreach (var candidate in _accounts.GetAllUsers().Where(u => !_project.IsMember(u)))
            _newMemberEmail.Items.Add(candidate.Email);
        _newMemberEmail.Text = _project.Members.Any(m => m.User.Email == typed) ? string.Empty : typed;
    }

    private void RefreshVersions()
    {
        _versions.BeginUpdate();
        _versions.Items.Clear();
        foreach (var version in _project.History.Versions.Reverse())
        {
            _versions.Items.Add(new ListViewItem(new[]
            {
                $"v{version.Number}", version.Label, version.CreatedBy.Name, Ui.Date(version.CreatedAt)
            })
            { Tag = version });
        }
        _versions.EndUpdate();
    }

    private static Scene BuildSampleScene()
    {
        var scene = new Scene("Main Scene");

        var track = new MediaStudio.Module3.Composite.Track("Video Track");

        var layer = new Layer("Background Layer");
        layer.Add(new Clip("Intro Video"));
        layer.Add(new Clip("Background Image"));

        track.Add(layer);
        scene.Add(track);

        return scene;
    }

    private Control BuildTimelineTab()
    {
        var timeline = new TimelineControlForm(_scene, _project, _assets)
        {
            TopLevel = false,
            FormBorderStyle = FormBorderStyle.None,
            Dock = DockStyle.Fill
        };

        timeline.Show();

        return timeline;
    }
}