# Module 4 — Editing Tools & History

Edit the timeline's clips (crop, rotate, volume, text overlay, effects) with full undo / redo.
Effects are mock: they describe the result instead of processing real pixels.

**Owner:** Nour Eldin Ayman

## Features

| Feature | Where in the app |
|---|---|
| Crop (width × height) | Workspace → *Editing* → Crop |
| Rotate ±90° | *Editing* → Rotate |
| Volume 0–200% | *Editing* → Volume |
| Text overlay (empty text removes it) | *Editing* → Text overlay |
| Stack effects: Brightness, Blur, Grayscale, Fade | *Editing* → Effects |
| Undo / redo (buttons, Ctrl+Z / Ctrl+Y) and the history list | *Editing* → History |

The clips come from Module 3's timeline (`Scene → Track → Layer → Clip`), read with Module 3's
`TimelineClipIterator`. Clips added or removed on the *Timeline* tab show up when you open *Editing*.

## UML class diagram

```mermaid
classDiagram
    direction LR

    class ICommand {
        <<interface>>
        +Name string
        +Execute()
        +Undo()
    }
    class ClipCommand {
        <<abstract>>
        -_before ClipMemento
        #Clip EditableClip
        +Execute()
        +Undo()
        #Apply()*
    }
    class CropCommand
    class RotateCommand
    class VolumeCommand
    class TextOverlayCommand
    class ApplyEffectCommand
    class CommandHistory {
        -_undo Stack~ICommand~
        -_redo Stack~ICommand~
        +CanUndo bool
        +CanRedo bool
        +Execute(ICommand)
        +Undo() ICommand
        +Redo() ICommand
    }

    class EditableClip {
        +Clip Clip
        +CropWidth int
        +CropHeight int
        +Rotation int
        +Volume int
        +OverlayText string
        +Look IEffect
        +Render() string
        ~CreateMemento() ClipMemento
        ~Restore(ClipMemento)
    }
    class ClipMemento {
        ~CropWidth, CropHeight, Rotation
        ~Volume, OverlayText, Look
    }
    class Clip {
        <<Module 3>>
        +Name string
    }

    class IEffect {
        <<interface>>
        +Render() string
        +EffectNames string
    }
    class PlainClip
    class EffectDecorator {
        <<abstract>>
        #Inner IEffect
        +Render() string
    }
    class BrightnessEffect
    class BlurEffect
    class GrayscaleEffect
    class FadeEffect

    ICommand <|.. ClipCommand
    ClipCommand <|-- CropCommand
    ClipCommand <|-- RotateCommand
    ClipCommand <|-- VolumeCommand
    ClipCommand <|-- TextOverlayCommand
    ClipCommand <|-- ApplyEffectCommand
    CommandHistory o-- ICommand : undo / redo stacks
    ClipCommand --> EditableClip : receiver
    ClipCommand o-- ClipMemento : keeps (caretaker)
    EditableClip ..> ClipMemento : creates / restores
    EditableClip --> Clip : wraps
    EditableClip --> IEffect : Look

    IEffect <|.. PlainClip
    IEffect <|.. EffectDecorator
    EffectDecorator o-- IEffect : Inner
    EffectDecorator <|-- BrightnessEffect
    EffectDecorator <|-- BlurEffect
    EffectDecorator <|-- GrayscaleEffect
    EffectDecorator <|-- FadeEffect
    PlainClip --> EditableClip
```

## Pattern matrix

| Pattern | Design problem | Participating classes | Usage scenario | Benefit / Trade-off |
|---|---|---|---|---|
| **Command** (Behavioral) | Every edit must be undoable and redoable, and shown in a history list, without the GUI knowing how each edit works. | Command `ICommand`, base `ClipCommand`; Concrete commands `CropCommand`, `RotateCommand`, `VolumeCommand`, `TextOverlayCommand`, `ApplyEffectCommand`; Invoker `CommandHistory`; Receiver `EditableClip`; Client `EditingPanel` | Rotate a clip, then press Undo: `CommandHistory` pops the command and calls `Undo()`; Redo calls `Execute()` again. A new edit clears the redo stack. | Adding a new tool = one new command class; undo/redo works for it for free. Trade-off: one class per edit. |
| **Memento** (Behavioral) | To undo an edit, the clip's state from before the edit must be saved without exposing the clip's internals or writing a separate "reverse" for every edit. | Originator `EditableClip` (`CreateMemento`, `Restore`); Memento `ClipMemento` (contents `internal`); Caretaker `ClipCommand` | `ClipCommand.Execute()` saves a memento and then applies the edit; `Undo()` gives the memento back to the clip. | Undo is the same for every command and always exact. Trade-off: each done edit keeps a small snapshot in memory. |
| **Decorator** (Structural) | Effects must stack on a clip in any order and number (Brightness + Blur + Fade...) without one subclass per combination. | Component `IEffect`; Concrete component `PlainClip`; Decorator `EffectDecorator`; Concrete decorators `BrightnessEffect`, `BlurEffect`, `GrayscaleEffect`, `FadeEffect` | *Add effect* wraps the clip's current look: `new BlurEffect(new BrightnessEffect(new PlainClip(clip)))`. `Render()` passes through the whole chain. | Effects combine freely and new ones don't touch old code. Trade-off: many small objects, and the order of the chain matters. |

> Memento is also used in Module 1 (project versions), so for the "7 distinct patterns" count it only
> counts once. Command and Decorator are new.

## Runnable scenario

```bash
dotnet run --project MediaStudio.Module4.Tests
```

It crops, rotates, sets the volume, adds a text overlay, stacks two effects, undoes and redoes,
checks that a new edit clears the redo stack, undoes everything back to the original clip, and
checks that bad input (volume 500%) is refused. Each check prints `[OK]`.

In the app: sign in → open a project → *Editing* tab → select *Intro Video* → try each tool →
Undo / Redo.

## Files

```
MediaStudio.Module4/
  Editing/EditableClip.cs
  Commands/ICommand.cs, ClipCommand.cs, CropCommand.cs, RotateCommand.cs,
           VolumeCommand.cs, TextOverlayCommand.cs, ApplyEffectCommand.cs
  History/CommandHistory.cs, ClipMemento.cs
  Effects/IEffect.cs, PlainClip.cs, EffectDecorator.cs
MediaStudio.Module4.Tests/Program.cs        ← runnable scenario
MediaStudio.App/Forms/EditingPanel.cs        ← the Editing tab
```
