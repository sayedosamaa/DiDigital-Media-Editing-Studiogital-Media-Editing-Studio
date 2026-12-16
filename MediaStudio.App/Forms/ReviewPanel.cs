using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;
using MediaStudio.Module5.Review;
using MediaStudio.Module5.Services;

namespace MediaStudio.App.Forms;

/// <summary>
/// The "Review" tab (Module 5): submit for review, approve, reject and publish, with comments.
/// Every action goes through IReviewService, which checks the user's role; the review's state
/// then decides whether the move is allowed. Buttons stay enabled and refused actions show why.
/// </summary>
internal sealed class ReviewPanel : UserControl
{
    private readonly Project _project;
    private readonly IReviewService _service;

    private readonly Label _statusLabel = new() { AutoSize = true, Font = Ui.TitleFont, ForeColor = Ui.InfoText };
    private readonly Label _role = Ui.Hint("");
    private readonly TextBox _comment = new()
    {
        Multiline = true,
        Height = 60,
        ScrollBars = ScrollBars.Vertical,
        PlaceholderText = "Comment (needed when rejecting)"
    };

    private readonly ListView _history = Ui.Table(("When", 140), ("By", 90), ("Change", 170), ("Comment", 260));
    private readonly ListView _notifications = Ui.Table(("When", 140), ("Message", 360));
    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Success };

    public ReviewPanel(Project project, IReviewService service)
    {
        _project = project;
        _service = service;
        Dock = DockStyle.Fill;

        var submit = Ui.PrimaryButton("Submit for review");
        submit.Click += (_, _) => Act("Submitted for review", () => _service.Submit(_project, _comment.Text));

        var approve = Ui.PrimaryButton("Approve");
        approve.Click += (_, _) => Act("Approved", () => _service.Approve(_project, _comment.Text));

        var reject = Ui.DangerButton("Reject");
        reject.Click += (_, _) => Act("Rejected", () => _service.Reject(_project, _comment.Text));

        var publish = Ui.PrimaryButton("Publish");
        publish.Click += (_, _) => Act("Published", () => _service.Publish(_project, _comment.Text));

        _comment.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _history.Dock = DockStyle.Fill;
        _notifications.Dock = DockStyle.Fill;

        var left = Ui.Column(Ui.Section("History"), _history);
        left.Padding = new Padding(0, 0, 8, 0);
        var right = Ui.Column(Ui.Section("My notifications"), _notifications);
        right.Padding = Padding.Empty;

        var lists = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        lists.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        lists.Controls.Add(left, 0, 0);
        lists.Controls.Add(right, 1, 0);

        var column = Ui.Column(
            _statusLabel,
            Ui.Hint("Draft → In review → Approved / Rejected → Published. A rejected project can be submitted again."),
            _role,
            _comment,
            Ui.Row(submit, approve, reject, publish),
            lists,
            _status);
        column.Padding = new Padding(8);
        Controls.Add(column);

        RefreshView();
    }

    private void Act(string done, Action action)
    {
        if (Ui.Run(this, action))
        {
            _status.Text = done;
            _comment.Clear();
        }
        RefreshView();
    }

    private void RefreshView()
    {
        var review = _service.GetReview(_project);
        var user = SessionManager.Instance.CurrentUser!;

        _statusLabel.Text = $"Status: {review.Status.ToText()}";
        _role.Text = $"You are {Ui.RoleText(_project, user)} on this project. " +
                     "Editors submit, Reviewers approve or reject, Publishers publish, the Owner can do all.";

        _history.BeginUpdate();
        _history.Items.Clear();
        foreach (var entry in review.History.Reverse())
        {
            _history.Items.Add(new ListViewItem(new[]
            {
                entry.When.ToString("g"),
                entry.By.Name,
                entry.Change,
                entry.Comment
            }));
        }
        _history.EndUpdate();

        _notifications.BeginUpdate();
        _notifications.Items.Clear();
        foreach (var notification in _service.GetMyNotifications())
            _notifications.Items.Add(new ListViewItem(new[] { notification.When.ToString("g"), notification.Message }));
        _notifications.EndUpdate();
    }
}
