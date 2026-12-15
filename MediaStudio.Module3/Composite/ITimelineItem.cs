
namespace MediaStudio.Module3.Composite
{
    public interface ITimelineItem
    {
        string Name { get; }

        void Display(int depth = 0);
    }
}
