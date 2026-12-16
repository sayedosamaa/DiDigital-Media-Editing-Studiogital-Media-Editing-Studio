using MediaStudio.Module3.Composite;
using MediaStudio.Module4.Commands;
using MediaStudio.Module4.Editing;
using MediaStudio.Module4.Effects;
using MediaStudio.Module4.History;

// Module 4 scenario: edit a clip, stack effects, undo and redo.
// Run: dotnet run --project MediaStudio.Module4.Tests

var clip = new EditableClip(new Clip("Intro Video"), 1920, 1080);
var history = new CommandHistory();
var original = clip.Render();

Console.WriteLine("=== Module 4: Editing Tools & History ===\n");
Show("Start");

// 1) Command: every edit is a command run through the history.
Do(new CropCommand(clip, 1280, 720));
Do(new RotateCommand(clip, 90));
Do(new VolumeCommand(clip, 60));
Do(new TextOverlayCommand(clip, "Summer Sale"));

// 2) Decorator: effects are stacked on top of each other.
Do(new ApplyEffectCommand(clip, EffectType.Brightness));
Do(new ApplyEffectCommand(clip, EffectType.Blur));
Console.WriteLine($"Stacked effects: {clip.Look.EffectNames}\n");

// 3) Memento: undo puts back the state saved before each edit.
Console.WriteLine($"Undo: {history.Undo().Name}");
Console.WriteLine($"Undo: {history.Undo().Name}");
Show("After 2 undos");

Console.WriteLine($"Redo: {history.Redo().Name}");
Show("After 1 redo");

// A new edit clears the redo stack.
Do(new RotateCommand(clip, 90));
Check("A new edit clears the redo stack", !history.CanRedo);

// Undo everything: the clip is back to how it started.
while (history.CanUndo)
    history.Undo();
Show("After undoing everything");
Check("Clip is back to the original", clip.Render() == original);

// Bad input is refused before it reaches the history.
try
{
    history.Execute(new VolumeCommand(clip, 500));
}
catch (ArgumentException ex)
{
    Check($"Refused: {ex.Message}", !history.CanUndo);
}

void Do(ICommand command)
{
    history.Execute(command);
    Console.WriteLine($"Do: {command.Name}");
    Console.WriteLine($"    {clip.Render()}\n");
}

void Show(string title)
{
    Console.WriteLine($"--- {title} ---");
    Console.WriteLine($"    {clip.Render()}\n");
}

static void Check(string text, bool passed)
{
    Console.WriteLine($"{(passed ? "[OK]  " : "[FAIL]")} {text}");
    if (!passed)
        Environment.ExitCode = 1;
}
