using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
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

Console.WriteLine("########## EditingService: timeline + permissions ##########");
Console.WriteLine();

// The same timeline the app builds (Module 3 Composite): Scene -> Track -> Layer -> Clips
var scene = new Scene("Main Scene");
var track = new Track("Video Track");
var layer = new Layer("Background Layer");
layer.Add(new Clip("Intro Video"));
layer.Add(new Clip("Background Image"));
track.Add(layer);
scene.Add(track);

// A project (Module 1 Builder) with an owner and a reviewer
var sara = new User { Name = "Sara", Email = "sara@studio.com" };
var omar = new User { Name = "Omar", Email = "omar@studio.com" };
var project = new ProjectBuilder()
    .WithName("Summer Campaign")
    .OwnedBy(sara)
    .AddMember(omar, ProjectRole.Reviewer)
    .Build();

var editing = new EditingService(project);
var clips = editing.GetClips(scene);
Console.WriteLine($"Clips found on the timeline: {string.Join(", ", clips)}");

SessionManager.Instance.Login(sara);
Console.WriteLine($"Sara (Owner) can edit? {editing.CanEdit}");
editing.Apply(new RotateCommand(clips[0]));
editing.Apply(new AddEffectCommand(clips[0], "Grayscale"));
Console.WriteLine($"   {clips[0].Render()}");

var sameClip = editing.GetClip(clips[0].Clip);
Console.WriteLine($"Asking again for the same clip gives the same edits? {ReferenceEquals(sameClip, clips[0])}");
Console.WriteLine();

SessionManager.Instance.Login(omar);
Console.WriteLine($"Omar (Reviewer) can edit? {editing.CanEdit}");
try
{
    editing.Apply(new VolumeCommand(clips[0], 10));
}
catch (PermissionDeniedException ex)
{
    Console.WriteLine($"!! Denied: {ex.Message}");
}
try
{
    editing.Undo();
}
catch (PermissionDeniedException ex)
{
    Console.WriteLine($"!! Undo denied too: {ex.Message}");
}
Console.WriteLine($"   {clips[0].Render()}   (nothing changed)");
Console.WriteLine();

SessionManager.Instance.Login(sara);
editing.Undo();
Console.WriteLine($"Sara undoes the Grayscale: {clips[0].Render()}");
Console.WriteLine($"   Undo : [{string.Join(", ", editing.UndoItems)}]");
Console.WriteLine($"   Redo : [{string.Join(", ", editing.RedoItems)}]");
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