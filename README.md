# Digital Media Editing & Publishing Studio

A desktop application (C# / .NET 9, WinForms) for creators who organize images, audio, video and text
overlays into projects, apply non-destructive edits, collaborate on reviews and export finished media.
Design Patterns Projects 2026 — project 4.

## Run it

**Visual Studio:** open `MediaStudio.sln` → right-click **MediaStudio.App** → *Set as Startup Project* → **F5**.

**Command line:**

```bash
dotnet run --project MediaStudio.App
```

Data lives in memory and is re-seeded on every start. Demo accounts (sign in by picking one):

| User  | Email               |
|-------|---------------------|
| Ahmed | ahmed@studio.test   |
| Mona  | mona@studio.test    |
| Sara  | sara@studio.test    |
| Omar  | omar@studio.test    |
| Karim | karim@studio.test   |

Roles are given **per project**, not per user (see Module 1).

## Solution structure

| Project | What it holds | Who touches it |
|---|---|---|
| `MediaStudio.Core` | Shared domain: users, session, projects, roles, versions | Everyone (carefully, see below) |
| `MediaStudio.Module1` | Module 1 logic: accounts, project creation, permissions, versions | Module 1 |
| `MediaStudio.ModuleN` | One class library per module (to be added) | Module N owner |
| `MediaStudio.App` | The **single** WinForms GUI for all modules | Everyone: add your forms here |
| `docs/` | Design docs, UML, pattern matrices | Everyone: one folder per module |

## Design patterns — who uses what

The course needs at least **7 distinct** GoF patterns across the three categories. A pattern used twice
only counts once, so check this table before picking one and add yours when you start.

| Pattern | Category | Module | Where |
|---|---|---|---|
| Builder (+ Director) | Creational | 1 | `ProjectBuilder`, `ProjectTemplateDirector` |
| Singleton | Creational | 1 | `SessionManager` |
| Proxy (protection) | Structural | 1 | `ProjectServiceProxy` |
| Memento | Behavioral | 1 | `Project` / `ProjectVersion` / `ProjectVersionHistory` |
| *Suggested:* Factory Method | Creational | 2 | one importer per asset type (image, audio, video, text) |
| *Suggested:* Composite | Structural | 3 | scenes → tracks → layers → clips tree |
| Command | Behavioral | 4 | `IEditCommand` + Crop/Rotate/Volume/TextOverlay/AddEffect commands, `CommandHistory` |
| Decorator | Structural | 4 | `IClipRenderer`, `ClipRenderer`, `EffectDecorator` + Grayscale/Blur/Fade effects |
| State | Behavioral | 5 | `IReviewState`, `DraftState` / `InReviewState` / `ApprovedState` / `RejectedState` / `PublishedState`, `ReviewContext` |
| Strategy | Behavioral | 6 | `IExportPreset`, `SocialPreset` / `WebPreset` / `ArchivePreset`, `PresetCatalog` |
| Facade | Structural | 6 | `IExportService`, `ExportFacade` |
| Builder | Creational | 6 | `ExportSettingsBuilder` builds `ExportSettings` (also used by Module 1) |
| Template Method | Behavioral | 6 | `ExportRenderer`, `SocialRenderer` / `WebRenderer` / `ArchiveRenderer` |
| Chain of Responsibility | Behavioral | 6 | `ExportCheck` → `PermissionCheck` → `ReviewStatusCheck` → `AssetsCheck` → `DurationCheck` |
| Observer | Behavioral | 5 (6 reuses it) | `ISubject` / `IObserver` (Core), `ReviewContext` → `ReviewNotifier`; Module 6: ExportJob (Subject) → ExportPanel (Observer) |

## Shared parts every module should reuse

### Who is logged in — `SessionManager` (Core)

```csharp
var user = SessionManager.Instance.CurrentUser;   // null when nobody is signed in
```

Do not create another session/current-user class. It is the project's only Singleton.

### Roles and permissions — `Project.GetRoleOf` + `PermissionDeniedException` (Core)

```csharp
ProjectRole? role = project.GetRoleOf(user);       // Owner, Editor, Reviewer, Publisher, or null (not a member)
throw new PermissionDeniedException("Sara (Reviewer) is not allowed to approve");
```

- Check permissions in **one place** per module (a proxy in front of your service, like `ProjectServiceProxy`),
  not inside forms.
- Throw `PermissionDeniedException` when a role is not allowed. The GUI's `Ui.Run` already turns it into a
  "Permission denied" message box.
- Roles already mean: **Owner** = everything, **Editor** = edit content and versions,
  **Reviewer** = review (Module 5), **Publisher** = publish/export (Modules 5–6).

### The project — `Project` (Core)

- `Project` is the root that every module hangs its content on (assets, timeline, review status, exports).
  Add your data as a property on `Project` (or a class it owns) instead of a separate global list.
- Its constructor and every method that changes it are `internal`. Only assemblies listed in
  `MediaStudio.Core.csproj` → `<InternalsVisibleTo>` can call them. If your module must change a project,
  add your project there:

  ```xml
  <InternalsVisibleTo Include="MediaStudio.Module3" />
  ```

  This is deliberate: the GUI cannot change a project without going through the Builder or a permission proxy.
- `project.Settings` (`Width`, `Height`, `FrameRate`, `IsAudioOnly`) is the output canvas — use it for the
  timeline (Module 3) and export presets (Module 6).
- **Versions:** a `ProjectVersion` snapshot currently captures `Name`, `Description` and `Settings`.
  If your module adds content that should be versioned (e.g. the timeline), add it to `ProjectVersion`,
  `Project.CreateSnapshot` and `Project.Restore`, and **deep-copy** it in the snapshot.

### The GUI — `MediaStudio.App`

- One GUI for everyone. Put your forms in `MediaStudio.App/Forms/` (e.g. `Forms/Timeline/...`).
- `Program.cs` is the composition root: create your repositories/services there **once** and pass them
  to forms. The GUI should only see your service's interface (the proxy), never the real service.
- The natural entry point for project features is `ProjectWorkspaceForm`: add a tab
  (`tabs.TabPages.Add(Page("Timeline", BuildTimelineTab()))`).
- Reuse the helpers in `Ui.cs` so all screens look the same:

  | Helper | Use |
  |---|---|
  | `Ui.Run(this, () => ...)` | run an action; shows friendly message boxes for `PermissionDeniedException`, `InvalidOperationException`, `ArgumentException` |
  | `Ui.Header`, `Ui.Page` | dark title bar + body layout |
  | `Ui.Column`, `Ui.Row` | vertical / horizontal layout (a control with `Dock = Fill` takes the free space) |
  | `Ui.PrimaryButton`, `SecondaryButton`, `DangerButton` | styled buttons |
  | `Ui.Table(...)`, `Ui.Selected<T>(list)` | details `ListView` with an object in each row's `Tag` |
  | `Choice<T>` | ComboBox item with a value and display text |

- Forms are built in code (no `.Designer.cs`), so double-clicking opens code, not the designer.

### Demo data — `SeedData` (Module 1)

Add your sample assets/clips/etc. to the seeded project(s) so every module can be demoed right after launch.

## Module 1 — User Accounts & Project Workspaces

> Creators, reviewers and publishers collaborate on media projects.
> Create projects; assign roles; manage project visibility and editable versions.

### Features

| Feature | Where in the app |
|---|---|
| Register / sign in / log out | Sign-in screen, *Log out* on the projects screen |
| Create a project from a template (Blank, Social video, Web video, Podcast) | *New project* |
| Projects list: owner, your role, visibility, format, versions | Projects screen |
| Rename, edit description, change visibility | Workspace → *Details* |
| Add members, change roles, remove members | Workspace → *Members* |
| Save a version, restore any version | Workspace → *Versions* |
| Role-based permissions on every action | Any refused action shows *Permission denied* |

### Permission matrix

| Operation | Owner | Editor | Reviewer | Publisher | Non-member |
|---|:-:|:-:|:-:|:-:|:-:|
| View project | ✓ | ✓ | ✓ | ✓ | only if Public |
| Create project | ✓ | ✓ | ✓ | ✓ | ✓ |
| Rename / edit description | ✓ | ✓ | ✗ | ✗ | ✗ |
| Save / restore version | ✓ | ✓ | ✗ | ✗ | ✗ |
| Add / remove member, change role | ✓ | ✗ | ✗ | ✗ | ✗ |
| Change visibility | ✓ | ✗ | ✗ | ✗ | ✗ |
| Delete project | ✓ | ✗ | ✗ | ✗ | ✗ |

### Patterns

| Pattern | Problem it solves | Participants |
|---|---|---|
| **Builder** | A valid project needs a name, an owner who is the `Owner` member, settings and an initial version; building it field by field lets half-built projects leak out. | Builder `ProjectBuilder`, Director `ProjectTemplateDirector`, Product `Project` |
| **Singleton** | The whole app must agree on one signed-in user. | `SessionManager` |
| **Proxy** | Every project operation must respect the member's role without scattering checks in forms. | Subject `IProjectService`, RealSubject `ProjectService`, Proxy `ProjectServiceProxy` |
| **Memento** | Save the project's content and restore it later without exposing `Project`'s internals. | Originator `Project`, Memento `ProjectVersion`, Caretaker `ProjectVersionHistory` |

### Demo scenario

1. Sign in as **Ahmed** → *New project* → *Social video*, "Summer Promo" → 1080×1920, Ahmed is Owner, *v1 Initial* saved.
2. *Members*: add Mona (Editor) and Sara (Reviewer). Log out.
3. Sign in as **Sara** → open the project → *Rename* → **Permission denied** (Proxy).
4. Sign in as **Mona** → rename to "Summer Promo 2026" → *Versions* → save *v2*.
5. Restore *v1* → the old name comes back; v1 and v2 both remain (Memento).
6. Sign in as **Karim** → the Private project is hidden; once Ahmed makes it Public, Karim can view it but not edit it.

### Files

```
MediaStudio.Core/
  Accounts/User.cs, SessionManager.cs
  Projects/Project.cs, ProjectMember.cs, ProjectRole.cs, ProjectSettings.cs,
           ProjectVersion.cs, ProjectVersionHistory.cs, ProjectVisibility.cs
  PermissionDeniedException.cs
MediaStudio.Module1/
  Accounts/UserRepository.cs, AccountService.cs
  Projects/ProjectBuilder.cs, ProjectTemplateDirector.cs, ProjectTemplate.cs,
           IProjectService.cs, ProjectService.cs, ProjectServiceProxy.cs, ProjectRepository.cs
  SeedData.cs
MediaStudio.App/
  Program.cs, Ui.cs
  Forms/LoginForm.cs, ProjectsForm.cs, NewProjectDialog.cs, ProjectWorkspaceForm.cs
docs/module1/Module1-Design.html   ← UML class diagram, pattern matrix, design notes
```

## Adding your module (checklist)

1. Branch from `module-1-workspace` (or `main` once it is merged): `git checkout -b module-N-<name>`.
2. Add a class library `MediaStudio.ModuleN` (net9.0) that references `MediaStudio.Core`, and add it to the solution.
3. Reference it from `MediaStudio.App`, wire your services in `Program.cs`, and add your screens/tab.
4. Claim your patterns in the table above.
5. Add `docs/moduleN/` with your part of the UML and pattern matrix.
