using MediaStudio.Module3.Composite;

namespace MediaStudio.Module3.Iterators
{
    /// <summary>Iterator pattern - Iterator: walks the clips of a timeline without exposing the tree.</summary>
    public interface ITimelineIterator
    {
        bool HasNext();
        Clip Next();
    }
}
