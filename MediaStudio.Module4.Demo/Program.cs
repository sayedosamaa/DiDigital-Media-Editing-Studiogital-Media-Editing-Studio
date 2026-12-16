using MediaStudio.Module3.Composite;
using MediaStudio.Module4.Commands;
using MediaStudio.Module4.Editing;
using MediaStudio.Module4.Effects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var intro = new EditableClip(new Clip("Intro Video"));
var music = new EditableClip(new Clip("Background Music"));
var history = new CommandHistory();

Console.WriteLine("########## Command pattern: edits with undo/redo ##########");
Console.WriteLine();
Show("Start");

history.Execute(new CropCommand(intro, "9:16"));
history.Execute(new RotateCommand(intro));
history.Execute(new VolumeCommand(music, 40));
history.Execute(new TextOverlayCommand(intro, "Summer Sale"));
Show("4 edits on 2 clips: crop, rotate, volume, text");

history.Undo();
Show("Undo -> the text goes (it was the last edit)");

history.Undo();
Show("Undo -> music volume back to 100%, crop and rotate stay");

history.Redo();
Show("Redo -> music volume 40% again");

try
{
    history.Execute(new VolumeCommand(intro, 150));
}
catch (ArgumentException ex)
{
    Console.WriteLine($"!! Rejected: {ex.Message}");
    Console.WriteLine();
}
Show("After the rejected edit -> nothing changed, nothing recorded");

while (history.Undo())
{
}
Show("Undo everything -> both clips are back to the original");

Console.WriteLine("########## Decorator pattern: stacking effects ##########");
Console.WriteLine();

// 1) The decorator by hand, like Lab 4: each effect wraps the one inside it.
IClipRenderer byHand = new FadeEffect(new BlurEffect(new GrayscaleEffect(new ClipRenderer("Test Clip"))));
Console.WriteLine($"By hand        : {byHand.Render()}");

// 2) Order matters: the same two effects in the opposite order give a different chain.
IClipRenderer reversed = new GrayscaleEffect(new BlurEffect(new ClipRenderer("Test Clip")));
Console.WriteLine($"Other order    : {reversed.Render()}");
Console.WriteLine();

// 3) In the real app, effects are added through commands, so they can be undone.
history.Execute(new AddEffectCommand(intro, "Grayscale"));
history.Execute(new AddEffectCommand(intro, "Blur"));
history.Execute(new AddEffectCommand(intro, "Fade"));
history.Execute(new RotateCommand(intro));
Show("3 effects + a rotate on Intro Video");

history.Undo();
history.Undo();
Show("Undo twice -> rotate goes, then Fade goes (Grayscale + Blur stay)");

history.Redo();
Show("Redo -> Fade is back");

Console.WriteLine($"Original clip on the timeline is untouched: \"{intro.Clip.Name}\"");
Console.WriteLine();

void Show(string step)
{
    Console.WriteLine($"== {step}");
    Console.WriteLine($"   {intro.Render()}");
    Console.WriteLine($"   {music.Render()}");
    Console.WriteLine($"   Undo : [{string.Join(", ", history.UndoItems)}]");
    Console.WriteLine($"   Redo : [{string.Join(", ", history.RedoItems)}]");
    Console.WriteLine();
}