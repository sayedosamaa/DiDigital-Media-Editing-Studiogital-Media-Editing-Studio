
namespace MediaStudio.Module3.Composite
{
    /// <summary>Composite: a layer holds clips. Disable it to hide all its clips at once.</summary>
    public class Layer : TimelineGroup
    {
        public Layer(string name) : base(name) { }

        public override string Kind => "Layer";

        protected override bool CanContain(ITimelineItem item) => item is Clip;
    }
}
