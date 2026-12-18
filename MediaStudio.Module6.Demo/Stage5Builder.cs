using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaStudio.Module6.Presets;

namespace MediaStudio.Module6.Demo;

/// <summary>Stage 5: building export settings step by step (Builder).</summary>
public static class Stage5Builder
{
    public static void Run()
    {
        Console.WriteLine();
        Console.WriteLine("=== Stage 5: export settings (Builder) ===");
        Console.WriteLine();

        var custom = new ExportSettingsBuilder()
            .Container("mp4")
            .VideoSize(1280, 720, 24)
            .VideoBitrate(3000)
            .AudioBitrate(96)
            .LimitDuration(TimeSpan.FromSeconds(60))
            .Build();
        Console.WriteLine($"Custom settings: {custom}");
        Console.WriteLine($"  max length: {custom.MaxDuration}, with source assets: {custom.PackageSourceAssets}");

        var audio = new ExportSettingsBuilder().Container("mp3").AudioBitrate(128).Build();
        Console.WriteLine($"Audio only: {audio} (audio only: {audio.IsAudioOnly})");

        Try("no container", () => new ExportSettingsBuilder().Container("").Build());
        Try("width without height", () => new ExportSettingsBuilder().Container("mp4").VideoSize(1920, 0, 30).Build());
    }

    private static void Try(string what, Func<ExportSettings> build)
    {
        try
        {
            build();
            Console.WriteLine($"  {what}: built (unexpected)");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  refused: {what} -> {ex.Message}");
        }
    }
}
