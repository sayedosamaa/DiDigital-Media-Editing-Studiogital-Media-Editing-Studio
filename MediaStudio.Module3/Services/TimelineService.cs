using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Assets;
using MediaStudio.Core.Projects;
using MediaStudio.Module3.Composite;
using MediaStudio.Module3.Iterators;

namespace MediaStudio.Module3.Services
{
    /// <summary>
    /// Keeps one timeline (a Scene tree) per project, so it survives closing and
    /// reopening the project, and checks the user's role before every change
    /// (same rule as Modules 1, 2 and 4: only the Owner and Editors edit).
    /// </summary>
    public class TimelineService : ITimelineService
    {
        public const string VideoTrackName = "Video";
        public const string AudioTrackName = "Audio";

        private readonly Dictionary<Guid, Scene> _timelines = new();

        public Scene GetTimeline(Project project)
        {
            ArgumentNullException.ThrowIfNull(project);

            var user = RequireLogin();
            if (!project.CanView(user))
                throw new PermissionDeniedException($"{user.Name} is not allowed to view this project's timeline");

            return TimelineOf(project);
        }

        public bool CanEdit(Project project)
        {
            var user = SessionManager.Instance.CurrentUser;
            if (user is null)
                return false;

            return project.GetRoleOf(user) is ProjectRole.Owner or ProjectRole.Editor;
        }

        public Clip AddClip(Project project, IAsset asset, Layer? layer = null)
        {
            ArgumentNullException.ThrowIfNull(asset);
            var scene = RequireCanEdit(project, "add clips");

            if (!project.Assets.Any(a => a.Id == asset.Id))
                throw new InvalidOperationException($"'{asset.Name}' is not imported into this project");

            layer ??= DefaultLayerFor(scene, asset.Type)
                      ?? throw new InvalidOperationException("The timeline has no layer to put the clip on");

            if (scene.FindParentOf(layer) is null)
                throw new InvalidOperationException($"Layer '{layer.Name}' is not part of this project's timeline");

            var clip = new Clip(asset);
            clip.MoveTo(layer.End);          // right after the last clip of the layer
            layer.Add(clip);
            return clip;
        }

        public void RemoveClip(Project project, Clip clip)
        {
            var scene = RequireCanEdit(project, "remove clips");
            ParentOf(scene, clip).Remove(clip);
        }

        public void MoveClip(Project project, Clip clip, TimeSpan start)
        {
            var scene = RequireCanEdit(project, "move clips");
            ParentOf(scene, clip);
            clip.MoveTo(start);
        }

        public void TrimClip(Project project, Clip clip, TimeSpan trimIn, TimeSpan trimOut)
        {
            var scene = RequireCanEdit(project, "trim clips");
            ParentOf(scene, clip);
            clip.Trim(trimIn, trimOut);
        }

        public void Reorder(Project project, ITimelineItem item, int offset)
        {
            var scene = RequireCanEdit(project, "reorder the timeline");
            var parent = ParentOf(scene, item);
            parent.Move(item, parent.IndexOf(item) + offset);
        }

        public void SetEnabled(Project project, ITimelineItem item, bool enabled)
        {
            var scene = RequireCanEdit(project, "enable or disable timeline items");
            if (!ReferenceEquals(item, scene))
                ParentOf(scene, item);

            item.IsEnabled = enabled;
        }

        public Track AddTrack(Project project, string name)
        {
            var scene = RequireCanEdit(project, "add tracks");
            var track = new Track(name);
            track.Add(new Layer("Main"));
            scene.Add(track);
            return track;
        }

        public Layer AddLayer(Project project, Track track, string name)
        {
            var scene = RequireCanEdit(project, "add layers");
            ParentOf(scene, track);
            var layer = new Layer(name);
            track.Add(layer);
            return layer;
        }

        public TimeSpan DurationOf(Project project)
        {
            ArgumentNullException.ThrowIfNull(project);
            return TimelineOf(project).End;
        }

        // ----- Helpers -----

        /// <summary>The project's scene, created on first use and cleaned of clips whose asset was removed.</summary>
        private Scene TimelineOf(Project project)
        {
            if (!_timelines.TryGetValue(project.Id, out var scene))
            {
                scene = CreateDefaultTimeline(project);
                _timelines.Add(project.Id, scene);
            }

            RemoveClipsOfMissingAssets(project, scene);
            return scene;
        }

        private static Scene CreateDefaultTimeline(Project project)
        {
            var scene = new Scene("Main Scene");

            if (!project.Settings.IsAudioOnly)
            {
                var video = new Track(VideoTrackName);
                video.Add(new Layer("Main"));
                video.Add(new Layer("Overlay"));
                scene.Add(video);
            }

            var audio = new Track(AudioTrackName);
            audio.Add(new Layer("Music"));
            scene.Add(audio);

            return scene;
        }

        private static void RemoveClipsOfMissingAssets(Project project, Scene scene)
        {
            var orphans = new List<Clip>();
            var iterator = new TimelineClipIterator(scene);
            while (iterator.HasNext())
            {
                var clip = iterator.Next();
                if (clip.Asset is { } asset && !project.Assets.Any(a => a.Id == asset.Id))
                    orphans.Add(clip);
            }

            foreach (var clip in orphans)
                scene.FindParentOf(clip)?.Remove(clip);
        }

        private static Layer? DefaultLayerFor(Scene scene, AssetType type)
        {
            var trackName = type == AssetType.Audio ? AudioTrackName : VideoTrackName;
            var track = scene.Children.OfType<Track>().FirstOrDefault(t => t.Name == trackName);

            return track?.Children.OfType<Layer>().FirstOrDefault()
                   ?? FirstLayer(scene);
        }

        private static Layer? FirstLayer(ITimelineItem item)
        {
            if (item is Layer layer)
                return layer;

            foreach (var child in item.Children)
            {
                if (FirstLayer(child) is { } found)
                    return found;
            }
            return null;
        }

        private static TimelineGroup ParentOf(Scene scene, ITimelineItem item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return scene.FindParentOf(item)
                   ?? throw new InvalidOperationException($"'{item.Name}' is not part of this project's timeline");
        }

        private Scene RequireCanEdit(Project project, string action)
        {
            ArgumentNullException.ThrowIfNull(project);

            var user = RequireLogin();
            var role = project.GetRoleOf(user);
            if (role is not (ProjectRole.Owner or ProjectRole.Editor))
                throw new PermissionDeniedException(
                    $"{user.Name} ({role?.ToString() ?? "not a member"}) is not allowed to {action}");

            return TimelineOf(project);
        }

        private static User RequireLogin()
            => SessionManager.Instance.CurrentUser
               ?? throw new PermissionDeniedException("You must log in first");
    }
}
