# Module 6 - Export Presets & Job Tracking

Finished projects are rendered or packaged with a **preset** (Social, Web or Archive). Exports are queued and run one after another in the background; the screen shows each job's progress, errors and output summary.
Rendering is **simulated** (no real codec), but every state change, check, queue move and progress step is real.

**Owner:** Salma Magdy

## Features

| Feature (project plan) | Where in the app | Main classes |
|---|---|---|
| Choose a Social, Web or Archive preset | Workspace > *Export* > Preset | `IExportPreset`, `PresetCatalog` |
| Build the export settings step by step | Inside each preset | `ExportSettingsBuilder`, `ExportSettings` |
| One call that validates, queues and runs an export | *Export* > Export button | `ExportFacade` |
| Queue export jobs (one after another, in the background) | *Export* > Export | `ExportFacade`, `ExportQueue` |
| Show progress | *Export* > jobs table and progress bar (updates by itself) | `ExportJob`, `ExportPanel` |
| Show errors | *Export* > job status *Failed* + message; refused requests show why | `ExportCheck` chain, `ExportRenderer` |
| Show output summary | *Export* > select a finished job | `ExportSummary` |
| Cancel a waiting or running job, retry a failed one | *Export* > Cancel job / Retry | `ExportQueue`, `ExportFacade` |

### Rules

- Only the **Owner** and **Publishers** can export. Only the person who asked, or the Owner, can cancel or retry.
- **Social** and **Web** exports need a project that is *Approved* or *Published* (Module 5). **Archive** is allowed in any status.
- The project needs assets and their files must still exist. A preset can limit the length (Social: 90 seconds).
- A project with only images or text exports as a 10 second clip.

| Preset | Output | Limit |
|---|---|---|
| Social | MP4 1080x1920, 30 fps, 8 Mbps (MP3 for audio-only) | 90 seconds |
| Web | WebM, long side up to 1920, 5 Mbps (MP3 for audio-only) | none |
| Archive | ZIP: full quality render + the original assets | none |

### Job statuses

A plain enum with a transition table (not the State pattern, which belongs to Module 5).

```mermaid
stateDiagram-v2
    [*] --> Queued
    Queued --> Running : worker picks it up
    Queued --> Cancelled : Cancel
    Running --> Completed
    Running --> Failed : error while rendering
    Running --> Cancelled : Cancel
    Failed --> Queued : Retry
    Cancelled --> Queued : Retry
    Completed --> [*]
```

## UML class diagram

```mermaid
classDiagram
    direction LR

    class IExportPreset {
        <<interface>>
        +Kind PresetKind
        +Name string
        +CreateSettings(Project) ExportSettings
        +EstimateSizeBytes(ExportSettings, TimeSpan) long
        +BuildFileName(Project) string
    }
    class SocialPreset
    class WebPreset
    class ArchivePreset
    class PresetCatalog {
        +All IReadOnlyList~IExportPreset~
        +Get(PresetKind) IExportPreset
    }
    class ExportSettings {
        <<record>>
        +Container string
        +Width int
        +Height int
        +FrameRate int
        +VideoBitrateKbps int
        +AudioBitrateKbps int
        +MaxDuration TimeSpan
        +PackageSourceAssets bool
    }
    class ExportSettingsBuilder {
        +Container(string) ExportSettingsBuilder
        +VideoSize(int, int, int) ExportSettingsBuilder
        +VideoBitrate(int) ExportSettingsBuilder
        +AudioBitrate(int) ExportSettingsBuilder
        +LimitDuration(TimeSpan) ExportSettingsBuilder
        +WithSourceAssets() ExportSettingsBuilder
        +Build() ExportSettings
    }
    IExportPreset <|.. SocialPreset
    IExportPreset <|.. WebPreset
    IExportPreset <|.. ArchivePreset
    PresetCatalog o-- IExportPreset
    SocialPreset ..> ExportSettingsBuilder : uses
    WebPreset ..> ExportSettingsBuilder : uses
    ArchivePreset ..> ExportSettingsBuilder : uses
    ExportSettingsBuilder ..> ExportSettings : builds

    class ExportCheck {
        <<abstract>>
        -_next ExportCheck
        +SetNext(ExportCheck) ExportCheck
        +Check(ExportRequest)
        #Verify(ExportRequest)
    }
    class PermissionCheck
    class ReviewStatusCheck
    class AssetsCheck
    class DurationCheck
    class ExportRequest {
        <<record>>
        +Project Project
        +Preset IExportPreset
        +User User
        +MediaDuration TimeSpan
    }
    ExportCheck <|-- PermissionCheck
    ExportCheck <|-- ReviewStatusCheck
    ExportCheck <|-- AssetsCheck
    ExportCheck <|-- DurationCheck
    ExportCheck o-- ExportCheck : next
    ExportCheck ..> ExportRequest

    class IExportRenderer {
        <<interface>>
        +Render(ExportJob, CancellationToken) ExportSummary
    }
    class ExportRenderer {
        <<abstract>>
        +Render(ExportJob, CancellationToken) ExportSummary
        #RenderLabel(ExportJob) string
        #FinishLabel(ExportJob) string
        #AddWarnings(ExportJob, List~string~)
        #ExtraBytes(ExportJob) long
    }
    class SocialRenderer
    class WebRenderer
    class ArchiveRenderer
    class RendererRouter
    class SimulatedRenderer
    IExportRenderer <|.. ExportRenderer
    IExportRenderer <|.. RendererRouter
    IExportRenderer <|.. SimulatedRenderer
    ExportRenderer <|-- SocialRenderer
    ExportRenderer <|-- WebRenderer
    ExportRenderer <|-- ArchiveRenderer
    RendererRouter o-- IExportRenderer

    class ISubject {
        <<interface>>
        +Attach(IObserver)
        +Detach(IObserver)
        +Notify()
    }
    class IObserver {
        <<interface>>
        +Update(ISubject)
    }
    class ExportJob {
        +Status ExportJobStatus
        +Progress int
        +CurrentStep string
        +Summary ExportSummary
        +Start()
        +ReportProgress(int, string)
        +Complete(ExportSummary)
        +Fail(string)
        +Cancel()
        +Requeue()
    }
    class ExportSummary {
        <<record>>
        +FileName string
        +Settings ExportSettings
        +SizeBytes long
        +RenderTime TimeSpan
        +Warnings List
    }
    class ExportPanel {
        <<UserControl>>
        +Update(ISubject)
    }
    ISubject <|.. ExportJob
    IObserver <|.. ExportPanel
    ExportJob o-- IObserver
    ExportJob --> IExportPreset
    ExportJob ..> ExportSummary

    class ExportQueue {
        +Jobs IReadOnlyList~ExportJob~
        +Enqueue(ExportJob)
        +Cancel(ExportJob)
        +Retry(ExportJob)
        +WaitForAll()
    }
    class IExportService {
        <<interface>>
        +Presets IReadOnlyList~IExportPreset~
        +JobsOf(Project) IReadOnlyList~ExportJob~
        +Request(Project, PresetKind, IObserver) ExportJob
        +Cancel(ExportJob)
        +Retry(ExportJob)
    }
    class ExportFacade {
        <<Facade>>
    }
    IExportService <|.. ExportFacade
    ExportFacade --> PresetCatalog
    ExportFacade --> ExportCheck
    ExportFacade --> ExportQueue
    ExportFacade ..> ExportJob : creates
    ExportQueue o-- ExportJob
    ExportQueue --> IExportRenderer
    ExportPanel --> IExportService
```

## Pattern matrix

| Pattern | Design problem | Participating classes | Usage scenario | Benefit / trade-off |
|---|---|---|---|---|
| **Facade** (structural) | An export touches many parts: the preset catalog, the checks, the job, the queue, the renderers and the observers. The screen should not know any of them. | `IExportService` and `ExportFacade` (the facade), `PresetCatalog`, `ExportCheck` chain, `ExportJob`, `ExportQueue` (the subsystem) | `ExportPanel` only calls `Request(project, preset)`; the facade checks the login, measures the project, runs the checks, creates the job, attaches the observer and queues it. Cancel and Retry go through it too. Demo stage 4b. | The GUI depends on one small interface and the subsystem can change freely. Trade-off: the facade can grow into a "god class" if every new feature is added to it. |
| **Builder** (creational) | `ExportSettings` has 8 values and each preset needs a different mix; a long constructor call is hard to read and easy to get wrong. | `ExportSettingsBuilder` (builder), `ExportSettings` (product), `SocialPreset`, `WebPreset`, `ArchivePreset` (directors) | Each preset builds its settings step by step, for example `Container("mp4").VideoSize(1080, 1920, 30).VideoBitrate(8000)`. `Build()` refuses bad combinations (no container, width without height). Demo stage 5. | Readable code and one place that checks the values. Trade-off: one extra class. |
| **Strategy** (behavioral) | Each preset computes its output (format, size, quality, limits, file name) in a different way, and the export code must not be full of `if (preset == ...)`. | `IExportPreset` (Strategy), `SocialPreset`, `WebPreset`, `ArchivePreset` (Concrete Strategies), `PresetCatalog` | The *Preset* drop-down lists `PresetCatalog.All`; the chosen preset produces the settings, the size estimate and the file name. Demo stage 1. | A new preset is a new class and one line in the catalog, nothing else changes. Trade-off: one more class per preset. |
| **Template Method** (behavioral) | Every export goes through the same steps in the same order (check sources, render, mix audio, finish), but the step names, warnings and extra size differ per preset. | `ExportRenderer` (abstract, `Render()` is the template), `SocialRenderer`, `WebRenderer`, `ArchiveRenderer`, `RendererRouter` | A 4K project exported as Social shows the warning "cropped to 9:16"; as Web: "scaled down to 1920x1080"; an Archive adds the source files to its size. Demo stage 4b. | The order of steps is fixed in one place, so a renderer cannot skip the source check. Trade-off: renderers are tied to the base class. |
| **Chain of Responsibility** (behavioral) | A request must pass several independent checks (permission, review status, assets, length). One big method with all of them would be hard to read and change. | `ExportCheck` (Handler), `PermissionCheck`, `ReviewStatusCheck`, `AssetsCheck`, `DurationCheck`, `ExportRequest`; the chain is built in `Program` and used by `ExportFacade` | An Editor is refused at the first link; a Publisher on a draft is refused by `ReviewStatusCheck`; a deleted source file is refused by `AssetsCheck`. Demo stage 4. | Each rule lives in its own class and a new rule is added without touching the others. Trade-off: the order of the chain matters, and a refusal is only seen when it is reached. |
| **Observer** (behavioral, shared with Module 5) | The screen must follow a job that runs on another thread, without polling. | `ISubject` / `IObserver` (Core), `ExportJob` (Subject), `ExportPanel` (Observer, hands updates to the UI thread with `BeginInvoke`) | The progress bar and the table update by themselves while the worker thread renders. Demo stages 2 and 3. | The job knows nothing about the screen. Trade-off: updates arrive on the worker thread and must be marshalled to the UI thread. |

`ExportQueue` (a background worker thread with a blocking queue) is not a pattern; it is the plain structure that runs the jobs.

## Runnable scenarios

```
dotnet run --project MediaStudio.Module6.Demo
```

| Stage | Shows |
|---|---|
| 1 | The three presets for a vertical video and an audio-only podcast (Strategy) |
| 2 | A job going Queued, Running, Failed, Queued, Completed, refused moves, progress events (Observer) |
| 3 | The queue on a background thread: cancel while waiting, a failure and a retry |
| 4 | The chain of checks: permission, review status, assets, length (Chain of Responsibility) |
| 4b | The facade end to end, with the Template Method renderers and their warnings |
| 5 | Building export settings step by step and refusing bad ones (Builder) |

### Try it in the app

1. Sign in as **Ahmed**, open *Studio Podcast - Episode 1*, go to *Assets* and import a small `.txt` file.
2. *Export*, choose Social, press **Export**: *Permission denied* (Editors cannot export). Go to *Review* and **Submit for review**. Log out.
3. Sign in as **Sara**, *Review*, **Approve**. Log out.
4. Sign in as **Omar**, *Export*, choose **Archive**: watch the job go Queued, Running, Completed; select it to see the summary.
5. Export **Social**, press **Cancel job** while it runs; then **Retry**.

## Files

```
MediaStudio.Module6/
  Presets/     PresetKind.cs, ExportSettings.cs, ExportSettingsBuilder.cs, IExportPreset.cs,
               PresetMath.cs, SocialPreset.cs, WebPreset.cs, ArchivePreset.cs, PresetCatalog.cs
  Jobs/        ExportJobStatus.cs, ExportJob.cs, ExportSummary.cs, ExportQueue.cs
  Validation/  ExportRequest.cs, ExportCheck.cs, PermissionCheck.cs, ReviewStatusCheck.cs,
               AssetsCheck.cs, DurationCheck.cs, ProjectDuration.cs
  Rendering/   IExportRenderer.cs, SimulatedRenderer.cs, ExportRenderer.cs,
               SocialRenderer.cs, WebRenderer.cs, ArchiveRenderer.cs, RendererRouter.cs
  Services/    IExportService.cs, ExportFacade.cs
MediaStudio.Module6.Demo/   the runnable scenarios (stages 1 to 5)
MediaStudio.App/Forms/ExportPanel.cs   the Export tab
```
