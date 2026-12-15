using System;
using MediaStudio.Module3.Flyweight;

var factory = new ClipStyleFactory();

var style1 = factory.GetStyle("MP4", "1080p");
var style2 = factory.GetStyle("MP4", "1080p");
var style3 = factory.GetStyle("MOV", "4K");

Console.WriteLine("Style 1:");
style1.Display();

Console.WriteLine("Style 2:");
style2.Display();

Console.WriteLine("Style 3:");
style3.Display();

Console.WriteLine($"Style 1 and Style 2 are the same object: {ReferenceEquals(style1, style2)}");