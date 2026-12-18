
namespace MediaStudio.Module3.Composite
{
    /// <summary>
    /// Composite pattern - Component.
    /// A scene, a track, a layer or a single clip. Every operation here works the
    /// same on one clip and on a whole branch of the tree, so callers never need to
    /// ask "is this a Scene, a Track or a Layer?".
    /// </summary>
    public interface ITimelineItem
    {
        string Name { get; }

        /// <summary>"Scene", "Track", "Layer" or "Clip" (for display only).</summary>
        string Kind { get; }

        /// <summary>A disabled item (and everything under it) is skipped when playing or exporting.</summary>
        bool IsEnabled { get; set; }

        /// <summary>Direct children. Always empty for a clip.</summary>
        IReadOnlyList<ITimelineItem> Children { get; }

        /// <summary>Where this item ends on the timeline (clip: Start + Length; group: latest enabled child).</summary>
        TimeSpan End { get; }

        /// <summary>Number of clips in this branch.</summary>
        int ClipCount { get; }

        /// <summary>This item and its children as an indented tree, for inspecting the composition.</summary>
        string Describe(int depth = 0);

        /// <summary>Prints <see cref="Describe"/> to the console (demos and tests).</summary>
        void Display(int depth = 0);
    }
}
