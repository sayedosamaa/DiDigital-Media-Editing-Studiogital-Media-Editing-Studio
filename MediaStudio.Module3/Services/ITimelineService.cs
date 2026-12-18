using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;
using MediaStudio.Module3.Composite;

namespace MediaStudio.Module3.Services
{
    /// <summary>
    /// Everything the GUI can do with a project's timeline. Acts as the logged-in user:
    /// anyone who can see the project can look; only the Owner and Editors can change it.
    /// </summary>
    public interface ITimelineService
    {
        /// <summary>The project's timeline. Created on first use and kept for the whole session.</summary>
        Scene GetTimeline(Project project);

        /// <summary>Can the logged-in user change this project's timeline?</summary>
        bool CanEdit(Project project);

        /// <summary>Puts an imported asset on the timeline, right after the last clip of the layer.
        /// Without a layer, audio goes to the Audio track and everything else to the Video track.</summary>
        Clip AddClip(Project project, IAsset asset, Layer? layer = null);

        void RemoveClip(Project project, Clip clip);

        void MoveClip(Project project, Clip clip, TimeSpan start);

        void TrimClip(Project project, Clip clip, TimeSpan trimIn, TimeSpan trimOut);

        /// <summary>Moves an item up (-1) or down (+1) among its siblings.</summary>
        void Reorder(Project project, ITimelineItem item, int offset);

        void SetEnabled(Project project, ITimelineItem item, bool enabled);

        Track AddTrack(Project project, string name);

        Layer AddLayer(Project project, Track track, string name);

        /// <summary>Length of the enabled part of the timeline (zero when it has no clips).</summary>
        TimeSpan DurationOf(Project project);
    }
}
