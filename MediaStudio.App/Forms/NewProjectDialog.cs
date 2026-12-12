using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;

namespace MediaStudio.App.Forms;

/// <summary>
/// Pick a name, a template and a visibility. The template recipe is applied by
/// ProjectTemplateDirector + ProjectBuilder behind IProjectService.CreateProject.
/// </summary>
internal sealed class NewProjectDialog : Form
{
    private readonly IProjectService _projects;

    private readonly TextBox _name = new() { PlaceholderText = "e.g. Summer Promo" };
    private readonly ComboBox _template = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _visibility = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    public NewProjectDialog(IProjectService projects)
    {
        _projects = projects;

        Ui.ApplyFormDefaults(this, "New project", new Size(480, 330));
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        _template.Items.AddRange(new object[]
        {
            new Choice<ProjectTemplate>(ProjectTemplate.Blank, "Blank  (1920x1080)"),
            new Choice<ProjectTemplate>(ProjectTemplate.SocialVideo, "Social video  (1080x1920, vertical)"),
            new Choice<ProjectTemplate>(ProjectTemplate.WebVideo, "Web video  (1920x1080, landscape)"),
            new Choice<ProjectTemplate>(ProjectTemplate.Podcast, "Podcast  (audio only)")
        });
        _template.SelectedIndex = 1;

        _visibility.Items.AddRange(new object[]
        {
            new Choice<ProjectVisibility>(ProjectVisibility.Private, "Private - only members can see it"),
            new Choice<ProjectVisibility>(ProjectVisibility.Public, "Public - every signed-in user can view it")
        });
        _visibility.SelectedIndex = 0;

        var create = Ui.PrimaryButton("Create project");
        create.Click += (_, _) => CreateProject();
        AcceptButton = create;

        var cancel = Ui.SecondaryButton("Cancel");
        cancel.DialogResult = DialogResult.Cancel;
        CancelButton = cancel;

        Controls.Add(Ui.Column(
            Ui.FieldLabel("Project name"),
            _name,
            Ui.FieldLabel("Template"),
            _template,
            Ui.FieldLabel("Visibility"),
            _visibility,
            Ui.Hint("You become the Owner. Version 1 \"Initial\" is saved automatically."),
            Ui.Row(create, cancel)));
    }

    public Project? CreatedProject { get; private set; }

    private void CreateProject()
    {
        var template = ((Choice<ProjectTemplate>)_template.SelectedItem!).Value;
        var visibility = ((Choice<ProjectVisibility>)_visibility.SelectedItem!).Value;

        if (Ui.Run(this, () => CreatedProject = _projects.CreateProject(_name.Text, template, visibility)))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
