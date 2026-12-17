# Module 4 — Editing Tools & History

Edit the clips of the project's timeline (crop, rotate, volume, text overlay, effects) with full undo / redo.
Edits are **non-destructive**: Module 3's `Clip` is never changed; Module 4 stores the edit values next to it.
Transforms are **mock**: `Render()` describes the result instead of processing real pixels, but every edit really
changes the clip's state and every undo really restores it.

## Features

| Feature (PDF) | Where in the app | Command |
|---|---|---|
| Crop (Original, 16:9, 1:1, 9:16, 4:5) | Workspace → *Editor* → Crop | `CropCommand` |
| Rotate ±90° | *Editor* → Rotate | `RotateCommand` |
| Volume 0–100% | *Editor* → Volume | `VolumeCommand` |
| Text overlay (empty text removes it) | *Editor* → Text | `TextOverlayCommand` |
| Effects stacked on top of each other: Grayscale, Blur, Fade | *Editor* → Effect | `AddEffectCommand` |
| Undo / redo + history list | *Editor* → Undo, Redo, history | `CommandHistory` |

- Clips come from Module 3's timeline (`Scene → Track → Layer → Clip`), read with Module 3's `TimelineClipIterator`.
  The *Timeline* and *Editor* tabs share the same `Scene`, so clips added on the Timeline appear in the Editor.
- Only the project's **Owner** and **Editors** can edit. Reviewers and Publishers can look; an edit, undo or redo
  from them is refused with `PermissionDeniedException` (checked in one place: `EditingService`).
- Runnable scenario: `MediaStudio.Module4.Demo` (console) covers both patterns and the permission check.

## UML class diagram

```mermaid
classDiagram
    direction LR

    class IEditCommand {
        <<interface>>
        +Description string
        +Execute()
        +Undo()
    }
    class RotateCommand {
        -_clip EditableClip
        -_degrees int
        -_previousRotation int
    }
    class CropCommand {
        -_ratio string
        -_previousCrop string
    }
    class VolumeCommand {
        -_volume int
        -_previousVolume int
    }
    class TextOverlayCommand {
        -_text string
        -_previousText string
    }
    class AddEffectCommand {
        -_effectName string
        -_previousEffects IClipRenderer
    }
    class CommandHistory {
        -_undoStack Stack~IEditCommand~
        -_redoStack Stack~IEditCommand~
        +CanUndo bool
        +CanRedo bool
        +Execute(IEditCommand)
        +Undo() bool
        +Redo() bool
    }
    class EditableClip {
        +Clip Clip
        +Crop string
        +Rotation int
        +Volume int
        +TextOverlay string
        +Effects IClipRenderer
        +Render() string
    }
    class EditingService {
        -_project Project
        -_clips Dictionary
        -_history CommandHistory
        +CanEdit bool
        +GetClips(Scene) List~EditableClip~
        +GetClip(Clip) EditableClip
        +Apply(IEditCommand)
        +Undo() bool
        +Redo() bool
    }
    class ClipEditorControl {
        <<GUI>>
    }

    class IClipRenderer {
        <<interface>>
        +Render() string
    }
    class ClipRenderer {
        -_clipName string
        +Render() string
    }
    class EffectDecorator {
        <<abstract>>
        -_inner IClipRenderer
        +EffectName string*
        +Render() string
    }
    class GrayscaleEffect
    class BlurEffect
    class FadeEffect
    class EffectCatalog {
        <<static>>
        +Names string[]
        +Wrap(string, IClipRenderer) IClipRenderer
    }

    class Clip {
        <<Module 3>>
    }
    class Scene {
        <<Module 3>>
    }
    class TimelineClipIterator {
        <<Module 3>>
    }
    class Project {
        <<Core>>
    }
    class SessionManager {
        <<Module 1 Singleton>>
    }

    IEditCommand <|.. RotateCommand
    IEditCommand <|.. CropCommand
    IEditCommand <|.. VolumeCommand
    IEditCommand <|.. TextOverlayCommand
    IEditCommand <|.. AddEffectCommand
    CommandHistory o-- IEditCommand : undo / redo stacks
    RotateCommand --> EditableClip : receiver
    CropCommand --> EditableClip : receiver
    VolumeCommand --> EditableClip : receiver
    TextOverlayCommand --> EditableClip : receiver
    AddEffectCommand --> EditableClip : receiver
    AddEffectCommand ..> EffectCatalog : wraps the chain

    IClipRenderer <|.. ClipRenderer
    IClipRenderer <|.. EffectDecorator
    EffectDecorator o-- IClipRenderer : inner
    EffectDecorator <|-- GrayscaleEffect
    EffectDecorator <|-- BlurEffect
    EffectDecorator <|-- FadeEffect
    EditableClip o-- IClipRenderer : Effects
    EditableClip --> Clip : original, never changed

    EditingService *-- CommandHistory
    EditingService o-- EditableClip
    EditingService ..> TimelineClipIterator : reads the clips
    EditingService ..> Project : role of the user
    EditingService ..> SessionManager : who is logged in
    ClipEditorControl --> EditingService
    ClipEditorControl ..> IEditCommand : creates
    TimelineClipIterator ..> Scene
```

## Pattern matrix

| Pattern | Design problem | Participating classes | Usage scenario | Benefit / Trade-off |
|---|---|---|---|---|
| **Command** (Behavioral) | Every edit (crop, rotate, volume, text, effect) must be undoable and redoable, and all edits must share one history, without the history knowing each edit type. | Command `IEditCommand`; ConcreteCommands `CropCommand`, `RotateCommand`, `VolumeCommand`, `TextOverlayCommand`, `AddEffectCommand`; Invoker `CommandHistory`; Receiver `EditableClip`; Client `ClipEditorControl` (through `EditingService`) | Editor tab: crop Intro Video to 9:16, rotate it, set the music to 40%, then Undo (the volume goes back to 100%, the crop and rotate stay) and Redo. A new edit clears the redo list. Demo part 1. | **Benefit:** undo/redo is written once for every edit; a new edit type is one new class and `CommandHistory` does not change (Open/Closed). `EditableClip`'s setters are `internal`, so the GUI cannot change a clip without a command, and every edit is recorded. Each command saves only the value it changes, so no full snapshots are needed. **Trade-off:** one class per edit type, and each command must save the old value correctly or its undo is wrong. |
| **Decorator** (Structural) | Effects must stack in any number and any order (Grayscale, then Blur, then Fade). One subclass per combination would explode (3 effects → 7 classes), and the original clip must stay untouched. | Component `IClipRenderer`; ConcreteComponent `ClipRenderer` (the plain clip); Decorator `EffectDecorator`; ConcreteDecorators `GrayscaleEffect`, `BlurEffect`, `FadeEffect`; used by `EditableClip.Effects` and `AddEffectCommand` | Editor tab: add Grayscale, Blur and Fade to Intro Video → preview shows `Intro Video + Grayscale + Blur + Fade`. Undo removes Fade only. Demo part 2 also shows the same effects in another order giving another chain. | **Benefit:** effects are combined at run time, one small class each; a new effect is one class plus one line in `EffectCatalog`. The chain is never changed after it is built, so undoing an effect is just putting the previous chain back (non-destructive). **Trade-off:** many small wrapper objects; order matters; only the last effect can be removed (through undo), not one in the middle. |

## Design notes

- **Why no Memento?** Module 1 already uses Memento, and a repeated pattern does not count. Undo does not need it:
  each command saves the one value it changes inside `Execute()` and puts it back in `Undo()` (like `DeleteCmd`
  in Lab 6). Saving it inside `Execute()` (not the constructor) is what makes Redo correct.
- **Invalid edits are not recorded.** `CommandHistory.Execute()` runs the command first and records it after. If
  the value is invalid (e.g. volume 150), `EditableClip` throws, nothing is pushed, and the redo list is kept.
- **Value rules live in one place:** `EditableClip`'s setters (allowed crop ratios, multiples of 90°, volume 0–100,
  text ≤ 50 characters). The GUI reads the same constants to fill its lists and limits.
- **One history per project editor**, shared by all clips, like real editors: Undo takes back the last edit in the
  project, whichever clip it was on.
- **Reuses the team's patterns** instead of rewriting them: Module 3's Composite (`Scene`) and Iterator
  (`TimelineClipIterator`), Module 1's Singleton (`SessionManager`) and, in the demo, Builder (`ProjectBuilder`).
- **Known limit:** the workspace builds its timeline when it opens, so edits last while the workspace is open.
