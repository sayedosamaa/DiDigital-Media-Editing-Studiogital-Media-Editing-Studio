# Module 5 — Review & Publishing Workflow

A project moves through review stages: **Draft → In review → Approved / Rejected → Published**.
Members submit, approve, reject and publish with comments. Only the allowed moves work, and only for
the right roles. Members are notified when the status changes.

**Owner:** Nour Eldin Ayman

## Features

| Feature | Where in the app |
|---|---|
| Current status and the full history (who, from → to, comment) | Workspace → *Review* |
| Submit for review / Approve / Reject / Publish, each with a comment | *Review* → buttons |
| Reject needs a comment; a rejected project can be submitted again | *Review* |
| Only allowed moves (e.g. can't publish a draft) | Refused moves show why |
| Role rules: Editor submits, Reviewer approves/rejects, Publisher publishes, Owner all | Refused roles show *Permission denied* |
| Notifications for the members who need to know | *Review* → *My notifications* |

Demo data: the seeded project *Studio Podcast - Episode 1* has Mona (Owner), Ahmed (Editor),
Sara (Reviewer) and Omar (Publisher), so the whole flow can be tried by signing in as each of them.

## Allowed moves (State)

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> InReview : Submit (Owner, Editor)
    InReview --> Approved : Approve (Owner, Reviewer)
    InReview --> Rejected : Reject + comment (Owner, Reviewer)
    Rejected --> InReview : Submit again (Owner, Editor)
    Approved --> Published : Publish (Owner, Publisher)
    Published --> [*]
```

## UML class diagram

```mermaid
classDiagram
    direction LR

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

    class ReviewContext {
        -_observers List~IObserver~
        -_history List~ReviewEntry~
        +Project Project
        ~State IReviewState
        +Status ReviewStatus
        +History IReadOnlyList~ReviewEntry~
        +LastChange ReviewEntry
        ~Submit(User, string)
        ~Approve(User, string)
        ~Reject(User, string)
        ~Publish(User, string)
        ~MoveTo(IReviewState, User, string)
    }
    class IReviewState {
        <<interface>>
        +Status ReviewStatus
        +Submit(ReviewContext, User, string)
        +Approve(ReviewContext, User, string)
        +Reject(ReviewContext, User, string)
        +Publish(ReviewContext, User, string)
    }
    class ReviewState {
        <<abstract>>
        refuses every action by default
    }
    class DraftState
    class InReviewState
    class ApprovedState
    class RejectedState
    class PublishedState

    class ReviewNotifier {
        -_notifications List~ReviewNotification~
        +Update(ISubject)
        +For(User) IReadOnlyList~ReviewNotification~
    }
    class ReviewNotification {
        <<record>>
        +Recipient User
        +When DateTime
        +Message string
    }
    class ReviewEntry {
        <<record>>
        +When, By, From, To, Comment
    }

    class IReviewService {
        <<interface>>
        +GetReview(Project) ReviewContext
        +Submit(Project, string)
        +Approve(Project, string)
        +Reject(Project, string)
        +Publish(Project, string)
        +GetMyNotifications()
    }
    class ReviewService {
        -_reviews one ReviewContext per project
        -RequireRole(Project, action, roles)
    }
    class Project {
        <<Core>>
        +GetRoleOf(User) ProjectRole
        +Members
    }

    ISubject <|.. ReviewContext
    IObserver <|.. ReviewNotifier
    ReviewContext o-- IObserver : observers
    ReviewContext --> IReviewState : current state
    ReviewContext o-- ReviewEntry : history
    ReviewContext --> Project
    IReviewState <|.. ReviewState
    ReviewState <|-- DraftState
    ReviewState <|-- InReviewState
    ReviewState <|-- ApprovedState
    ReviewState <|-- RejectedState
    ReviewState <|-- PublishedState
    ReviewNotifier o-- ReviewNotification
    IReviewService <|.. ReviewService
    ReviewService o-- ReviewContext
    ReviewService --> ReviewNotifier : attaches to each review
```

## Pattern matrix

| Pattern | Design problem | Participating classes | Usage scenario | Benefit / Trade-off |
|---|---|---|---|---|
| **State** (Behavioral) | Each status allows different actions. Without the pattern every action would need a big `if/switch` on the status, repeated in many places and easy to get wrong. | State `IReviewState`, base `ReviewState`; Concrete states `DraftState`, `InReviewState`, `ApprovedState`, `RejectedState`, `PublishedState`; Context `ReviewContext` | A reviewer presses *Approve*: `ReviewContext` hands it to the current state. `InReviewState` moves to `ApprovedState`; `DraftState` refuses ("Can't approve it: the project is Draft"). | Each status's rules live in one small class, and a new status is a new class. Trade-off: more classes, and the moves are spread over them. |
| **Observer** (Behavioral) | When the status changes, the right people must be told, without the review knowing who listens or how they are told. | Subject `ISubject` (Core), Concrete subject `ReviewContext`; Observer `IObserver` (Core), Concrete observer `ReviewNotifier` | Ahmed submits: `ReviewContext` calls `Notify()`, `ReviewNotifier.Update` puts a message in Sara's (Reviewer) inbox. After approval, Omar (Publisher) is told. | The review and the notifications are independent; more observers can be attached (Module 6 reuses `ISubject`/`IObserver` for job progress). Trade-off: observers run in order on every change, and the flow is harder to follow in a debugger. |

Role checks live in one place, `ReviewService.RequireRole`, before the state is asked. The states and
`ReviewContext`'s actions are `internal`, so the GUI can't skip the role check.

## Runnable scenario

```bash
dotnet run --project MediaStudio.Module5.Tests
```

It takes a project through the whole flow (submit → reject → resubmit → approve → publish) with four
users. It shows refused moves (approving a draft, submitting a published project), refused roles
(a Publisher submitting, an Editor publishing), a reject with no comment, the history and each user's
notifications. Each check prints `[OK]`.

In the app: sign in as **Ahmed** → open *Studio Podcast - Episode 1* → *Review* → *Submit for review*.
Log out, sign in as **Sara** → she sees the notification → *Approve* or *Reject*. Then sign in as
**Omar** → *Publish*.

## Files

```
MediaStudio.Core/Observers/ISubject.cs, IObserver.cs         ← shared with Module 6
MediaStudio.Module5/
  Review/ReviewContext.cs, ReviewStatus.cs, ReviewEntry.cs
  States/IReviewState.cs, ReviewState.cs (base + the 5 states)
  Notifications/ReviewNotifier.cs
  Services/IReviewService.cs, ReviewService.cs
MediaStudio.Module5.Tests/Program.cs                          ← runnable scenario
MediaStudio.App/Forms/ReviewPanel.cs                          ← the Review tab
```
