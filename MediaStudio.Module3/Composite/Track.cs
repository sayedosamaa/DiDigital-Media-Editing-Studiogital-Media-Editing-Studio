
namespace MediaStudio.Module3.Composite
{
    /// <summary>Composite: a track (e.g. "Video" or "Audio") holds layers.</summary>
    public class Track : TimelineGroup
    {
        public Track(string name) : base(name) { }

        public override string Kind => "Track";

        protected override bool CanContain(ITimelineItem item) => item is Layer;
    }
}
