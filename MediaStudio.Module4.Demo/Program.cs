using MediaStudio.Module3.Composite;
using MediaStudio.Module4.Commands;
using MediaStudio.Module4.Editing;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var clip = new EditableClip(new Clip("Intro Video"));
var history = new CommandHistory();

Show("Start");

history.Execute(new RotateCommand(clip));
Show("Rotate right");

history.Execute(new RotateCommand(clip));
Show("Rotate right again");

history.Undo();
Show("Undo");

history.Redo();
Show("Redo");

history.Undo();
history.Undo();
Show("Undo twice");

Console.WriteLine($"Undo with empty history worked? {history.Undo()}");
Console.WriteLine();

history.Execute(new RotateCommand(clip, -90));
Show("New edit: rotate left (redo stack is cleared)");

void Show(string step)
{
    Console.WriteLine($"== {step}");
    Console.WriteLine($"   Clip : {clip.Render()}");
    Console.WriteLine($"   Undo : [{string.Join(", ", history.UndoItems)}]");
    Console.WriteLine($"   Redo : [{string.Join(", ", history.RedoItems)}]");
    Console.WriteLine();
}