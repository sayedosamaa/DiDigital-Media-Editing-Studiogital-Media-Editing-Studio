
using MediaStudio.Core.Assets;
using MediaStudio.Module3.Flyweight;

namespace MediaStudio.Module3.Composite
{
    /// <summary>
    /// Composite pattern - Leaf.
    /// One piece of media placed on the timeline: where it starts (move) and how much
    /// is cut from its beginning and end (trim).
    /// </summary>
    public class Clip : ITimelineItem
    {
        /// <summary>How long an image, a text or a sample clip stays on screen.</summary>
        public static readonly TimeSpan DefaultStillLength = TimeSpan.FromSeconds(5);

        /// <summary>A clip cannot be trimmed shorter than this.</summary>
        public static readonly TimeSpan MinLength = TimeSpan.FromMilliseconds(500);

        private static readonly ClipStyleFactory _styleFactory = new();

        // For manually created or sample clips.
        public Clip(string name) : this(name, DefaultStillLength) { }

        public Clip(string name, TimeSpan sourceLength)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("A clip needs a name.");
            if (sourceLength < MinLength)
                throw new ArgumentOutOfRangeException(nameof(sourceLength), $"A clip must be at least {MinLength.TotalSeconds}s long.");

            Name = name.Trim();
            SourceLength = sourceLength;
            Style = _styleFactory.GetStyle("Unknown", "Unknown");
        }

        // For clips created from imported assets.
        public Clip(IAsset asset)
        {
            Asset = asset ?? throw new ArgumentNullException(nameof(asset));
            Name = asset.Name;

            var metadata = asset.Metadata;
            SourceLength = metadata.Duration is { } duration && duration >= MinLength
                ? duration
                : DefaultStillLength;

            string format = metadata.Format ?? "Unknown";
            string resolution = metadata.Width is not null && metadata.Height is not null
                ? $"{metadata.Width}x{metadata.Height}"
                : "Unknown";

            Style = _styleFactory.GetStyle(format, resolution);
        }

        public Guid Id { get; } = Guid.NewGuid();

        public string Name { get; }

        public string Kind => "Clip";

        public bool IsEnabled { get; set; } = true;

        public IReadOnlyList<ITimelineItem> Children => Array.Empty<ITimelineItem>();

        // The original imported asset, if this clip was created from one.
        public IAsset? Asset { get; }

        public string? SourcePath => Asset?.SourcePath;

        public AssetType? Type => Asset?.Type;

        public AssetMetadata? Metadata => Asset?.Metadata;

        // Shared style provided by the Flyweight factory.
        public ClipStyle Style { get; }

        /// <summary>Full length of the source media.</summary>
        public TimeSpan SourceLength { get; }

        /// <summary>Where the clip starts on the timeline.</summary>
        public TimeSpan Start { get; private set; }

        /// <summary>Cut from the beginning of the source.</summary>
        public TimeSpan TrimIn { get; private set; }

        /// <summary>Cut from the end of the source.</summary>
        public TimeSpan TrimOut { get; private set; }

        /// <summary>What is left after trimming.</summary>
        public TimeSpan Length => SourceLength - TrimIn - TrimOut;

        public TimeSpan End => Start + Length;

        public int ClipCount => 1;

        /// <summary>Move the clip to a new start time.</summary>
        public void MoveTo(TimeSpan start)
        {
            if (start < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(start), "A clip cannot start before 0s.");

            Start = start;
        }

        /// <summary>Cut <paramref name="trimIn"/> from the beginning and <paramref name="trimOut"/> from the end.</summary>
        public void Trim(TimeSpan trimIn, TimeSpan trimOut)
        {
            if (trimIn < TimeSpan.Zero || trimOut < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(trimIn), "Trim values cannot be negative.");
            if (SourceLength - trimIn - trimOut < MinLength)
                throw new InvalidOperationException(
                    $"'{Name}' is {SourceLength.TotalSeconds:0.#}s long; after trimming at least {MinLength.TotalSeconds}s must remain.");

            TrimIn = trimIn;
            TrimOut = trimOut;
        }

        public string Describe(int depth = 0)
        {
            var trimmed = TrimIn > TimeSpan.Zero || TrimOut > TimeSpan.Zero
                ? $", trimmed {TrimIn.TotalSeconds:0.#}s / {TrimOut.TotalSeconds:0.#}s"
                : "";

            return $"{new string(' ', depth * 2)}Clip: {Name}{(IsEnabled ? "" : "  (disabled)")}" +
                   $"  [{TimelineFormat.Time(Start)} - {TimelineFormat.Time(End)}{trimmed}]" +
                   $"  {Style.Format} {Style.Resolution}{Environment.NewLine}";
        }

        public void Display(int depth = 0) => Console.Write(Describe(depth));

        public override string ToString() => Name;
    }
}
