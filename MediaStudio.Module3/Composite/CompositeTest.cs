
using System;

namespace MediaStudio.Module3.Composite
{
    public static class CompositeTest
    {
        public static void Run()
        {
            var scene = new Scene("Main Scene");

            var track = new Track("Video Track");

            var layer = new Layer("Background Layer");

            var clip1 = new Clip("Intro Video");
            var clip2 = new Clip("Background Image");

            layer.Add(clip1);
            layer.Add(clip2);

            track.Add(layer);
            scene.Add(track);

            scene.Display();
        }
    }
}
