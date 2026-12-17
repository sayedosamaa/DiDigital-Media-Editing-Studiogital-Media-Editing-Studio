
using MediaStudio.Core.Assets;
using MediaStudio.Module3.Flyweight;

namespace MediaStudio.Module3.Composite
{
    public class Clip : ITimelineItem
    {
        private static readonly ClipStyleFactory _styleFactory = new();

        public string Name { get; }

        // The original imported asset, if this clip was created from one.
        public IAsset? Asset { get; }

        public string? SourcePath => Asset?.SourcePath;

        public AssetType? Type => Asset?.Type;

        public AssetMetadata? Metadata => Asset?.Metadata;

        // Shared style provided by the Flyweight factory.
        public ClipStyle Style { get; }

        // For manually created or sample clips.
        public Clip(string name)
        {
            Name = name;
            Style = _styleFactory.GetStyle("Unknown", "Unknown");
        }

        // For clips created from imported assets.
        public Clip(IAsset asset)
        {
            Asset = asset ?? throw new ArgumentNullException(nameof(asset));
            Name = asset.Name;

            var metadata = asset.Metadata;

            string format = metadata.Format ?? "Unknown";
            string resolution = metadata.Width is not null && metadata.Height is not null
                ? $"{metadata.Width}x{metadata.Height}"
                : "Unknown";

            Style = _styleFactory.GetStyle(format, resolution);
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine(
                $"{new string(' ', depth * 2)}Clip: {Name}"
            );

            Style.Display();
        }
    }
}
