using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;

namespace MediaStudio.App;

/// <summary>
/// An item for a ComboBox: a value plus the text shown to the user.
/// </summary>
internal sealed record Choice<T>(T Value, string Text)
{
    public override string ToString() => Text;
}

/// <summary>
/// Shared look and small layout helpers used by every form.
/// </summary>
internal static class Ui
{
    public static readonly Font BaseFont = new("Segoe UI", 10f);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 16f);
    public static readonly Font SubtitleFont = new("Segoe UI", 9.5f);
    public static readonly Font SectionFont = new("Segoe UI Semibold", 11f);
    public static readonly Font BoldFont = new("Segoe UI Semibold", 10f);

    public static readonly Color Accent = Color.FromArgb(47, 95, 208);
    public static readonly Color Danger = Color.FromArgb(198, 40, 40);
    public static readonly Color HeaderBack = Color.FromArgb(29, 36, 48);
    public static readonly Color HeaderSubtle = Color.FromArgb(190, 200, 215);
    public static readonly Color Muted = Color.FromArgb(91, 101, 117);
    public static readonly Color Success = Color.FromArgb(31, 138, 76);
    public static readonly Color InfoBack = Color.FromArgb(232, 240, 254);
    public static readonly Color InfoText = Color.FromArgb(30, 64, 140);
    public static readonly Color WarningBack = Color.FromArgb(255, 244, 214);
    public static readonly Color WarningText = Color.FromArgb(122, 80, 0);

    // ----- Errors -----

    /// <summary>
    /// Runs an action and turns expected errors into friendly message boxes.
    /// Returns true when the action succeeded.
    /// </summary>
    public static bool Run(IWin32Window owner, Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (PermissionDeniedException ex)
        {
            MessageBox.Show(owner, ex.Message, "Permission denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or KeyNotFoundException)
        {
            MessageBox.Show(owner, ex.Message, "Cannot do that", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        return false;
    }

    public static void Info(IWin32Window owner, string message, string title)
        => MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(IWin32Window owner, string message, string title)
        => MessageBox.Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    // ----- Text -----

    public static string RoleText(Project project, User user)
        => project.GetRoleOf(user)?.ToString() ?? "Viewer (not a member)";

    public static string Date(DateTime utc) => utc.ToLocalTime().ToString("g");

    // ----- Forms and layout -----

    public static void ApplyFormDefaults(Form form, string title, Size size)
    {
        form.Text = title;
        form.Font = BaseFont;
        form.BackColor = Color.White;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = size;
    }

    /// <summary>Dark header with a title, a subtitle and optional controls on the right.</summary>
    public static (TableLayoutPanel Panel, Label Title, Label Subtitle) Header(string title, string subtitle, params Control[] right)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            BackColor = HeaderBack,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(20, 12, 20, 12),
            Margin = Padding.Empty
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var titleLabel = new Label { Text = title, Font = TitleFont, ForeColor = Color.White, AutoSize = true, Margin = Padding.Empty };
        var subtitleLabel = new Label { Text = subtitle, Font = SubtitleFont, ForeColor = HeaderSubtle, AutoSize = true, Margin = new Padding(2, 2, 0, 0) };
        panel.Controls.Add(titleLabel, 0, 0);
        panel.Controls.Add(subtitleLabel, 0, 1);

        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.Right,
            BackColor = HeaderBack,
            Margin = Padding.Empty
        };
        actions.Controls.AddRange(right);
        panel.Controls.Add(actions, 1, 0);
        panel.SetRowSpan(actions, 2);

        return (panel, titleLabel, subtitleLabel);
    }

    /// <summary>Header on top, body filling the rest of the window.</summary>
    public static TableLayoutPanel Page(Control header, Control body)
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(header, 0, 0);
        root.Controls.Add(body, 0, 1);
        return root;
    }

    /// <summary>
    /// Stacks controls vertically. A control with Dock = Fill takes the remaining height;
    /// the others keep their natural height.
    /// </summary>
    public static TableLayoutPanel Column(params Control[] rows)
    {
        var column = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = rows.Length,
            Padding = new Padding(16),
            Margin = Padding.Empty
        };
        column.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        foreach (var row in rows)
        {
            var fill = row.Dock == DockStyle.Fill;
            column.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            if (!fill)
                row.Anchor = row is FlowLayoutPanel ? AnchorStyles.Left : AnchorStyles.Left | AnchorStyles.Right;
            column.Controls.Add(row);
        }
        return column;
    }

    /// <summary>Lays controls out left to right on one line.</summary>
    public static FlowLayoutPanel Row(params Control[] items)
    {
        var row = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0, 6, 0, 6)
        };
        row.Controls.AddRange(items);
        return row;
    }

    // ----- Controls -----

    public static Button PrimaryButton(string text) => StyledButton(text, Accent, Color.White, Accent);

    public static Button SecondaryButton(string text) => StyledButton(text, Color.White, Accent, Accent);

    public static Button DangerButton(string text) => StyledButton(text, Color.White, Danger, Danger);

    private static Button StyledButton(string text, Color back, Color fore, Color border)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = back,
            ForeColor = fore,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(10, 3, 10, 3),
            Margin = new Padding(0, 0, 8, 0),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = border;
        return button;
    }

    public static Label Section(string text)
        => new() { Text = text, Font = SectionFont, AutoSize = true, Margin = new Padding(0, 0, 0, 8) };

    /// <summary>Label placed in a Row next to an input; vertically centred.</summary>
    public static Label FieldLabel(string text)
        => new() { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 6, 0) };

    public static Label Hint(string text, int maxWidth = 0)
        => new()
        {
            Text = text,
            AutoSize = true,
            ForeColor = Muted,
            MaximumSize = new Size(maxWidth, 0),
            Margin = new Padding(0, 6, 0, 0)
        };

    public static ListView Table(params (string Header, int Width)[] columns)
    {
        var list = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            HideSelection = false,
            BorderStyle = BorderStyle.FixedSingle
        };
        foreach (var (header, width) in columns)
            list.Columns.Add(header, width);

        // Last column stretches to the right edge.
        list.Resize += (_, _) => list.Columns[^1].Width = -2;
        return list;
    }

    public static T? Selected<T>(ListView list) where T : class
        => list.SelectedItems.Count > 0 ? list.SelectedItems[0].Tag as T : null;
}
