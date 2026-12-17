
using MediaStudio.Core;
using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;

namespace MediaStudio.App.Forms;

/// <summary>
/// The Assets tab: import files, list them, preview selected assets,
/// display metadata and remove assets.
/// </summary>
internal sealed class AssetsPanel : UserControl
{
    private readonly Project _project;
    private readonly IAssetService _service;

    private readonly ListView _list = Ui.Table(
        ("Name", 190), ("Type", 70), ("Format", 70),
        ("Size", 90), ("Duration", 80));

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
    private readonly Label _status = new()
    {
        AutoSize = true,
        ForeColor = Ui.Success
    };

    public AssetsPanel(Project project, IAssetService service)
    {
        _project = project;
        _service = service;
        Dock = DockStyle.Fill;

        var import = Ui.PrimaryButton("Import files...");
        import.Click += (_, _) => ImportFiles();

        var remove = Ui.DangerButton("Remove selected");
        remove.Click += (_, _) => RemoveSelected();

        _list.MultiSelect = false;
        _list.Dock = DockStyle.Fill;
        _list.SelectedIndexChanged += (_, _) => ShowSelected();

        // Right side: preview on top, metadata below.
        var details = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 0, 0, 0)
        };

        details.Controls.Add(_details);
        details.Controls.Add(_picture);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };

        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        body.Controls.Add(_list, 0, 0);
        body.Controls.Add(details, 1, 0);

        var column = Ui.Column(
            body,
            Ui.Row(import, remove),
            _hint,
            _status);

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
                problems.Add(ex.Message);
                break;
            }
            catch (Exception ex) when (
                ex is InvalidOperationException
                or NotSupportedException
                or ArgumentException
                or IOException)
            {
                problems.Add($"{Path.GetFileName(file)}: {ex.Message}");
            }
        }

        RefreshList();

        _status.Text = imported > 0
            ? $"✓ Imported {imported} file(s)."
            : string.Empty;

        if (problems.Count > 0)
        {
            Ui.Info(
                this,
                string.Join(Environment.NewLine, problems),
                "Some files were not imported");
        }
    }

    private void RemoveSelected()
    {
        var asset = Ui.Selected<IAsset>(_list);

        if (asset is null)
        {
            Ui.Info(
                this,
                "Select an asset in the list first.",
                "Remove asset");

            return;
        }

        if (!Ui.Confirm(
            this,
            $"Remove '{asset.Name}' from this project? The file on disk is not deleted.",
            "Remove asset"))
        {
            return;
        }

        var ok = Ui.Run(
            this,
            () => _service.RemoveAsset(_project, asset.Id));

        RefreshList();

        _status.Text = ok
            ? $"✓ Removed {asset.Name}."
            : string.Empty;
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
                m.Duration is { } d
                    ? FormatDuration(d)
                    : "-"
            })
            {
                Tag = asset
            });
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

        ShowPreview(asset);

        if (asset is null)
        {
            _details.Text = string.Empty;
            return;
        }

        var m = asset.Metadata;

        var lines = new List<string>
        {
            asset.Name,
            asset.Describe()
                .Replace("\r\n", "\n")
                .Replace("\n", Environment.NewLine),
            string.Empty,
            $"Type: {asset.Type}",
            $"Format: {m.Format}",
            $"Size: {FormatSize(m.SizeBytes)}"
        };

        if (m.Width is not null && m.Height is not null)
            lines.Add($"Dimensions: {m.Width} x {m.Height}");

        if (m.Duration is { } duration)
            lines.Add($"Duration: {FormatDuration(duration)}");

        foreach (var item in m.Details.Where(d =>
            d.Key is not (
                "Format" or "FileName" or "SizeBytes"
                or "CreatedAt" or "Width" or "Height" or "Duration")))
        {
            lines.Add($"{item.Key}: {item.Value}");
        }

        _details.Text = string.Join(Environment.NewLine, lines);
    }

    // ----- Preview -----

    private void ShowPreview(IAsset? asset)
    {
        var old = _picture.Image;

        _picture.Image = null;
        old?.Dispose();

        if (asset is null)
            return;

        try
        {
            if (asset.Type == AssetType.Image)
            {
                using var stream = File.OpenRead(asset.SourcePath);
                using var image = Image.FromStream(stream);

                _picture.Image = new Bitmap(image);
                return;
            }

            ShowSimulatedPreview(asset);
        }
        catch (Exception)
        {
            ShowPreviewCard(
                "PREVIEW UNAVAILABLE",
                "The original file could not be accessed.",
                asset);
        }
    }

    private void ShowSimulatedPreview(IAsset asset)
    {
        string type = asset.Type.ToString().ToUpperInvariant();

        string description = asset.Type.ToString() switch
        {
            "Audio" => "♪",
            "Video" => "▶",
            "Text" => "TXT",
            _ => "MEDIA"
        };

        string subtitle = asset.Type.ToString() switch
        {
            "Audio" => "Audio media preview",
            "Video" => "Video media preview",
            "Text" => ReadTextPreview(asset.SourcePath),
            _ => "Media asset"
        };

        ShowPreviewCard(description, subtitle, asset);
    }

    private void ShowPreviewCard(
        string title,
        string subtitle,
        IAsset asset)
    {
        const int width = 640;
        const int height = 360;

        var bitmap = new Bitmap(width, height);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            graphics.Clear(Color.FromArgb(30, 37, 52));

            using var accentBrush = new SolidBrush(
                Color.FromArgb(65, 115, 205));

            using var whiteBrush = new SolidBrush(Color.White);

            using var mutedBrush = new SolidBrush(
                Color.FromArgb(190, 200, 215));

            using var titleFont = new Font(
                "Arial", 23, FontStyle.Bold);

            using var subtitleFont = new Font(
                "Arial", 13, FontStyle.Regular);

            using var iconFont = new Font(
                "Arial", 42, FontStyle.Bold);

            // Icon background
            graphics.FillEllipse(
                accentBrush,
                265, 45, 110, 110);

            // Icon
            var iconSize = graphics.MeasureString(
                title, iconFont);

            graphics.DrawString(
                title,
                iconFont,
                whiteBrush,
                (width - iconSize.Width) / 2,
                72);

            // Asset name
            graphics.DrawString(
                asset.Name,
                titleFont,
                whiteBrush,
                new RectangleF(20, 190, 600, 45));

            // Description
            graphics.DrawString(
                subtitle,
                subtitleFont,
                mutedBrush,
                new RectangleF(20, 245, 600, 45));

            // Basic metadata
            string info =
                $"{asset.Type} | {asset.Metadata.Format} | " +
                $"{FormatSize(asset.Metadata.SizeBytes)}";

            if (asset.Metadata.Duration is { } duration)
                info += $" | {FormatDuration(duration)}";

            graphics.DrawString(
                info,
                subtitleFont,
                mutedBrush,
                new RectangleF(20, 310, 600, 30));
        }

        _picture.Image = bitmap;
    }

    private static string ReadTextPreview(string path)
    {
        try
        {
            using var reader = new StreamReader(path);

            string content = new string(
                reader.ReadToEnd()
                    .Take(250)
                    .ToArray());

            return string.IsNullOrWhiteSpace(content)
                ? "Empty text file"
                : content.Replace("\r", " ").Replace("\n", " ");
        }
        catch
        {
            return "Text preview unavailable";
        }
    }

    // ----- Helpers -----

    private static string BuildFilter()
    {
        static string Pattern(IEnumerable<string> extensions)
            => string.Join(";", extensions.Select(e => "*" + e));

        var all = MediaExtensions.Image
            .Concat(MediaExtensions.Audio)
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

        return unit == 0
            ? $"{bytes} B"
            : $"{size:0.#} {units[unit]}";
    }

    private static string FormatDuration(TimeSpan duration)
        => duration.TotalHours >= 1
            ? duration.ToString(@"hh\:mm\:ss")
            : duration.ToString(@"mm\:ss");
}
