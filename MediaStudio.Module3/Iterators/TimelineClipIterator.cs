using System;
using System.Collections.Generic;
using MediaStudio.Module3.Composite;

namespace MediaStudio.Module3.Iterators
{
    public class TimelineClipIterator : ITimelineIterator
    {
        private readonly List<Clip> _clips = new();
        private int _position = 0;

        public TimelineClipIterator(Scene scene)
        {
            CollectClips(scene);
        }

        private void CollectClips(ITimelineItem item)
        {
            if (item is Clip clip)
            {
                _clips.Add(clip);
                return;
            }

            if (item is Scene scene)
            {
                foreach (var child in scene.Children)
                    CollectClips(child);
            }
            else if (item is Track track)
            {
                foreach (var child in track.Children)
                    CollectClips(child);
            }
            else if (item is Layer layer)
            {
                foreach (var child in layer.Children)
                    CollectClips(child);
            }
        }

        public bool HasNext()
        {
            return _position < _clips.Count;
        }

        public Clip Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("No more clips in the timeline.");

            return _clips[_position++];
        }
    }
}
