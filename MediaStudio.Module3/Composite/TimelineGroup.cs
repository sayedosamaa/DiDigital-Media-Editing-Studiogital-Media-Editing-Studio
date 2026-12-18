using System.Text;

namespace MediaStudio.Module3.Composite
{
    /// <summary>
    /// Composite pattern - Composite.
    /// The shared code of Scene, Track and Layer: holding children, adding, removing,
    /// reordering, finding a child's parent, and adding up the children's timing.
    /// Each subclass only says which kinds of children it accepts.
    /// </summary>
    public abstract class TimelineGroup : ITimelineItem
    {
        private readonly List<ITimelineItem> _children = new();

        protected TimelineGroup(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException($"A {GetType().Name.ToLowerInvariant()} needs a name.");

            Name = name.Trim();
        }

        public string Name { get; }

        public abstract string Kind { get; }

        public bool IsEnabled { get; set; } = true;

        public IReadOnlyList<ITimelineItem> Children => _children.AsReadOnly();

        /// <summary>The latest end of the enabled children; zero when empty.</summary>
        public TimeSpan End
        {
            get
            {
                var end = TimeSpan.Zero;
                foreach (var child in _children)
                {
                    if (child.IsEnabled && child.End > end)
                        end = child.End;
                }
                return end;
            }
        }

        public int ClipCount => _children.Sum(child => child.ClipCount);

        /// <summary>Which children this group accepts (Scene: scenes and tracks, Track: layers, Layer: clips).</summary>
        protected abstract bool CanContain(ITimelineItem item);

        public void Add(ITimelineItem item) => Insert(_children.Count, item);

        public void Insert(int index, ITimelineItem item)
        {
            ArgumentNullException.ThrowIfNull(item);

            if (ReferenceEquals(item, this))
                throw new InvalidOperationException("An item cannot contain itself.");
            if (!CanContain(item))
                throw new InvalidOperationException($"A {Kind} cannot contain a {item.Kind}.");
            if (_children.Contains(item))
                throw new InvalidOperationException($"'{item.Name}' is already in '{Name}'.");

            _children.Insert(Math.Clamp(index, 0, _children.Count), item);
        }

        public bool Remove(ITimelineItem item) => _children.Remove(item);

        public int IndexOf(ITimelineItem item) => _children.IndexOf(item);

        /// <summary>Moves a child to another position among its siblings (reorder).</summary>
        public void Move(ITimelineItem item, int newIndex)
        {
            var index = _children.IndexOf(item);
            if (index < 0)
                throw new InvalidOperationException($"'{item.Name}' is not in '{Name}'.");

            _children.RemoveAt(index);
            _children.Insert(Math.Clamp(newIndex, 0, _children.Count), item);
        }

        /// <summary>The group that directly holds <paramref name="item"/>, searching the whole branch.</summary>
        public TimelineGroup? FindParentOf(ITimelineItem item)
        {
            if (_children.Contains(item))
                return this;

            foreach (var child in _children)
            {
                if (child is TimelineGroup group && group.FindParentOf(item) is { } parent)
                    return parent;
            }
            return null;
        }

        public string Describe(int depth = 0)
        {
            var text = new StringBuilder();
            text.Append(new string(' ', depth * 2))
                .Append($"{Kind}: {Name}")
                .Append(IsEnabled ? "" : "  (disabled)")
                .AppendLine($"  [{ClipCount} clip(s), ends {TimelineFormat.Time(End)}]");

            foreach (var child in _children)
                text.Append(child.Describe(depth + 1));

            return text.ToString();
        }

        public void Display(int depth = 0) => Console.Write(Describe(depth));

        public override string ToString() => $"{Kind}: {Name}";
    }

    /// <summary>Formats timeline times the same way everywhere.</summary>
    public static class TimelineFormat
    {
        public static string Time(TimeSpan time) => time.ToString(@"m\:ss\.f");
    }
}
