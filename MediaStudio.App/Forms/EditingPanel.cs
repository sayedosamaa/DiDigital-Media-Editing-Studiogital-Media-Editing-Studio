using MediaStudio.Module3.Composite;
using MediaStudio.Module3.Iterators;
using MediaStudio.Module4.Commands;
using MediaStudio.Module4.Editing;
using MediaStudio.Module4.Effects;
using MediaStudio.Module4.History;

namespace MediaStudio.App.Forms;

/// <summary>
/// The "Editing" tab (Module 4): crop, rotate, volume, text overlay and effects on the
/// timeline's clips, with undo/redo. Every edit is a command run through CommandHistory.
/// </summary>
internal sealed class EditingPanel : UserControl
{
    private readonly Scene _scene;
    private readonly int _width;
    private readonly int _height;

    private readonly CommandHistory _history = new();
    private readonly Dictionary<Clip, EditableClip> _clips = new();

    private readonly ListView _list = Ui.Table(
        ("Clip", 150), ("Crop", 90), ("Rotate", 60), ("Volume", 60), ("Text", 110), ("Effects", 160));

    private readonly Label _preview = new()
    {
        AutoSize = true,
        MaximumSize = new Size(520, 0),
        ForeColor = Ui.InfoText,
        Margin = new Padding(0, 8, 0, 0)
    };

    private readonly NumericUpDown _cropWidth = Number(1, 7680);
    private readonly NumericUpDown _cropHeight = Number(1, 4320);
    private readonly NumericUpDown _volume = Number(0, 200);
    private readonly TextBox _text = new() { Width = 170, PlaceholderText = "e.g. Summer Sale" };
    private readonly ComboBox _effect = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };

    private readonly Button _undo = Ui.SecondaryButton("↶ Undo");
    private readonly Button _redo = Ui.SecondaryButton("↷ Redo");
    private readonly ListBox _historyList = new() { Width = 340, Height = 120, IntegralHeight = false };

    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Success };

    public EditingPanel(Scene scene, int width, int height)
    {
        _scene = scene;
        _width = width;
        _height = height;
        Dock = DockStyle.Fill;

        _list.MultiSelect = false;
        _list.Dock = DockStyle.Fill;
        _list.SelectedIndexChanged += (_, _) => ShowSelected();

        _effect.Items.AddRange(Enum.GetValues<EffectType>().Cast<object>().ToArray());
        _effect.SelectedIndex = 0;

        // ----- Tools -----

        var crop = Ui.PrimaryButton("Crop");
        crop.Click += (_, _) => Edit(c => new CropCommand(c, (int)_cropWidth.Value, (int)_cropHeight.Value));

        var rotateLeft = Ui.SecondaryButton("⟲ 90°");
        rotateLeft.Click += (_, _) => Edit(c => new RotateCommand(c, -90));

        var rotateRight = Ui.SecondaryButton("⟳ 90°");
        rotateRight.Click += (_, _) => Edit(c => new RotateCommand(c, 90));

        var volume = Ui.PrimaryButton("Set");
        volume.Click += (_, _) => Edit(c => new VolumeCommand(c, (int)_volume.Value));

        var text = Ui.PrimaryButton("Apply");
        text.Click += (_, _) => Edit(c => new TextOverlayCommand(c, _text.Text));

        var effect = Ui.PrimaryButton("Add effect");
        effect.Click += (_, _) => Edit(c => new ApplyEffectCommand(c, (EffectType)_effect.SelectedItem!));

        _undo.Click += (_, _) => Undo();
        _redo.Click += (_, _) => Redo();

        var tools = Ui.Column(
            Ui.Section("Crop"),
            Ui.Row(Ui.FieldLabel("W"), _cropWidth, Ui.FieldLabel("H"), _cropHeight, crop),
            Ui.Section("Rotate"),
            Ui.Row(rotateLeft, rotateRight),
            Ui.Section("Volume (%)"),
            Ui.Row(_volume, volume),
            Ui.Section("Text overlay"),
            Ui.Row(_text, text),
            Ui.Section("Effects"),
            Ui.Row(_effect, effect),
            Ui.Section("History"),
            Ui.Row(_undo, _redo),
            _historyList,
            Ui.Hint("Ctrl+Z = undo, Ctrl+Y = redo. Empty text removes the overlay."));
        tools.Dock = DockStyle.Top;
        tools.AutoSize = true;
        tools.Padding = new Padding(8, 0, 0, 0);

        var toolsScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        toolsScroll.Controls.Add(tools);

        // ----- Layout: clips on the left, tools on the right -----

        var left = Ui.Column(_list, Ui.Section("Result"), _preview);
        left.Padding = Padding.Empty;

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(left, 0, 0);
        body.Controls.Add(toolsScroll, 1, 0);

        var column = Ui.Column(body, _status);
        column.Padding = new Padding(8);
        Controls.Add(column);

        // Clips can be added or removed on the Timeline tab, so reload them whenever this tab is shown.
        VisibleChanged += (_, _) =>
        {
            if (Visible)
                LoadClips();
        };

        LoadClips();
    }

    // ----- Actions -----

    private void Edit(Func<EditableClip, ICommand> makeCommand)
    {
        Ui.Run(this, () =>
        {
            var clip = Ui.Selected<EditableClip>(_list)
                       ?? throw new InvalidOperationException("Select a clip first.");

            var command = makeCommand(clip);
            _history.Execute(command);
            _status.Text = $"Done: {command.Name}";
            RefreshView();
        });
    }

    private void Undo()
    {
        Ui.Run(this, () =>
        {
            var command = _history.Undo();
            _status.Text = $"Undone: {command.Name}";
            RefreshView();
        });
    }

    private void Redo()
    {
        Ui.Run(this, () =>
        {
            var command = _history.Redo();
            _status.Text = $"Redone: {command.Name}";
            RefreshView();
        });
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Z))
        {
            Undo();
            return true;
        }
        if (keyData == (Keys.Control | Keys.Y))
        {
            Redo();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ----- Display -----

    /// <summary>Reads the clips from Module 3's timeline with its iterator.</summary>
    private void LoadClips()
    {
        var current = new List<Clip>();
        var iterator = new TimelineClipIterator(_scene);
        while (iterator.HasNext())
            current.Add(iterator.Next());

        foreach (var clip in current)
        {
            if (!_clips.ContainsKey(clip))
                _clips[clip] = new EditableClip(clip, _width, _height);
        }

        foreach (var removed in _clips.Keys.Except(current).ToList())
            _clips.Remove(removed);

        RefreshView();
    }

    private void RefreshView()
    {
        var selected = Ui.Selected<EditableClip>(_list);

        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var clip in _clips.Values)
        {
            var item = new ListViewItem(new[]
            {
                clip.Name,
                $"{clip.CropWidth}x{clip.CropHeight}",
                $"{clip.Rotation}°",
                $"{clip.Volume}%",
                clip.OverlayText,
                clip.Look.EffectNames
            })
            { Tag = clip };
            _list.Items.Add(item);

            if (clip == selected)
                item.Selected = true;
        }
        _list.EndUpdate();

        if (selected is null && _list.Items.Count > 0)
            _list.Items[0].Selected = true;

        _undo.Enabled = _history.CanUndo;
        _redo.Enabled = _history.CanRedo;

        _historyList.BeginUpdate();
        _historyList.Items.Clear();
        foreach (var command in _history.RedoItems.Reverse())
            _historyList.Items.Add($"(undone) {command.Name}");
        foreach (var command in _history.UndoItems)
            _historyList.Items.Add(command.Name);
        _historyList.EndUpdate();

        ShowSelected();
    }

    /// <summary>Shows the selected clip's result and puts its values in the tool boxes.</summary>
    private void ShowSelected()
    {
        var clip = Ui.Selected<EditableClip>(_list);
        if (clip is null)
        {
            _preview.Text = _clips.Count == 0 ? "No clips yet. Add one on the Timeline tab." : "Select a clip.";
            return;
        }

        _preview.Text = clip.Render();
        _cropWidth.Value = Math.Clamp(clip.CropWidth, (int)_cropWidth.Minimum, (int)_cropWidth.Maximum);
        _cropHeight.Value = Math.Clamp(clip.CropHeight, (int)_cropHeight.Minimum, (int)_cropHeight.Maximum);
        _volume.Value = clip.Volume;
        _text.Text = clip.OverlayText;
    }

    private static NumericUpDown Number(int min, int max)
        => new() { Minimum = min, Maximum = max, Width = 75, Margin = new Padding(0, 0, 8, 0) };
}
