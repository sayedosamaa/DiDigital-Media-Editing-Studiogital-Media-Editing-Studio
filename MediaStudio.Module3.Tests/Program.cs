using MediaStudio.Core;
using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module1.Projects;
using MediaStudio.Module2.Importers;
using MediaStudio.Module2.Services;
using MediaStudio.Module3.Composite;
using MediaStudio.Module3.Flyweight;
using MediaStudio.Module3.Iterators;
using MediaStudio.Module3.Services;

// Module 3 runnable scenario: Composite, Iterator, Flyweight and the TimelineService.

int failures = 0;

void Check(bool ok, string what)
{
    Console.WriteLine($"{(ok ? "[OK]  " : "[FAIL]")} {what}");
    if (!ok) failures++;
}

void Throws<T>(Action action, string what) where T : Exception
{
    try { action(); Check(false, what + " (no error)"); }
    catch (T ex) { Check(true, $"{what} -> \"{ex.Message}\""); }
}

List<string> Names(ITimelineItem root, bool enabledOnly = false)
{
    var names = new List<string>();
    ITimelineIterator it = new TimelineClipIterator(root, enabledOnly);
    while (it.HasNext()) names.Add(it.Next().Name);
    return names;
}

TimeSpan S(double seconds) => TimeSpan.FromSeconds(seconds);

// ================================================================== Composite
Console.WriteLine("=== Composite: scene -> tracks -> layers -> clips ===");

var scene = new Scene("Main Scene");
var video = new Track("Video");
var main = new Layer("Main");
var audio = new Track("Audio");
var music = new Layer("Music");
scene.Add(video); video.Add(main);
scene.Add(audio); audio.Add(music);

var intro = new Clip("Intro", S(10));
var logo = new Clip("Logo", S(4));
var song = new Clip("Song", S(20));
main.Add(intro);
main.Add(logo);
music.Add(song);
logo.MoveTo(S(10));

Console.Write(scene.Describe());
Check(scene.ClipCount == 3, "ClipCount adds up through the whole tree (3)");
Check(scene.End == S(20), $"Scene ends at the latest clip: {TimelineFormat.Time(scene.End)}");

intro.Trim(S(2), S(1));
Check(intro.Length == S(7) && intro.End == S(7), "Trim 2s/1s leaves 7s of a 10s clip");
Throws<InvalidOperationException>(() => intro.Trim(S(6), S(4)), "Trimming away the whole clip is refused");
Throws<ArgumentOutOfRangeException>(() => logo.MoveTo(S(-1)), "Moving before 0s is refused");

music.IsEnabled = false;
Check(scene.End == S(14), $"Disabling the Music layer ignores its clips: ends {TimelineFormat.Time(scene.End)}");
Check(scene.Describe().Contains("(disabled)"), "The tree shows the disabled layer");
music.IsEnabled = true;

main.Move(logo, 0);
Check(main.Children[0] == logo, "Reorder: Logo moved before Intro");
scene.Move(audio, 0);
Check(scene.Children[0] == audio, "Reorder: Audio track moved above Video");
scene.Move(audio, 1);

Throws<InvalidOperationException>(() => video.Add(new Clip("Loose")), "A track cannot hold a clip directly");
Throws<InvalidOperationException>(() => main.Add(new Track("Wrong")), "A layer cannot hold a track");
var nested = new Scene("B-roll");
scene.Add(nested);
Check(scene.Children.Contains(nested), "Scenes can be nested");
Check(scene.FindParentOf(song) == music, "FindParentOf finds a clip's layer anywhere in the tree");

// ================================================================== Iterator
Console.WriteLine();
Console.WriteLine("=== Iterator ===");
Check(string.Join(",", Names(scene)) == "Logo,Intro,Song", $"Visits clips in tree order: {string.Join(", ", Names(scene))}");
video.IsEnabled = false;
Check(string.Join(",", Names(scene, enabledOnly: true)) == "Song", "enabledOnly skips the disabled Video track");
video.IsEnabled = true;
var done = new TimelineClipIterator(new Layer("Empty"));
Check(!done.HasNext(), "An empty layer has no clips");
Throws<InvalidOperationException>(() => done.Next(), "Next() past the end is refused");

// ================================================================== Flyweight
Console.WriteLine();
Console.WriteLine("=== Flyweight ===");
var styles = new ClipStyleFactory();
Check(ReferenceEquals(styles.GetStyle("MP4", "1920x1080"), styles.GetStyle("MP4", "1920x1080")),
      "Same format + resolution share one ClipStyle object");
Check(!ReferenceEquals(styles.GetStyle("MP4", "1920x1080"), styles.GetStyle("MOV", "3840x2160")),
      "A different format gets its own ClipStyle");

// ================================================================== TimelineService
Console.WriteLine();
Console.WriteLine("=== TimelineService: one timeline per project, with permissions ===");

var mona = new User { Name = "Mona", Email = "mona@studio.test" };
var sara = new User { Name = "Sara", Email = "sara@studio.test" };
var karim = new User { Name = "Karim", Email = "karim@studio.test" };

var promo = new ProjectBuilder()
    .WithName("Summer Promo")
    .OwnedBy(mona)
    .WithSettings(ProjectSettings.Vertical1080)
    .AddMember(sara, ProjectRole.Reviewer)
    .Build();
var podcast = new ProjectBuilder()
    .WithName("Podcast")
    .OwnedBy(mona)
    .WithSettings(ProjectSettings.AudioOnly)
    .Build();

ITimelineService timelines = new TimelineService();
IAssetService assets = new AssetService(new ImporterFactory());

SessionManager.Instance.Login(mona);
var promoTimeline = timelines.GetTimeline(promo);
Check(ReferenceEquals(promoTimeline, timelines.GetTimeline(promo)), "The same timeline comes back every time (kept per project)");
Check(string.Join(",", promoTimeline.Children.Select(t => t.Name)) == "Video,Audio", "A video project starts with Video and Audio tracks");
Check(string.Join(",", timelines.GetTimeline(podcast).Children.Select(t => t.Name)) == "Audio", "An audio-only project starts with an Audio track only");
Check(!ReferenceEquals(promoTimeline, timelines.GetTimeline(podcast)), "Each project has its own timeline");

// Real files imported through Module 2 (a text file stays 5s on screen).
var folder = Path.Combine(Path.GetTempPath(), "module3-tests");
Directory.CreateDirectory(folder);
var titleFile = Path.Combine(folder, "title.txt");
var creditsFile = Path.Combine(folder, "credits.txt");
File.WriteAllText(titleFile, "Summer Promo\nBig sale");
File.WriteAllText(creditsFile, "Made with Media Studio");

var titleAsset = assets.ImportAsset(promo, titleFile);
var creditsAsset = assets.ImportAsset(promo, creditsFile);

var title = timelines.AddClip(promo, titleAsset);
var credits = timelines.AddClip(promo, creditsAsset);
Check(title.Start == S(0) && credits.Start == S(5), "A new clip goes right after the last one (0s, then 5s)");
Check(timelines.DurationOf(promo) == S(10), $"Timeline length: {TimelineFormat.Time(timelines.DurationOf(promo))}");

timelines.MoveClip(promo, credits, S(8));
timelines.TrimClip(promo, title, S(1), S(0));
Check(credits.Start == S(8) && title.Length == S(4), "Owner can move and trim clips");
Check(timelines.DurationOf(promo) == S(13), "Length follows the move (ends at 13s)");

var mainLayer = (Layer)promoTimeline.Children[0].Children[0];
timelines.Reorder(promo, credits, -1);
Check(mainLayer.Children[0] == credits, "Owner can reorder clips");
timelines.SetEnabled(promo, mainLayer, false);
Check(timelines.DurationOf(promo) == TimeSpan.Zero, "Disabling the only layer with clips makes the length 0");
timelines.SetEnabled(promo, mainLayer, true);

Throws<InvalidOperationException>(() => timelines.AddClip(podcast, titleAsset), "An asset from another project is refused");

SessionManager.Instance.Login(sara);
Check(timelines.GetTimeline(promo).ClipCount == 2, "Sara (Reviewer) can view the timeline");
Check(!timelines.CanEdit(promo), "Sara cannot edit");
Throws<PermissionDeniedException>(() => timelines.MoveClip(promo, title, S(3)), "Sara cannot move clips");
Throws<PermissionDeniedException>(() => timelines.RemoveClip(promo, title), "Sara cannot remove clips");
Throws<PermissionDeniedException>(() => timelines.SetEnabled(promo, mainLayer, false), "Sara cannot disable layers");

SessionManager.Instance.Login(karim);
Throws<PermissionDeniedException>(() => timelines.GetTimeline(promo), "Karim (not a member) cannot see a Private project's timeline");

SessionManager.Instance.Login(mona);
assets.RemoveAsset(promo, creditsAsset.Id);
Check(timelines.GetTimeline(promo).ClipCount == 1, "Removing an asset also removes its clips from the timeline");
timelines.RemoveClip(promo, title);
Check(timelines.GetTimeline(promo).ClipCount == 0, "Owner can remove clips");

SessionManager.Instance.Logout();
Directory.Delete(folder, recursive: true);

Console.WriteLine();
Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
return failures;
