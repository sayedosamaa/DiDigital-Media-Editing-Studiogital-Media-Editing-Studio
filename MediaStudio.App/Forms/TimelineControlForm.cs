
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

namespace MediaStudio.App.Forms;

public sealed partial class TimelineControlForm : Form
{
    private readonly Scene _scene;
    private readonly Project _project;
    private readonly IAssetService _assetService;

    private readonly FlowLayoutPanel _timelineRows = new();
    private readonly Panel _timelineScroll = new();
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

    private readonly Label _statusLabel = new();

    private readonly VideoView _videoView = new();

    private LibVLCSharp.Shared.LibVLC? _libVLC;
    private LibVLCSharp.Shared.MediaPlayer? _mediaPlayer;
    private LibVLCSharp.Shared.Media? _currentMedia;

    private Clip? _selectedClip;
    private int _newClipNumber = 1;
    private float _zoom = 1.0f;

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

    public TimelineControlForm(
        Scene scene,
        Project project,
        IAssetService assetService)
    {
        _scene = scene ?? throw new ArgumentNullException(nameof(scene));
        _project = project ?? throw new ArgumentNullException(nameof(project));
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

        FormClosed += (_, _) => DisposeVideo();
    }

    private void BuildInterface()
    {
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            BackColor = backgroundColor
        };

        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));

        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        Controls.Add(main);

        // TOOLBAR

        var toolbar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = panelColor,
            Padding = new Padding(15)
        };

        var title = new Label
        {
            Text = "MEDIA STUDIO  |  EDITOR",
            Dock = DockStyle.Left,
            Width = 350,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.White
        };

        var playButton = CreateButton(
            "▶ Play",
            Color.FromArgb(45, 145, 100),
            90);

        playButton.Click += (_, _) => PlaySelectedClip();

        var pauseButton = CreateButton(
            "⏸ Pause",
            Color.FromArgb(180, 125, 45),
            90);

        pauseButton.Click += (_, _) => PausePlayback();

        var stopButton = CreateButton(
            "■ Stop",
            Color.FromArgb(170, 65, 65),
            80);

        stopButton.Click += (_, _) => StopPlayback();

        var addButton = CreateButton(
            "+ Add Clip",
            accentColor,
            110);

        addButton.Click += (_, _) => AddNewClip();

        var removeButton = CreateButton(
            "Remove",
            Color.FromArgb(170, 65, 65),
            85);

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

        main.Controls.Add(toolbar, 0, 0);
        main.SetColumnSpan(toolbar, 2);

        // VIDEO PREVIEW

        var previewPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(15, 17, 22),
            Padding = new Padding(15),
            Margin = new Padding(8)
        };

        var previewTitle = CreateLabel(
            "VIDEO PREVIEW",
            12,
            FontStyle.Bold);

        previewTitle.Dock = DockStyle.Top;
        previewTitle.Height = 30;

        _videoView.Dock = DockStyle.Fill;
        _videoView.BackColor = Color.Black;
        _videoView.MediaPlayer = _mediaPlayer;

        previewPanel.Controls.Add(_videoView);
        previewPanel.Controls.Add(previewTitle);

        main.Controls.Add(previewPanel, 0, 1);

        // PROPERTIES

        var propertiesPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = panelColor,
            Padding = new Padding(15),
            Margin = new Padding(8)
        };

        var propertiesTitle = CreateLabel(
            "CLIP PROPERTIES",
            13,
            FontStyle.Bold);

        propertiesTitle.Dock = DockStyle.Top;
        propertiesTitle.Height = 40;

        _selectedClipLabel.Text = "No clip selected";
        _selectedClipLabel.ForeColor = Color.White;
        _selectedClipLabel.Font = new Font("Segoe UI", 11);
        _selectedClipLabel.Dock = DockStyle.Top;
        _selectedClipLabel.Height = 45;

        _selectedClipType.Text = "Type: -";
        _selectedClipType.ForeColor = Color.LightGray;
        _selectedClipType.Font = new Font("Segoe UI", 10);
        _selectedClipType.Dock = DockStyle.Top;
        _selectedClipType.Height = 35;

        propertiesPanel.Controls.Add(_selectedClipDetails);
        propertiesPanel.Controls.Add(_selectedClipType);
        propertiesPanel.Controls.Add(_selectedClipLabel);
        propertiesPanel.Controls.Add(propertiesTitle);

        main.Controls.Add(propertiesPanel, 1, 1);

        // TIMELINE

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

        var timelineTitle = CreateLabel(
            "TIMELINE",
            14,
            FontStyle.Bold);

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
            Width = 50,
            Height = 35,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var zoomControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 150,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = panelColor
        };

        zoomControls.Controls.Add(zoomLabel);
        zoomControls.Controls.Add(zoomOut);
        zoomControls.Controls.Add(zoomIn);

        timelineHeader.Controls.Add(zoomControls);
        timelineHeader.Controls.Add(timelineTitle);

        _ruler = new Panel
        {
            Dock = DockStyle.Top,
            Height = 35,
            BackColor = Color.FromArgb(42, 48, 59)
        };

        _timelineScroll.Dock = DockStyle.Fill;
        _timelineScroll.AutoScroll = true;
        _timelineScroll.BackColor = backgroundColor;

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 28;
        _statusLabel.ForeColor = Color.LightGray;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;

        timelineContainer.Controls.Add(_timelineScroll);
        timelineContainer.Controls.Add(_statusLabel);
        timelineContainer.Controls.Add(_ruler);
        timelineContainer.Controls.Add(timelineHeader);

        main.Controls.Add(timelineContainer, 0, 2);
        main.SetColumnSpan(timelineContainer, 2);
    }

    private Panel? _ruler;

    // PUBLIC METHOD: called when an asset is sent from AssetsPanel.

    public void AddAssetToTimeline(IAsset asset)
    {
        if (asset == null)
            return;

        var layer = FindFirstLayer(_scene);

        if (layer == null)
        {
            MessageBox.Show(
                "No layer is available in the timeline.",
                "Timeline",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        var clip = new Clip(asset);

        layer.Add(clip);

        _selectedClip = clip;
        UpdateSelectedClipProperties(clip);
        RefreshTimeline();
    }

    private void RefreshTimeline()
    {
        if (_ruler == null)
            return;

        _timelineScroll.Controls.Clear();

        int clipAreaWidth = (int)(1400 * _zoom);
        int canvasWidth = 160 + clipAreaWidth;

        var canvas = new Panel
        {
            Width = canvasWidth,
            Height = 500,
            BackColor = backgroundColor
        };

        _ruler.Controls.Clear();

        var rulerLabels = new FlowLayoutPanel
        {
            Location = new Point(160, 0),
            Width = clipAreaWidth,
            Height = 35,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        for (int i = 0; i <= 10; i++)
        {
            rulerLabels.Controls.Add(new Label
            {
                Text = $"{i * 5}s",
                Width = (int)(140 * _zoom),
                Height = 30,
                ForeColor = Color.Silver,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9)
            });
        }

        _ruler.Controls.Add(rulerLabels);

        var rows = new FlowLayoutPanel
        {
            Location = new Point(0, 0),
            Width = canvasWidth,
            Height = 450,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = backgroundColor
        };

        var layerRows = new List<(string Name, List<Clip> Clips)>();

        CollectLayerRows(_scene, layerRows);

        foreach (var layerRow in layerRows)
        {
            rows.Controls.Add(
                CreateLayerRow(
                    layerRow.Name,
                    layerRow.Clips,
                    clipAreaWidth));
        }

        if (layerRows.Count == 0)
        {
            rows.Controls.Add(new Label
            {
                Text = "No tracks or layers available",
                ForeColor = Color.Gray,
                AutoSize = true,
                Padding = new Padding(15)
            });
        }

        canvas.Controls.Add(rows);
        _timelineScroll.Controls.Add(canvas);

        int count = 0;

        ITimelineIterator iterator =
            new TimelineClipIterator(_scene);

        while (iterator.HasNext())
        {
            iterator.Next();
            count++;
        }

        _statusLabel.Text =
            $"Scene: {_scene.Name} | Total Clips: {count} | Zoom: {_zoom * 100:0}%";
    }

    private Panel CreateLayerRow(
        string layerName,
        List<Clip> clips,
        int clipAreaWidth)
    {
        var row = new Panel
        {
            Width = 160 + clipAreaWidth,
            Height = 70,
            BackColor = Color.FromArgb(39, 45, 55),
            Margin = new Padding(0, 3, 0, 3)
        };

        var nameLabel = new Label
        {
            Text = layerName,
            Width = 155,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(49, 57, 70),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        var clipsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = false,
            BackColor = Color.Transparent,
            Padding = new Padding(5)
        };

        foreach (var clip in clips)
        {
            bool selected = clip == _selectedClip;

            var clipButton = new Button
            {
                Text = "▶  " + clip.Name,
                Width = (int)(140 * _zoom),
                Height = 54,
                FlatStyle = FlatStyle.Flat,
                BackColor = selected
                    ? Color.FromArgb(35, 165, 220)
                    : clipColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Margin = new Padding(3),
                Tag = clip,
                TextAlign = ContentAlignment.MiddleCenter
            };

            clipButton.FlatAppearance.BorderSize = selected ? 2 : 0;
            clipButton.FlatAppearance.BorderColor = Color.White;

            clipButton.Click += (_, _) => SelectClip(clip);

            clipsPanel.Controls.Add(clipButton);
        }

        row.Controls.Add(clipsPanel);
        row.Controls.Add(nameLabel);

        return row;
    }

    private void CollectLayerRows(
        ITimelineItem item,
        List<(string Name, List<Clip> Clips)> rows)
    {
        if (item is Scene scene)
        {
            foreach (var child in scene.Children)
                CollectLayerRows(child, rows);
        }
        else if (item is MediaStudio.Module3.Composite.Track track)
        {
            foreach (var child in track.Children)
                CollectLayerRows(child, rows);
        }
        else if (item is Layer layer)
        {
            var clips = new List<Clip>();
            CollectClips(layer, clips);
            rows.Add((layer.Name, clips));
        }
    }

    private void CollectClips(
        ITimelineItem item,
        List<Clip> clips)
    {
        if (item is Clip clip)
        {
            clips.Add(clip);
            return;
        }

        if (item is Layer layer)
        {
            foreach (var child in layer.Children)
                CollectClips(child, clips);
        }
        else if (item is MediaStudio.Module3.Composite.Track track)
        {
            foreach (var child in track.Children)
                CollectClips(child, clips);
        }
        else if (item is Scene scene)
        {
            foreach (var child in scene.Children)
                CollectClips(child, clips);
        }
    }

    private void SelectClip(Clip clip)
    {
        _selectedClip = clip;
        UpdateSelectedClipProperties(clip);
        RefreshTimeline();
    }

    private void UpdateSelectedClipProperties(Clip clip)
    {
        _selectedClipLabel.Text = $"Name: {clip.Name}";

        _selectedClipType.Text = clip.Asset == null
            ? "Type: Sample Clip"
            : $"Type: {clip.Asset.Type}";

        var details = new List<string>();

        if (clip.Asset != null)
        {
            var metadata = clip.Asset.Metadata;

            details.Add($"Format: {metadata.Format}");
            details.Add($"File Path: {clip.Asset.SourcePath}");

            if (metadata.Width is not null && metadata.Height is not null)
                details.Add($"Resolution: {metadata.Width} x {metadata.Height}");

            if (metadata.Duration is { } duration)
                details.Add($"Duration: {duration}");

            details.Add("");
            details.Add("FLYWEIGHT STYLE");
            details.Add($"Style Format: {clip.Style.Format}");
            details.Add($"Style Resolution: {clip.Style.Resolution}");
        }
        else
        {
            details.Add("No imported asset is attached to this clip.");
            details.Add("");
            details.Add("FLYWEIGHT STYLE");
            details.Add($"Style Format: {clip.Style.Format}");
            details.Add($"Style Resolution: {clip.Style.Resolution}");
        }

        _selectedClipDetails.Text =
            string.Join(Environment.NewLine, details);

        _statusLabel.Text = $"Selected Clip: {clip.Name}";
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

        try
        {
            // Import the selected file into the current project.
            IAsset asset = _assetService.ImportAsset(
                _project,
                dialog.FileName);

            // Create a real timeline clip using the imported asset.
            AddAssetToTimeline(asset);

            _statusLabel.Text = $"Added to Timeline: {asset.Name}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not import this file:\n{ex.Message}",
                "Import Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private Layer? FindFirstLayer(ITimelineItem item)
    {
        if (item is Layer layer)
            return layer;

        if (item is Scene scene)
        {
            foreach (var child in scene.Children)
            {
                var result = FindFirstLayer(child);
                if (result != null)
                    return result;
            }
        }
        else if (item is MediaStudio.Module3.Composite.Track track)
        {
            foreach (var child in track.Children)
            {
                var result = FindFirstLayer(child);
                if (result != null)
                    return result;
            }
        }

        return null;
    }

    private void RemoveSelectedClip()
    {
        if (_selectedClip == null)
        {
            MessageBox.Show(
                "Please select a clip first.",
                "Timeline",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        StopPlayback();

        if (RemoveClipFromParent(_scene, _selectedClip))
        {
            _selectedClip = null;
            _selectedClipLabel.Text = "No clip selected";
            _selectedClipType.Text = "Type: -";
            _selectedClipDetails.Clear();

            RefreshTimeline();
        }
    }

    // Removes only the selected clip.

    private bool RemoveClipFromParent(
        ITimelineItem parent,
        Clip clip)
    {
        if (parent is Scene scene)
        {
            foreach (var child in scene.Children)
            {
                if (RemoveClipFromParent(child, clip))
                    return true;
            }
        }
        else if (parent is MediaStudio.Module3.Composite.Track track)
        {
            foreach (var child in track.Children)
            {
                if (RemoveClipFromParent(child, clip))
                    return true;
            }
        }
        else if (parent is Layer layer)
        {
            foreach (var child in layer.Children)
            {
                if (child == clip)
                {
                    layer.Remove(child);
                    return true;
                }
            }
        }

        return false;
    }

    private void PlaySelectedClip()
    {
        if (_selectedClip == null)
        {
            MessageBox.Show(
                "Select a clip first.",
                "Preview",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        if (_selectedClip.Asset == null)
        {
            MessageBox.Show(
                "This is a sample clip and has no media file.",
                "Preview",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        if (_selectedClip.Asset.Type != AssetType.Video)
        {
            MessageBox.Show(
                "Select a video asset to play it in the preview.",
                "Preview",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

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

        _statusLabel.Text = "Playback stopped";
    }

    private void ChangeZoom(float amount)
    {
        _zoom += amount;

        if (_zoom < 0.6f)
            _zoom = 0.6f;

        if (_zoom > 2.0f)
            _zoom = 2.0f;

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
