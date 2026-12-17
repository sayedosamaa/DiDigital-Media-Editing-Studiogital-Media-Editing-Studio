
using MediaStudio.Core;
using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;

namespace MediaStudio.App.Forms;

/// <summary>
/// The "Assets" tab: import files, list them, preview the selected one, remove it.
/// Every action goes through IAssetService, which checks the user's role.
/// </summary>
internal sealed class AssetsPanel : UserControl
{
    private readonly Project _project;
    private readonly IAssetService _service;

    private readonly ListView _list = Ui.Table(
        ("Name", 190), ("Type", 70), ("Format", 70), ("Size", 90), ("Duration", 80));

    private readonly PictureBox _picture = new()
    {
        Dock = DockStyle.Top,
        Height = 220,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Color.FromArgb(245, 247, 250)
    };

    private readonly TextBox _details = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        BorderStyle = BorderStyle.None,
        BackColor = Color.White,
        ScrollBars = ScrollBars.Vertical
    };

    private readonly Label _hint = Ui.Hint("");
    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Success };

    // Raised when the user requests adding an asset to the timeline.
    public event Action<IAsset>? AddToTimelineRequested;

    public AssetsPanel(Project project, IAssetService service)
    {
        _project = project;
        _service = service;
        Dock = DockStyle.Fill;

        var import = Ui.PrimaryButton("Import files...");
        import.Click += (_, _) => ImportFiles();

        var remove = Ui.DangerButton("Remove selected");
        remove.Click += (_, _) => RemoveSelected();

        var addToTimeline = Ui.PrimaryButton("Add to Timeline");
        addToTimeline.Click += (_, _) => AddSelectedToTimeline();

        _list.MultiSelect = false;
        _list.Dock = DockStyle.Fill;
        _list.SelectedIndexChanged += (_, _) => ShowSelected();

        // Right side: picture on top, text details below.
        var details = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };
        details.Controls.Add(_details);
        details.Controls.Add(_picture);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(_list, 0, 0);
        body.Controls.Add(details, 1, 0);

        var column = Ui.Column(body, Ui.Row(import, remove, addToTimeline), _hint, _status);
        column.Dock = DockStyle.Fill;
        column.Padding = new Padding(8);
        Controls.Add(column);

        RefreshList();
    }

    // ----- Actions -----

    private void ImportFiles()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Import media files",
            Multiselect = true,
            Filter = BuildFilter()
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var imported = 0;
        var problems = new List<string>();

        foreach (var file in dialog.FileNames)
        {
            try
            {
                _service.ImportAsset(_project, file);
                imported++;
            }
            catch (PermissionDeniedException ex)
            {
                // Same answer for every file, so tell the user once and stop.
                problems.Add(ex.Message);
                break;
            }
            catch (Exception ex) when (ex is InvalidOperationException or NotSupportedException
                                           or ArgumentException or IOException)
            {
                problems.Add($"{Path.GetFileName(file)}: {ex.Message}");
            }
        }

        RefreshList();
        _status.Text = imported > 0 ? $"✓ Imported {imported} file(s)." : string.Empty;

        if (problems.Count > 0)
            Ui.Info(this, string.Join(Environment.NewLine, problems), "Some files were not imported");
    }

    private void RemoveSelected()
    {
        var asset = Ui.Selected<IAsset>(_list);
        if (asset is null)
        {
            Ui.Info(this, "Select an asset in the list first.", "Remove asset");
            return;
        }

        if (!Ui.Confirm(this, $"Remove '{asset.Name}' from this project? The file on disk is not deleted.", "Remove asset"))
            return;

        var ok = Ui.Run(this, () => _service.RemoveAsset(_project, asset.Id));
        RefreshList();
        _status.Text = ok ? $"✓ Removed {asset.Name}." : string.Empty;
    }

    private void AddSelectedToTimeline()
    {
        var asset = Ui.Selected<IAsset>(_list);
        if (asset is null)
        {
            Ui.Info(this, "Select an asset in the list first.", "Add to Timeline");
            return;
        }

        AddToTimelineRequested?.Invoke(asset);
        _status.Text = $"✓ Sent {asset.Name} to Timeline.";
    }

    // ----- Display -----

    private void RefreshList()
    {
        IReadOnlyList<IAsset> assets = Array.Empty<IAsset>();
        Ui.Run(this, () => assets = _service.GetAssets(_project));

        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var asset in assets)
        {
            var m = asset.Metadata;
            _list.Items.Add(new ListViewItem(new[]
            {
                asset.Name,
                asset.Type.ToString(),
                m.Format,
                FormatSize(m.SizeBytes),
                m.Duration is { } d ? FormatDuration(d) : "-"
            })
            { Tag = asset });
        }
        _list.EndUpdate();

        _hint.Text = assets.Count == 0
            ? "No assets yet. Click 'Import files...' to add images, audio, video or text. Only the Owner and Editors can import."
            : "Select an asset to see its preview and metadata.";

        ShowSelected();
    }

    private void ShowSelected()
    {
        var asset = Ui.Selected<IAsset>(_list);
        ShowImage(asset);

        if (asset is null)
        {
            _details.Text = string.Empty;
            return;
        }

        var m = asset.Metadata;
        var lines = new List<string>
        {
            asset.Name,
            asset.Describe().Replace("\r\n", "\n").Replace("\n", Environment.NewLine),
            string.Empty,
            $"Type: {asset.Type}",
            $"Format: {m.Format}",
            $"Size: {FormatSize(m.SizeBytes)}"
        };

        if (m.Width is not null && m.Height is not null)
            lines.Add($"Dimensions: {m.Width} x {m.Height}");
        if (m.Duration is { } duration)
            lines.Add($"Duration: {FormatDuration(duration)}");

        foreach (var item in m.Details.Where(d => d.Key is not
                     ("Format" or "FileName" or "SizeBytes" or "CreatedAt" or "Width" or "Height" or "Duration")))
            lines.Add($"{item.Key}: {item.Value}");

        _details.Text = string.Join(Environment.NewLine, lines);
    }

    private void ShowImage(IAsset? asset)
    {
        var old = _picture.Image;
        _picture.Image = null;
        old?.Dispose();

        if (asset is null || asset.Type != AssetType.Image)
            return;

        try
        {
            // Copy into a Bitmap so the file on disk is not locked.
            using var stream = File.OpenRead(asset.SourcePath);
            using var image = Image.FromStream(stream);
            _picture.Image = new Bitmap(image);
        }
        catch (Exception)
        {
            // The file may have moved or been deleted since the import: show no picture.
        }
    }

    // ----- Helpers -----

    private static string BuildFilter()
    {
        static string Pattern(IEnumerable<string> extensions) => string.Join(";", extensions.Select(e => "*" + e));

        var all = MediaExtensions.Image.Concat(MediaExtensions.Audio)
                                       .Concat(MediaExtensions.Video)
                                       .Concat(MediaExtensions.Text);

        return $"All media|{Pattern(all)}" +
               $"|Images|{Pattern(MediaExtensions.Image)}" +
               $"|Audio|{Pattern(MediaExtensions.Audio)}" +
               $"|Video|{Pattern(MediaExtensions.Video)}" +
               $"|Text|{Pattern(MediaExtensions.Text)}";
    }

    private static string FormatSize(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB" };
        double size = bytes;
        var unit = 0;
        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }
        return unit == 0 ? $"{bytes} B" : $"{size:0.#} {units[unit]}";
    }

    private static string FormatDuration(TimeSpan duration)
        => duration.TotalHours >= 1 ? duration.ToString(@"hh\:mm\:ss") : duration.ToString(@"mm\:ss");
}
