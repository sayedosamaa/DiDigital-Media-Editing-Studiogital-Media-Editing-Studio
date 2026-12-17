\# Module 6 — Export Presets \& Job Tracking



Finished projects are rendered or packaged with a \*\*preset\*\* (Social, Web or Archive). Exports are queued and run

one after another in the background; the screen shows each job's progress, errors and output summary.

Rendering is \*\*simulated\*\* (no real codec), but every state change, check, queue move and progress step is real.



\*\*Owner:\*\* Salma Magdy



\## Features



| Feature (PDF) | Where in the app | Main classes |

|---|---|---|

| Choose a Social, Web or Archive preset | Workspace → \*Export\* → Preset | `IExportPreset`, `PresetCatalog` |

| Queue export jobs (one after another, in the background) | \*Export\* → Export | `ExportService`, `ExportQueue` |

| Show progress | \*Export\* → jobs table and progress bar (updates by itself) | `ExportJob`, `ExportPanel` |

| Show errors | \*Export\* → job status \*Failed\* + message; refused requests show why | `ExportCheck` chain, `ExportRenderer` |

| Show output summary | \*Export\* → select a finished job | `ExportSummary` |

| Cancel a waiting or running job, retry a failed one | \*Export\* → Cancel job / Retry | `ExportQueue`, `ExportService` |



\### Rules

\- Only the \*\*Owner\*\* and \*\*Publishers\*\* can export. Only the person who asked, or the Owner, can cancel or retry.

\- \*\*Social\*\* and \*\*Web\*\* exports need a project that is \*Approved\* or \*Published\* (Module 5). \*\*Archive\*\* is allowed in any status.

\- The project needs assets and their files must still exist. A preset can limit the length (Social: 90 seconds).

\- A project with only images or text exports as a 10 second clip.



| Preset | Output | Limit |

|---|---|---|

| Social | MP4 1080x1920, 30 fps, 8 Mbps (MP3 for audio-only) | 90 seconds |

| Web | WebM, long side up to 1920, 5 Mbps (MP3 for audio-only) | none |

| Archive | ZIP: full quality render + the original assets | none |



\### Job statuses (a transition table, not the State pattern: that is Module 5's)



```mermaid

stateDiagram-v2

&#x20;   \[\*] --> Queued

&#x20;   Queued --> Running : worker picks it up

&#x20;   Queued --> Cancelled : Cancel

&#x20;   Running --> Completed

&#x20;   Running --> Failed : error while rendering

&#x20;   Running --> Cancelled : Cancel

&#x20;   Failed --> Queued : Retry

&#x20;   Cancelled --> Queued : Retry

&#x20;   Completed --> \[\*]

```



\## UML class diagram



```mermaid

classDiagram

&#x20;   direction LR



&#x20;   %% ---- Strategy: presets ----

&#x20;   class IExportPreset {

&#x20;       <<interface>>

&#x20;       +Kind PresetKind

&#x20;       +Name string

&#x20;       +CreateSettings(Project) ExportSettings

&#x20;       +EstimateSizeBytes(ExportSettings, TimeSpan) long

&#x20;       +BuildFileName(Project) string

&#x20;   }

&#x20;   class SocialPreset

&#x20;   class WebPreset

&#x20;   class ArchivePreset

&#x20;   class PresetCatalog {

&#x20;       +All IReadOnlyList\~IExportPreset\~

&#x20;       +Get(PresetKind) IExportPreset

&#x20;   }

&#x20;   class ExportSettings {

&#x20;       <<record>>

&#x20;       +Container, Width, Height, FrameRate

&#x20;       +VideoBitrateKbps, AudioBitrateKbps

&#x20;       +MaxDuration, PackageSourceAssets

&#x20;   }

&#x20;   IExportPreset <|.. SocialPreset

&#x20;   IExportPreset <|.. WebPreset

&#x20;   IExportPreset <|.. ArchivePreset

&#x20;   PresetCatalog o-- IExportPreset

&#x20;   IExportPreset ..> ExportSettings



&#x20;   %% ---- Chain of Responsibility: checks ----

&#x20;   class ExportCheck {

&#x20;       <<abstract>>

&#x20;       -\_next ExportCheck

&#x20;       +SetNext(ExportCheck) ExportCheck

&#x20;       +Check(ExportRequest)

&#x20;       #Verify(ExportRequest)\*

&#x20;   }

&#x20;   class PermissionCheck

&#x20;   class ReviewStatusCheck

&#x20;   class AssetsCheck

&#x20;   class DurationCheck

&#x20;   class ExportRequest {

&#x20;       <<record>>

&#x20;       +Project, Preset, User, MediaDuration

&#x20;   }

&#x20;   ExportCheck <|-- PermissionCheck

&#x20;   ExportCheck <|-- ReviewStatusCheck

&#x20;   ExportCheck <|-- AssetsCheck

&#x20;   ExportCheck <|-- DurationCheck

&#x20;   ExportCheck o-- ExportCheck : next

&#x20;   ExportCheck ..> ExportRequest



&#x20;   %% ---- Template Method: rendering ----

&#x20;   class IExportRenderer {

&#x20;       <<interface>>

&#x20;       +Render(ExportJob, CancellationToken) ExportSummary

&#x20;   }

&#x20;   class ExportRenderer {

&#x20;       <<abstract>>

&#x20;       +Render(ExportJob, CancellationToken) ExportSummary

&#x20;       #RenderLabel(ExportJob) string\*

&#x20;       #FinishLabel(ExportJob) string\*

&#x20;       #AddWarnings(ExportJob, List\~string\~)

&#x20;       #ExtraBytes(ExportJob) long

&#x20;   }

&#x20;   class SocialRenderer

&#x20;   class WebRenderer

&#x20;   class ArchiveRenderer

&#x20;   class RendererRouter

&#x20;   class SimulatedRenderer

&#x20;   IExportRenderer <|.. ExportRenderer

&#x20;   IExportRenderer <|.. RendererRouter

&#x20;   IExportRenderer <|.. SimulatedRenderer

&#x20;   ExportRenderer <|-- SocialRenderer

&#x20;   ExportRenderer <|-- WebRenderer

&#x20;   ExportRenderer <|-- ArchiveRenderer

&#x20;   RendererRouter o-- IExportRenderer



&#x20;   %% ---- Observer: job progress (ISubject / IObserver live in Core) ----

&#x20;   class ISubject {

&#x20;       <<interface, Core>>

&#x20;       +Attach(IObserver)

&#x20;       +Detach(IObserver)

&#x20;       +Notify()

&#x20;   }

&#x20;   class IObserver {

&#x20;       <<interface, Core>>

&#x20;       +Update(ISubject)

&#x20;   }

&#x20;   class ExportJob {

&#x20;       +Status ExportJobStatus

&#x20;       +Progress int

&#x20;       +CurrentStep string

&#x20;       +Summary ExportSummary

&#x20;       +Start()

&#x20;       +ReportProgress(int, string)

&#x20;       +Complete(ExportSummary)

&#x20;       +Fail(string)

&#x20;       +Cancel()

&#x20;       +Requeue()

&#x20;   }

&#x20;   class ExportSummary {

&#x20;       <<record>>

&#x20;       +FileName, Settings, SizeBytes

&#x20;       +RenderTime, Warnings

&#x20;   }

&#x20;   class ExportPanel {

&#x20;       <<WinForms tab>>

&#x20;       +Update(ISubject)

&#x20;   }

&#x20;   ISubject <|.. ExportJob

&#x20;   IObserver <|.. ExportPanel

&#x20;   ExportJob o-- IObserver

&#x20;   ExportJob --> IExportPreset

&#x20;   ExportJob ..> ExportSummary



&#x20;   %% ---- Queue and service ----

&#x20;   class ExportQueue {

&#x20;       +Jobs IReadOnlyList\~ExportJob\~

&#x20;       +Enqueue(ExportJob)

&#x20;       +Cancel(ExportJob)

&#x20;       +Retry(ExportJob)

&#x20;       +WaitForAll()

&#x20;   }

&#x20;   class IExportService {

&#x20;       <<interface>>

&#x20;       +Presets

&#x20;       +JobsOf(Project) IReadOnlyList\~ExportJob\~

&#x20;       +Request(Project, PresetKind, IObserver) ExportJob

&#x20;       +Cancel(ExportJob)

&#x20;       +Retry(ExportJob)

&#x20;   }

&#x20;   class ExportService

&#x20;   IExportService <|.. ExportService

&#x20;   ExportService --> ExportQueue

&#x20;   ExportService --> ExportCheck

&#x20;   ExportQueue o-- ExportJob

&#x20;   ExportQueue --> IExportRenderer

&#x20;   ExportPanel --> IExportService

```



\## Pattern matrix



| Pattern | Design problem | Participating classes | Usage scenario | Benefit / trade-off |

|---|---|---|---|---|

| \*\*Strategy\*\* (behavioral) | Each preset computes its output (format, size, quality, limits, file name) in a different way, and the export code must not be full of `if (preset == ...)`. | `IExportPreset` (Strategy), `SocialPreset`, `WebPreset`, `ArchivePreset` (Concrete Strategies), `PresetCatalog`, `ExportSettings` | The \*Preset\* drop-down lists `PresetCatalog.All`; the chosen preset produces the settings, the size estimate and the file name. Demo stage 1. | A new preset is a new class and one line in the catalog, nothing else changes. Trade-off: one more class per preset. |

| \*\*Template Method\*\* (behavioral) | Every export goes through the same steps in the same order (check sources, render, mix audio, finish), but the step names, warnings and extra size differ per preset. | `ExportRenderer` (abstract, `Render()` is the template), `SocialRenderer`, `WebRenderer`, `ArchiveRenderer`, `RendererRouter` | A 4K project exported as Social shows the warning "cropped to 9:16"; as Web: "scaled down to 1920x1080"; an Archive adds the source files to its size. Demo stage 4b. | The order of steps is fixed in one place, so a renderer cannot skip the source check. Trade-off: renderers are tied to the base class. |

| \*\*Chain of Responsibility\*\* (behavioral) | A request must pass several independent checks (permission, review status, assets, length). One big method with all of them would be hard to read and change. | `ExportCheck` (Handler), `PermissionCheck`, `ReviewStatusCheck`, `AssetsCheck`, `DurationCheck`, `ExportRequest`, built in `ExportService` and `Program` | An Editor is refused at the first link; a Publisher on a draft is refused by `ReviewStatusCheck`; a deleted source file is refused by `AssetsCheck`. Demo stage 4. | Each rule lives in its own class and a new rule is added without touching the others. Trade-off: the order of the chain matters, and a refusal is only seen when it is reached. |

| \*\*Observer\*\* (behavioral, shared with Module 5) | The screen must follow a job that runs on another thread, without polling. | `ISubject` / `IObserver` (Core), `ExportJob` (Subject), `ExportPanel` (Observer, hands updates to the UI thread with `BeginInvoke`) | The progress bar and the table update by themselves while the worker thread renders. Demo stages 2 and 3. | The job knows nothing about the screen. Trade-off: updates arrive on the worker thread and must be marshalled to the UI thread. |



`ExportQueue` (a background worker thread with a blocking queue) and `ExportService` (the single entry point that

runs the checks and queues the job) are not patterns; they are the plain structure that connects them.



\## Runnable scenarios



```

dotnet run --project MediaStudio.Module6.Demo

```



| Stage | Shows |

|---|---|

| 1 | The three presets for a vertical video and an audio-only podcast (Strategy) |

| 2 | A job going Queued → Running → Failed → Queued → Completed, refused moves, progress events (Observer) |

| 3 | The queue on a background thread: cancel while waiting, a failure and a retry, cancel while running |

| 4 | The chain of checks: permission, review status, assets, length (Chain of Responsibility) |

| 4b | The export service end to end, with the Template Method renderers and their warnings |



\### Try it in the app



1\. Sign in as \*\*Ahmed\*\* → \*Studio Podcast - Episode 1\* → \*Assets\* → import a small `.txt` file.

2\. \*Export\* → Social → \*\*Export\*\* → \*Permission denied\* (Editors cannot export). \*Review\* → \*\*Submit for review\*\*. Log out.

3\. Sign in as \*\*Sara\*\* → \*Review\* → \*\*Approve\*\*. Log out.

4\. Sign in as \*\*Omar\*\* → \*Export\* → \*\*Archive\*\* → watch the job go Queued → Running → Completed; select it to see the summary.

5\. Export \*\*Social\*\*, and press \*\*Cancel job\*\* while it runs; then \*\*Retry\*\*.



\## Files



```

MediaStudio.Module6/

&#x20; Presets/     PresetKind.cs, ExportSettings.cs, IExportPreset.cs, PresetMath.cs,

&#x20;              SocialPreset.cs, WebPreset.cs, ArchivePreset.cs, PresetCatalog.cs

&#x20; Jobs/        ExportJobStatus.cs, ExportJob.cs, ExportSummary.cs, ExportQueue.cs

&#x20; Validation/  ExportRequest.cs, ExportCheck.cs, PermissionCheck.cs, ReviewStatusCheck.cs,

&#x20;              AssetsCheck.cs, DurationCheck.cs, ProjectDuration.cs

&#x20; Rendering/   IExportRenderer.cs, SimulatedRenderer.cs, ExportRenderer.cs,

&#x20;              SocialRenderer.cs, WebRenderer.cs, ArchiveRenderer.cs, RendererRouter.cs

&#x20; Services/    IExportService.cs, ExportService.cs

MediaStudio.Module6.Demo/   the runnable scenarios

MediaStudio.App/Forms/ExportPanel.cs   the Export tab



