
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using LibVLCSharp.WinForms;
using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;
using MediaStudio.Module2.Services;
using MediaStudio.Module3.Composite;
using MediaStudio.Module3.Iterators;
using MediaStudio.Module3.Services;

namespace MediaStudio.App.Forms;

/// <summary>
/// The Timeline tab (Module 3): the composition tree, a video preview, the selected
/// clip's properties (move / trim) and the timeline itself. Every change goes through
/// ITimelineService, which keeps the project's timeline and checks the user's role.
/// </summary>
public sealed partial class TimelineControlForm : Form
{
    private const float PixelsPerSecond = 28f;
    private const int LabelWidth = 160;

    private readonly Project _project;
    private readonly ITimelineService _timelines;
    private readonly IAssetService _assetService;

    private readonly Panel _timelineScroll = new();
    private readonly TreeView _tree = new();
    private readonly Label _selectedClipLabel = new();
    private readonly Label _selectedClipType = new();

    private readonly TextBox _selectedClipDetails = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        BorderStyle = BorderStyle.None,
        BackColor = Color.FromArgb(34, 38, 47),
        ForeColor = Color.LightGray,
        Font = new Font("Segoe UI", 9),
        ScrollBars = ScrollBars.Vertical
    };

    private readonly NumericUpDown _start = SecondsBox();
    private readonly NumericUpDown _trimIn = SecondsBox();
    private readonly NumericUpDown _trimOut = SecondsBox();

    private readonly Label _statusLabel = new();

    private readonly VideoView _videoView = new();

    private LibVLCSharp.Shared.LibVLC? _libVLC;
    private LibVLCSharp.Shared.MediaPlayer? _mediaPlayer;
    private LibVLCSharp.Shared.Media? _currentMedia;

    private Clip? _selectedClip;
    private ITimelineItem? _selectedItem;
    private float _zoom = 1.0f;
    private bool _refreshingTree;

    private readonly Color backgroundColor =
        Color.FromArgb(24, 27, 34);

    private readonly Color panelColor =
        Color.FromArgb(34, 38, 47);

    private readonly Color accentColor =
        Color.FromArgb(45, 145, 220);

    private readonly Color clipColor =
        Color.FromArgb(45, 125, 205);

    private readonly Color audioColor =
        Color.FromArgb(40, 155, 115);

    private readonly Color disabledColor =
        Color.FromArgb(70, 76, 88);

    public TimelineControlForm(
        Project project,
        ITimelineService timelines,
        IAssetService assetService)
    {
        _project = project ?? throw new ArgumentNullException(nameof(project));
        _timelines = timelines ?? throw new ArgumentNullException(nameof(timelines));
        _assetService = assetService ?? throw new ArgumentNullException(nameof(assetService));

        // Fully qualified name avoids conflict with MediaStudio.Core.
        LibVLCSharp.Shared.Core.Initialize();

        _libVLC = new LibVLCSharp.Shared.LibVLC();
        _mediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVLC);

        Text = "Media Studio - Timeline Editor";
        Size = new Size(1250, 780);
        MinimumSize = new Size(950, 600);
        BackColor = backgroundColor;
        ForeColor = Color.White;

        BuildInterface();
        RefreshTimeline();

        // Assets can be removed in another tab: redraw when the tab is shown again.
        VisibleChanged += (_, _) =>
        {
            if (Visible)
                RefreshTimeline();
        };

        // Embedded in a tab, the form is disposed rather than closed.
        FormClosed += (_, _) => DisposeVideo();
        Disposed += (_, _) => DisposeVideo();
    }

    private Scene Timeline => _timelines.GetTimeline(_project);

    // ----- Layout -----

    private void BuildInterface()
    {
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = backgroundColor
        };

        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 52));

        Controls.Add(main);

        main.Controls.Add(BuildToolbar(), 0, 0);
        main.SetColumnSpan(main.GetControlFromPosition(0, 0)!, 3);

        main.Controls.Add(BuildTreePanel(), 0, 1);
        main.Controls.Add(BuildPreviewPanel(), 1, 1);
        main.Controls.Add(BuildPropertiesPanel(), 2, 1);

        var timeline = BuildTimelinePanel();
        main.Controls.Add(timeline, 0, 2);
        main.SetColumnSpan(timeline, 3);
    }

    private Control BuildToolbar()
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = panelColor,
            Padding = new Padding(12, 10, 12, 8)
        };

        var title = new Label
        {
            Text = "MEDIA STUDIO  |  TIMELINE",
            Dock = DockStyle.Left,
            Width = 350,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.White
        };

        var playButton = CreateButton("▶ Play", Color.FromArgb(45, 145, 100), 90);
        playButton.Click += (_, _) => PlaySelectedClip();

        var pauseButton = CreateButton("⏸ Pause", Color.FromArgb(180, 125, 45), 90);
        pauseButton.Click += (_, _) => PausePlayback();

        var stopButton = CreateButton("■ Stop", Color.FromArgb(170, 65, 65), 80);
        stopButton.Click += (_, _) => StopPlayback();

        var addButton = CreateButton("+ Add Clip", accentColor, 110);
        addButton.Click += (_, _) => AddNewClip();

        var removeButton = CreateButton("Remove", Color.FromArgb(170, 65, 65), 85);
        removeButton.Click += (_, _) => RemoveSelectedClip();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 470,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = panelColor
        };

        buttons.Controls.Add(playButton);
        buttons.Controls.Add(pauseButton);
        buttons.Controls.Add(stopButton);
        buttons.Controls.Add(addButton);
        buttons.Controls.Add(removeButton);

        toolbar.Controls.Add(buttons);
        toolbar.Controls.Add(title);
        return toolbar;
    }

    // Inspect the composition tree; checkboxes enable/disable, arrows reorder.
    private Control BuildTreePanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = panelColor,
            Padding = new Padding(10),
            Margin = new Padding(8)
        };

        var title = CreateLabel("COMPOSITION", 12, FontStyle.Bold);
        title.Dock = DockStyle.Top;
        title.Height = 30;

        _tree.Dock = DockStyle.Fill;
        _tree.CheckBoxes = true;
        _tree.HideSelection = false;
        _tree.BorderStyle = BorderStyle.None;
        _tree.BackColor = Color.FromArgb(28, 32, 40);
        _tree.ForeColor = Color.White;
        _tree.Font = new Font("Segoe UI", 9);
        _tree.AfterCheck += (_, e) => OnTreeChecked(e);
        _tree.AfterSelect += (_, e) => OnTreeSelected(e.Node);

        var up = CreateButton("▲ Up", accentColor, 70);
        up.Click += (_, _) => ReorderSelected(-1);

        var down = CreateButton("▼ Down", accentColor, 84);
        down.Click += (_, _) => ReorderSelected(+1);

        var addTrack = CreateButton("+ Track", Color.FromArgb(70, 80, 100), 70);
        addTrack.Click += (_, _) => AddTrack();

        var addLayer = CreateButton("+ Layer", Color.FromArgb(70, 80, 100), 70);
        addLayer.Click += (_, _) => AddLayer();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 84,
            WrapContents = true,
            BackColor = panelColor
        };
        buttons.Controls.AddRange(new Control[] { up, down, addTrack, addLayer });

        panel.Controls.Add(_tree);
        panel.Controls.Add(buttons);
        panel.Controls.Add(title);
        return panel;
    }

    private Control BuildPreviewPanel()
    {
        var previewPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(15, 17, 22),
            Padding = new Padding(15),
            Margin = new Padding(8)
        };

        var previewTitle = CreateLabel("VIDEO PREVIEW", 12, FontStyle.Bold);
        previewTitle.Dock = DockStyle.Top;
        previewTitle.Height = 30;

        _videoView.Dock = DockStyle.Fill;
        _videoView.BackColor = Color.Black;
        _videoView.MediaPlayer = _mediaPlayer;

        previewPanel.Controls.Add(_videoView);
        previewPanel.Controls.Add(previewTitle);
        return previewPanel;
    }

    private Control BuildPropertiesPanel()
    {
        var propertiesPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = panelColor,
            Padding = new Padding(15),
            Margin = new Padding(8)
        };

        var propertiesTitle = CreateLabel("CLIP PROPERTIES", 13, FontStyle.Bold);
        propertiesTitle.Dock = DockStyle.Top;
        propertiesTitle.Height = 36;

        _selectedClipLabel.Text = "No clip selected";
        _selectedClipLabel.ForeColor = Color.White;
        _selectedClipLabel.Font = new Font("Segoe UI", 11);
        _selectedClipLabel.Dock = DockStyle.Top;
        _selectedClipLabel.Height = 30;

        _selectedClipType.Text = "Type: -";
        _selectedClipType.ForeColor = Color.LightGray;
        _selectedClipType.Font = new Font("Segoe UI", 10);
        _selectedClipType.Dock = DockStyle.Top;
        _selectedClipType.Height = 26;

        var move = CreateButton("Move", accentColor, 70);
        move.Click += (_, _) => MoveSelectedClip();

        var trim = CreateButton("Trim", accentColor, 70);
        trim.Click += (_, _) => TrimSelectedClip();

        // Start / Trim in / Trim out, one per row, with the button next to the row it applies.
        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 126,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = panelColor
        };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        editor.Controls.Add(FieldLabel("Start (s)"), 0, 0);
        editor.Controls.Add(_start, 1, 0);
        editor.Controls.Add(move, 2, 0);
        editor.Controls.Add(FieldLabel("Trim in (s)"), 0, 1);
        editor.Controls.Add(_trimIn, 1, 1);
        editor.Controls.Add(FieldLabel("Trim out (s)"), 0, 2);
        editor.Controls.Add(_trimOut, 1, 2);
        editor.Controls.Add(trim, 2, 2);

        propertiesPanel.Controls.Add(_selectedClipDetails);
        propertiesPanel.Controls.Add(editor);
        propertiesPanel.Controls.Add(_selectedClipType);
        propertiesPanel.Controls.Add(_selectedClipLabel);
        propertiesPanel.Controls.Add(propertiesTitle);
        return propertiesPanel;
    }

    private Control BuildTimelinePanel()
    {
        var timelineContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = panelColor,
            Padding = new Padding(10),
            Margin = new Padding(8)
        };

        var timelineHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = panelColor
        };

        var timelineTitle = CreateLabel("TIMELINE", 14, FontStyle.Bold);
        timelineTitle.Dock = DockStyle.Left;
        timelineTitle.Width = 160;
        timelineTitle.TextAlign = ContentAlignment.MiddleLeft;

        var zoomIn = CreateButton("+", accentColor, 35);
        zoomIn.Click += (_, _) => ChangeZoom(0.2f);

        var zoomOut = CreateButton("-", accentColor, 35);
        zoomOut.Click += (_, _) => ChangeZoom(-0.2f);

        var zoomLabel = new Label
        {
            Text = "Zoom",
            ForeColor = Color.White,
            Width = 64,
            Height = 35,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var zoomControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 170,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = panelColor
        };

        zoomControls.Controls.Add(zoomLabel);
        zoomControls.Controls.Add(zoomOut);
        zoomControls.Controls.Add(zoomIn);

        timelineHeader.Controls.Add(zoomControls);
        timelineHeader.Controls.Add(timelineTitle);

        _timelineScroll.Dock = DockStyle.Fill;
        _timelineScroll.AutoScroll = true;
        _timelineScroll.BackColor = backgroundColor;

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 28;
        _statusLabel.ForeColor = Color.LightGray;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;

        timelineContainer.Controls.Add(_timelineScroll);
        timelineContainer.Controls.Add(_statusLabel);
        timelineContainer.Controls.Add(timelineHeader);
        return timelineContainer;
    }

    // ----- Drawing -----

    private void RefreshTimeline()
    {
        Scene scene;
        try
        {
            scene = Timeline;
        }
        catch (Exception ex)
        {
            _statusLabel.Text = ex.Message;
            return;
        }

        if (_selectedClip is not null && scene.FindParentOf(_selectedClip) is null)
            ClearSelection();

        RefreshTree(scene);
        DrawTimeline(scene);

        int count = 0;
        ITimelineIterator iterator = new TimelineClipIterator(scene);
        while (iterator.HasNext())
        {
            iterator.Next();
            count++;
        }

        var access = _timelines.CanEdit(_project) ? "" : "  |  View only for your role";
        _statusLabel.Text =
            $"Scene: {scene.Name}  |  Clips: {count}  |  Length: {TimelineFormat.Time(scene.End)}  |  " +
            $"Zoom: {_zoom * 100:0}%{access}";
    }

    private void RefreshTree(Scene scene)
    {
        _refreshingTree = true;
        _tree.BeginUpdate();
        _tree.Nodes.Clear();
        _tree.Nodes.Add(CreateNode(scene));
        _tree.ExpandAll();
        _tree.EndUpdate();
        _refreshingTree = false;
    }

    // Uses only ITimelineItem: the same code for scenes, tracks, layers and clips.
    private TreeNode CreateNode(ITimelineItem item)
    {
        var node = new TreeNode($"{item.Kind}: {item.Name}")
        {
            Tag = item,
            Checked = item.IsEnabled,
            ForeColor = item.IsEnabled ? Color.White : Color.Gray
        };

        foreach (var child in item.Children)
            node.Nodes.Add(CreateNode(child));

        if (ReferenceEquals(item, _selectedItem) || ReferenceEquals(item, _selectedClip))
            _tree.SelectedNode = node;

        return node;
    }

    private void DrawTimeline(Scene scene)
    {
        _timelineScroll.Controls.Clear();

        float pixelsPerSecond = PixelsPerSecond * _zoom;
        double seconds = Math.Max(60, Math.Ceiling(scene.End.TotalSeconds / 10) * 10 + 10);
        int clipAreaWidth = (int)(seconds * pixelsPerSecond);

        var rows = new List<(string Name, bool Enabled, Layer Layer)>();
        CollectLayers(scene, "", true, rows);

        var canvas = new Panel
        {
            Width = LabelWidth + clipAreaWidth,
            Height = 32 + rows.Count * 66,
            BackColor = backgroundColor
        };

        canvas.Controls.Add(CreateRuler(seconds, pixelsPerSecond, clipAreaWidth));

        int y = 32;
        foreach (var row in rows)
        {
            canvas.Controls.Add(CreateLayerRow(row.Name, row.Enabled, row.Layer, y, pixelsPerSecond, clipAreaWidth));
            y += 66;
        }

        if (rows.Count == 0)
        {
            canvas.Controls.Add(new Label
            {
                Text = "No tracks or layers available",
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(15, 40)
            });
        }

        _timelineScroll.Controls.Add(canvas);
    }

    // One row per layer; a layer is off when it or any parent is disabled.
    private static void CollectLayers(ITimelineItem item, string path, bool enabled,
                                      List<(string Name, bool Enabled, Layer Layer)> rows)
    {
        enabled &= item.IsEnabled;

        if (item is Layer layer)
        {
            rows.Add(($"{path}{layer.Name}", enabled, layer));
            return;
        }

        var prefix = item is Scene ? path : $"{path}{item.Name} › ";
        foreach (var child in item.Children)
            CollectLayers(child, prefix, enabled, rows);
    }

    private Control CreateRuler(double seconds, float pixelsPerSecond, int clipAreaWidth)
    {
        var ruler = new Panel
        {
            Location = new Point(0, 0),
            Width = LabelWidth + clipAreaWidth,
            Height = 30,
            BackColor = Color.FromArgb(42, 48, 59)
        };

        for (int s = 0; s <= seconds; s += 5)
        {
            ruler.Controls.Add(new Label
            {
                Text = $"{s}s",
                Location = new Point(LabelWidth + (int)(s * pixelsPerSecond), 6),
                AutoSize = true,
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 8)
            });
        }
        return ruler;
    }

    private Panel CreateLayerRow(string name, bool enabled, Layer layer, int y,
                                 float pixelsPerSecond, int clipAreaWidth)
    {
        var row = new Panel
        {
            Location = new Point(0, y),
            Width = LabelWidth + clipAreaWidth,
            Height = 62,
            BackColor = Color.FromArgb(39, 45, 55)
        };

        var nameLabel = new Label
        {
            Text = enabled ? name : name + "  (off)",
            Width = LabelWidth - 5,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(49, 57, 70),
            ForeColor = enabled ? Color.White : Color.Gray,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        foreach (var child in layer.Children)
        {
            if (child is not Clip clip)
                continue;

            bool selected = clip == _selectedClip;
            bool on = enabled && clip.IsEnabled;
            var color = !on ? disabledColor
                      : selected ? Color.FromArgb(35, 165, 220)
                      : clip.Type == AssetType.Audio ? audioColor
                      : clipColor;

            var clipButton = new Button
            {
                Text = clip.Name,
                Location = new Point(LabelWidth + (int)(clip.Start.TotalSeconds * pixelsPerSecond), 5),
                Width = Math.Max(24, (int)(clip.Length.TotalSeconds * pixelsPerSecond)),
                Height = 52,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Tag = clip,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };

            clipButton.FlatAppearance.BorderSize = selected ? 2 : 0;
            clipButton.FlatAppearance.BorderColor = Color.White;
            clipButton.Click += (_, _) => SelectClip(clip);

            row.Controls.Add(clipButton);
        }

        row.Controls.Add(nameLabel);
        return row;
    }

    // ----- Selection -----

    private void OnTreeSelected(TreeNode? node)
    {
        if (_refreshingTree || node?.Tag is not ITimelineItem item)
            return;

        _selectedItem = item;
        if (item is Clip clip)
            SelectClip(clip);
    }

    private void SelectClip(Clip clip)
    {
        _selectedClip = clip;
        _selectedItem = clip;
        UpdateSelectedClipProperties(clip);
        RefreshTimeline();
    }

    private void ClearSelection()
    {
        _selectedClip = null;
        _selectedItem = null;
        _selectedClipLabel.Text = "No clip selected";
        _selectedClipType.Text = "Type: -";
        _selectedClipDetails.Clear();
    }

    private void UpdateSelectedClipProperties(Clip clip)
    {
        _selectedClipLabel.Text = $"Name: {clip.Name}";

        _selectedClipType.Text = clip.Asset == null
            ? "Type: Sample Clip"
            : $"Type: {clip.Asset.Type}";

        _start.Value = Seconds(clip.Start);
        _trimIn.Value = Seconds(clip.TrimIn);
        _trimOut.Value = Seconds(clip.TrimOut);

        var details = new List<string>
        {
            $"On timeline: {TimelineFormat.Time(clip.Start)} - {TimelineFormat.Time(clip.End)}",
            $"Length: {clip.Length.TotalSeconds:0.#}s of {clip.SourceLength.TotalSeconds:0.#}s"
        };

        if (clip.Asset != null)
        {
            var metadata = clip.Asset.Metadata;

            details.Add($"Format: {metadata.Format}");
            details.Add($"File Path: {clip.Asset.SourcePath}");

            if (metadata.Width is not null && metadata.Height is not null)
                details.Add($"Resolution: {metadata.Width} x {metadata.Height}");
        }
        else
        {
            details.Add("No imported asset is attached to this clip.");
        }

        details.Add("");
        details.Add("FLYWEIGHT STYLE");
        details.Add($"Style Format: {clip.Style.Format}");
        details.Add($"Style Resolution: {clip.Style.Resolution}");

        _selectedClipDetails.Text = string.Join(Environment.NewLine, details);
    }

    // ----- Changes (all through ITimelineService) -----

    public void AddAssetToTimeline(IAsset asset)
    {
        if (asset == null)
            return;

        Clip? clip = null;
        if (Ui.Run(this, () => clip = _timelines.AddClip(_project, asset, TargetLayer())))
        {
            SelectClip(clip!);
            _statusLabel.Text = $"Added to Timeline: {asset.Name}";
        }
    }

    private void AddNewClip()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select Media File",
            Multiselect = false,
            Filter =
                "Media Files|*.mp4;*.mov;*.avi;*.mkv;*.wmv;*.mp3;*.wav;*.aac;*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.txt|" +
                "All Files|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        // Import the selected file into the current project, then put it on the timeline.
        IAsset? asset = null;
        if (Ui.Run(this, () => asset = _assetService.ImportAsset(_project, dialog.FileName)))
            AddAssetToTimeline(asset!);
    }

    private void RemoveSelectedClip()
    {
        if (!RequireClip())
            return;

        StopPlayback();
        if (Ui.Run(this, () => _timelines.RemoveClip(_project, _selectedClip!)))
            ClearSelection();

        RefreshTimeline();
    }

    private void MoveSelectedClip()
    {
        if (!RequireClip())
            return;

        Ui.Run(this, () => _timelines.MoveClip(_project, _selectedClip!, TimeSpan.FromSeconds((double)_start.Value)));
        UpdateSelectedClipProperties(_selectedClip!);
        RefreshTimeline();
    }

    private void TrimSelectedClip()
    {
        if (!RequireClip())
            return;

        Ui.Run(this, () => _timelines.TrimClip(_project, _selectedClip!,
            TimeSpan.FromSeconds((double)_trimIn.Value),
            TimeSpan.FromSeconds((double)_trimOut.Value)));
        UpdateSelectedClipProperties(_selectedClip!);
        RefreshTimeline();
    }

    private void ReorderSelected(int offset)
    {
        if (_selectedItem is null || _selectedItem is Scene)
        {
            Ui.Info(this, "Select a track, layer or clip in the composition tree first.", "Reorder");
            return;
        }

        Ui.Run(this, () => _timelines.Reorder(_project, _selectedItem, offset));
        RefreshTimeline();
    }

    private void OnTreeChecked(TreeViewEventArgs e)
    {
        if (_refreshingTree || e.Node?.Tag is not ITimelineItem item)
            return;

        Ui.Run(this, () => _timelines.SetEnabled(_project, item, e.Node.Checked));

        // Redraw after the check event finishes, from the timeline's real state.
        BeginInvoke(new Action(RefreshTimeline));
    }

    private void AddTrack()
    {
        var number = Timeline.Children.Count + 1;
        Ui.Run(this, () => _selectedItem = _timelines.AddTrack(_project, $"Track {number}"));
        RefreshTimeline();
    }

    private void AddLayer()
    {
        var track = _selectedItem as Track
                    ?? (_selectedItem is not null ? Timeline.FindParentOf(_selectedItem) as Track : null);
        if (track is null)
        {
            Ui.Info(this, "Select a track (or one of its layers) in the composition tree first.", "Add layer");
            return;
        }

        Ui.Run(this, () => _selectedItem = _timelines.AddLayer(_project, track, $"Layer {track.Children.Count + 1}"));
        RefreshTimeline();
    }

    /// <summary>The layer selected in the tree, or the layer of the selected clip; null lets the service choose.</summary>
    private Layer? TargetLayer()
        => _selectedItem as Layer
           ?? (_selectedClip is not null ? Timeline.FindParentOf(_selectedClip) as Layer : null);

    private bool RequireClip()
    {
        if (_selectedClip != null)
            return true;

        Ui.Info(this, "Please select a clip first.", "Timeline");
        return false;
    }

    // ----- Playback -----

    private void PlaySelectedClip()
    {
        if (_selectedClip == null)
        {
            Ui.Info(this, "Select a clip first.", "Preview");
            return;
        }

        if (_selectedClip.Asset == null)
        {
            Ui.Info(this, "This is a sample clip and has no media file.", "Preview");
            return;
        }

        if (_selectedClip.Asset.Type != AssetType.Video)
        {
            Ui.Info(this, "Select a video asset to play it in the preview.", "Preview");
            return;
        }

        string path = _selectedClip.Asset.SourcePath;

        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            MessageBox.Show(
                "The original video file could not be found.",
                "Preview",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        try
        {
            StopPlayback();

            _currentMedia = new LibVLCSharp.Shared.Media(
                _libVLC!,
                path,
                LibVLCSharp.Shared.FromType.FromPath);

            // Play only the trimmed part of the clip.
            _currentMedia.AddOption($":start-time={_selectedClip.TrimIn.TotalSeconds:0.###}");
            _currentMedia.AddOption($":stop-time={(_selectedClip.SourceLength - _selectedClip.TrimOut).TotalSeconds:0.###}");

            _mediaPlayer!.Play(_currentMedia);

            _statusLabel.Text = $"Playing: {_selectedClip.Name}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not play this video:\n{ex.Message}",
                "Playback Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void PausePlayback()
    {
        if (_mediaPlayer == null)
            return;

        _mediaPlayer.Pause();
        _statusLabel.Text = "Playback paused";
    }

    private void StopPlayback()
    {
        if (_mediaPlayer == null)
            return;

        _mediaPlayer.Stop();

        _currentMedia?.Dispose();
        _currentMedia = null;
    }

    private void ChangeZoom(float amount)
    {
        _zoom = Math.Clamp(_zoom + amount, 0.6f, 2.0f);
        RefreshTimeline();
    }

    private void DisposeVideo()
    {
        _mediaPlayer?.Stop();

        _currentMedia?.Dispose();
        _currentMedia = null;

        _mediaPlayer?.Dispose();
        _mediaPlayer = null;

        _libVLC?.Dispose();
        _libVLC = null;
    }

    // ----- Small helpers -----

    private static decimal Seconds(TimeSpan time) => Math.Round((decimal)time.TotalSeconds, 1);

    private static NumericUpDown SecondsBox() => new()
    {
        DecimalPlaces = 1,
        Increment = 0.5m,
        Maximum = 36000,
        Width = 70,
        Margin = new Padding(3, 6, 3, 3)
    };

    private static Label FieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = Color.LightGray,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(0, 10, 6, 0)
    };

    private Button CreateButton(
        string text,
        Color color,
        int width)
    {
        var button = new Button
        {
            Text = text,
            Width = width,
            Height = 35,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Margin = new Padding(3)
        };

        button.FlatAppearance.BorderSize = 0;

        return button;
    }

    private Label CreateLabel(
        string text,
        float size,
        FontStyle style)
    {
        return new Label
        {
            Text = text,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", size, style),
            AutoSize = true
        };
    }
}
