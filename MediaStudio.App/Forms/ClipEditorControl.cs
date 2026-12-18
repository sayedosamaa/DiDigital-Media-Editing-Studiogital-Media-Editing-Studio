using MediaStudio.Core.Projects;
using MediaStudio.Module3.Services;
using MediaStudio.Module4.Commands;
using MediaStudio.Module4.Editing;
using MediaStudio.Module4.Effects;

namespace MediaStudio.App.Forms;



internal sealed class ClipEditorControl : UserControl
{
    private readonly EditingService _editing;
    private readonly Project _project;
    private readonly ITimelineService _timelines;

    private readonly ListView _clips = Ui.Table(("Clip", 140), ("Preview", 200));
    private readonly Label _preview = new()
    {
        AutoSize = false,
        Height = 48,
        Font = Ui.BoldFont,
        BackColor = Ui.InfoBack,
        ForeColor = Ui.InfoText,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(10, 0, 10, 0),
        Margin = new Padding(0, 0, 0, 8),
        AutoEllipsis = true
    };
    private readonly ComboBox _crop = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
    private readonly NumericUpDown _volume = new()
    {
        Minimum = EditableClip.MinVolume,
        Maximum = EditableClip.MaxVolume,
        Width = 70
    };
    private readonly TextBox _text = new()
    {
        Width = 220,
        MaxLength = EditableClip.MaxTextLength,
        PlaceholderText = "e.g. Summer Sale"
    };
    private readonly ComboBox _effect = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
    private readonly ListView _history = Ui.Table(("Edit", 320), ("State", 120));
    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Success, Margin = new Padding(0, 8, 0, 0) };

    public ClipEditorControl(Project project, ITimelineService timelines, EditingService editing)
    {
        _project = project;
        _timelines = timelines;
        _editing = editing;

        Dock = DockStyle.Fill;
        BackColor = Color.White;

        _crop.Items.AddRange(EditableClip.CropRatios);
        _effect.Items.AddRange(EffectCatalog.Names);
        _effect.SelectedIndex = 0;


        var applyCrop = Ui.PrimaryButton("Apply");
        applyCrop.Click += (_, _) => Edit(clip => new CropCommand(clip, _crop.Text));

        var rotateLeft = Ui.SecondaryButton("Left 90°");
        rotateLeft.Click += (_, _) => Edit(clip => new RotateCommand(clip, -90));

        var rotateRight = Ui.SecondaryButton("Right 90°");
        rotateRight.Click += (_, _) => Edit(clip => new RotateCommand(clip, 90));

        var applyVolume = Ui.PrimaryButton("Apply");
        applyVolume.Click += (_, _) => Edit(clip => new VolumeCommand(clip, (int)_volume.Value));

        var addEffect = Ui.PrimaryButton("Add");
        addEffect.Click += (_, _) => Edit(clip => new AddEffectCommand(clip, _effect.Text));

        var applyText = Ui.PrimaryButton("Apply");
        applyText.Click += (_, _) => Edit(clip => new TextOverlayCommand(clip, _text.Text));

        var removeText = Ui.SecondaryButton("Remove");
        removeText.Click += (_, _) => Edit(clip => new TextOverlayCommand(clip, string.Empty));

        var undo = Ui.SecondaryButton("Undo");
        undo.Click += (_, _) => UndoOrRedo(_editing.Undo, "Undone.", "Nothing to undo.");

        var redo = Ui.SecondaryButton("Redo");
        redo.Click += (_, _) => UndoOrRedo(_editing.Redo, "Redone.", "Nothing to redo.");



        var left = Ui.Column(
            Ui.Section("Clips on the timeline"),
            _clips,
            Ui.Hint("Clips come from the Timeline tab. Select one to edit it. " +
                    "Only the Owner and Editors can edit; other roles can look.", 300));

        var right = Ui.Column(
            _preview,
            Ui.Row(Field("Crop"), _crop, applyCrop, Field("Rotate", 20), rotateLeft, rotateRight),
            Ui.Row(Field("Volume %"), _volume, applyVolume, Field("Effect", 20), _effect, addEffect),
            Ui.Row(Field("Text"), _text, applyText, removeText),
            Ui.Row(undo, redo),
            _history,
            _status);

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        grid.Controls.Add(left, 0, 0);
        grid.Controls.Add(right, 1, 0);
        Controls.Add(grid);

        _clips.SelectedIndexChanged += (_, _) => ShowSelectedClip();

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                RefreshAll();
        };

        RefreshAll();
    }

    private static Label Field(string text, int gapBefore = 0)
    {
        var label = Ui.FieldLabel(text);
        label.MinimumSize = new Size(60, 0);
        label.Margin = new Padding(gapBefore, 0, 6, 0);
        return label;
    }



    private void Edit(Func<EditableClip, IEditCommand> createCommand)
    {
        var clip = Ui.Selected<EditableClip>(_clips);
        if (clip is null)
        {
            Ui.Info(this, "Select a clip in the list first.", "Editor");
            return;
        }

        IEditCommand? command = null;
        var ok = Ui.Run(this, () =>
        {
            command = createCommand(clip);
            _editing.Apply(command);
        });

        RefreshAll();
        _status.Text = ok && command is not null ? "✓ " + command.Description : string.Empty;
    }

    private void UndoOrRedo(Func<bool> action, string doneMessage, string nothingMessage)
    {
        var done = false;
        var ok = Ui.Run(this, () => done = action());

        RefreshAll();
        _status.Text = !ok ? string.Empty : done ? "✓ " + doneMessage : nothingMessage;
    }


    private void RefreshAll()
    {
        var selected = Ui.Selected<EditableClip>(_clips);

        _clips.BeginUpdate();
        _clips.Items.Clear();
        foreach (var clip in _editing.GetClips(_timelines.GetTimeline(_project)))
        {
            var item = new ListViewItem(new[] { clip.Name, clip.Render() }) { Tag = clip };
            _clips.Items.Add(item);
            if (clip == selected)
                item.Selected = true;
        }
        _clips.EndUpdate();

        if (_clips.SelectedItems.Count == 0 && _clips.Items.Count > 0)
            _clips.Items[0].Selected = true;

        ShowSelectedClip();
        RefreshHistory();
    }

    private void ShowSelectedClip()
    {
        var clip = Ui.Selected<EditableClip>(_clips);
        if (clip is null)
        {
            _preview.Text = "No clip selected. Add clips in the Timeline tab.";
            return;
        }

        _preview.Text = clip.Render();
        _crop.SelectedItem = clip.Crop;
        _volume.Value = clip.Volume;
        _text.Text = clip.TextOverlay;
    }

    private void RefreshHistory()
    {
        _history.BeginUpdate();
        _history.Items.Clear();

        foreach (var edit in _editing.RedoItems.Reverse())
            _history.Items.Add(new ListViewItem(new[] { edit, "Undone" }) { ForeColor = Ui.Muted });

        foreach (var edit in _editing.UndoItems)
            _history.Items.Add(new ListViewItem(new[] { edit, "Done" }));

        _history.EndUpdate();
    }
}