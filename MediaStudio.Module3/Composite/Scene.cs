
namespace MediaStudio.Module3.Composite
{
    /// <summary>Composite: a scene holds tracks, and can nest other scenes.</summary>
    public class Scene : TimelineGroup
    {
        public Scene(string name) : base(name) { }

        public override string Kind => "Scene";

        protected override bool CanContain(ITimelineItem item) => item is Scene or Track;
    }
}
