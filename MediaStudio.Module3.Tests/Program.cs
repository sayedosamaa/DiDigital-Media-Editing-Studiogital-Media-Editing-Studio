using System;
using MediaStudio.Module3.Composite;
using MediaStudio.Module3.Iterators;

var scene = new Scene("Main Scene");
var track = new Track("Video Track");
var layer = new Layer("Background Layer");

layer.Add(new Clip("Intro Video"));
layer.Add(new Clip("Background Image"));
track.Add(layer);
scene.Add(track);

ITimelineIterator iterator = new TimelineClipIterator(scene);

Console.WriteLine("Clips in Timeline:");

while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next().Name);
}