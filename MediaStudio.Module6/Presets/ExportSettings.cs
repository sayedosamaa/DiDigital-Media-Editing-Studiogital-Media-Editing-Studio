using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Presets;

/// <summary>What an export will produce: format, size and quality. A preset fills it in.</summary>
public record ExportSettings(
    string Container,
    int Width,
    int Height,
    int FrameRate,
    int VideoBitrateKbps,
    int AudioBitrateKbps,
    TimeSpan? MaxDuration,
    bool PackageSourceAssets)
{
    public bool IsAudioOnly => Width == 0 && Height == 0;

    public override string ToString() => IsAudioOnly
        ? $"{Container.ToUpperInvariant()} audio, {AudioBitrateKbps} kbps"
        : $"{Container.ToUpperInvariant()} {Width}x{Height} @ {FrameRate}fps, {VideoBitrateKbps} kbps";
}
