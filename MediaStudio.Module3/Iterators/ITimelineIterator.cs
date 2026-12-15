using MediaStudio.Module3.Composite;

namespace MediaStudio.Module3.Iterators
{
    public interface ITimelineIterator
    {
        bool HasNext();
        Clip Next();
    }
}
