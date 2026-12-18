using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStudio.Module6.Presets;

/// <summary>Builder: builds ExportSettings step by step and checks the values in Build().</summary>
public class ExportSettingsBuilder
{
    private string _container = "";
    private int _width;
    private int _height;
    private int _frameRate;
    private int _videoKbps;
    private int _audioKbps;
    private TimeSpan? _maxDuration;
    private bool _packageSources;

    public ExportSettingsBuilder Container(string container)
    {
        _container = container;
        return this;
    }

    public ExportSettingsBuilder VideoSize(int width, int height, int frameRate)
    {
        _width = width;
        _height = height;
        _frameRate = frameRate;
        return this;
    }

    public ExportSettingsBuilder VideoBitrate(int kbps)
    {
        _videoKbps = kbps;
        return this;
    }

    public ExportSettingsBuilder AudioBitrate(int kbps)
    {
        _audioKbps = kbps;
        return this;
    }

    public ExportSettingsBuilder LimitDuration(TimeSpan max)
    {
        _maxDuration = max;
        return this;
    }

    public ExportSettingsBuilder WithSourceAssets()
    {
        _packageSources = true;
        return this;
    }

    public ExportSettings Build()
    {
        if (string.IsNullOrWhiteSpace(_container))
            throw new InvalidOperationException("A container (mp4, webm, ...) is required");

        if ((_width == 0) != (_height == 0))
            throw new InvalidOperationException("Width and height must both be set, or both 0 for audio only");

        if (_width < 0 || _height < 0 || _frameRate < 0 || _videoKbps < 0 || _audioKbps < 0)
            throw new InvalidOperationException("Sizes and bitrates cannot be negative");

        return new ExportSettings(
            _container, _width, _height, _frameRate,
            _videoKbps, _audioKbps, _maxDuration, _packageSources);
    }
}
