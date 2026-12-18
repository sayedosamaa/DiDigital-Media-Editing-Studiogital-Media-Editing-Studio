using MediaStudio.Module3.Composite;

namespace MediaStudio.Module3.Iterators
{
    /// <summary>
    /// Iterator pattern - ConcreteIterator.
    /// Visits every clip of a timeline branch in tree order (depth first), one at a time.
    /// It only uses ITimelineItem.Children, so it works for any nesting of scenes,
    /// tracks and layers. With enabledOnly, disabled branches are skipped.
    /// </summary>
    public class TimelineClipIterator : ITimelineIterator
    {
        private readonly Stack<ITimelineItem> _pending = new();
        private readonly bool _enabledOnly;
        private Clip? _next;

        public TimelineClipIterator(ITimelineItem root, bool enabledOnly = false)
        {
            ArgumentNullException.ThrowIfNull(root);

            _enabledOnly = enabledOnly;
            _pending.Push(root);
            Advance();
        }

        public bool HasNext() => _next is not null;

        public Clip Next()
        {
            var clip = _next ?? throw new InvalidOperationException("No more clips in the timeline.");
            Advance();
            return clip;
        }

        // Finds the next clip lazily: nothing is collected up front.
        private void Advance()
        {
            _next = null;

            while (_pending.Count > 0)
            {
                var item = _pending.Pop();
                if (_enabledOnly && !item.IsEnabled)
                    continue;

                if (item is Clip clip)
                {
                    _next = clip;
                    return;
                }

                // Push children in reverse so the first child is visited first.
                for (int i = item.Children.Count - 1; i >= 0; i--)
                    _pending.Push(item.Children[i]);
            }
        }
    }
}
