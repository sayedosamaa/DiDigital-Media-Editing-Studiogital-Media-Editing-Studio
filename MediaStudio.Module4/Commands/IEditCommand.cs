namespace MediaStudio.Module4.Commands;

public interface IEditCommand
{
    string Description { get; }

    void Execute();

    void Undo();


}