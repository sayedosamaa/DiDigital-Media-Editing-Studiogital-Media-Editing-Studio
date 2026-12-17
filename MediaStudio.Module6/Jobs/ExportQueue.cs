using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Concurrent;
using MediaStudio.Module6.Rendering;

namespace MediaStudio.Module6.Jobs;

/// <summary>
/// Runs export jobs one after another on a background thread, so the screen
/// never freezes. Jobs can be cancelled (waiting or running) and retried.
/// </summary>
public class ExportQueue : IDisposable
{
    private readonly IExportRenderer _renderer;
    private readonly BlockingCollection<ExportJob> _pending = new();
    private readonly List<ExportJob> _jobs = new();
    private readonly Dictionary<Guid, CancellationTokenSource> _running = new();
    private readonly object _lock = new();
    private readonly Thread _worker;
    private int _unfinished;

    public ExportQueue(IExportRenderer renderer)
    {
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));

        _worker = new Thread(Work) { IsBackground = true, Name = "export-worker" };
        _worker.Start();
    }

    /// <summary>Every job ever queued, oldest first (a copy, safe to loop over).</summary>
    public IReadOnlyList<ExportJob> Jobs
    {
        get
        {
            lock (_lock)
            {
                return _jobs.ToList();
            }
        }
    }

    public void Enqueue(ExportJob job)
    {
        ArgumentNullException.ThrowIfNull(job);

        if (job.Status != ExportJobStatus.Queued)
            throw new InvalidOperationException(
                $"Only a queued job can be added, not {job.Status}");

        lock (_lock)
        {
            if (_jobs.Contains(job))
                throw new InvalidOperationException("That job is already in the queue");

            _jobs.Add(job);
            _unfinished++;
        }

        _pending.Add(job);
    }

    /// <summary>Cancels a waiting job at once, or stops a running one.</summary>
    public void Cancel(ExportJob job)
    {
        CancellationTokenSource? cts;
        lock (_lock)
        {
            _running.TryGetValue(job.Id, out cts);
        }

        if (cts is null)
        {
            // Waiting (or finished): the job itself refuses if it cannot be cancelled.
            job.Cancel();
            return;
        }

        try
        {
            cts.Cancel();   // the worker stops the render and marks the job Cancelled
        }
        catch (ObjectDisposedException)
        {
            // The job just finished.
        }
    }

    /// <summary>Puts a failed or cancelled job back at the end of the queue.</summary>
    public void Retry(ExportJob job)
    {
        lock (_lock)
        {
            if (!_jobs.Contains(job))
                throw new InvalidOperationException("That job was never queued");
        }

        job.Requeue();   // refused unless the job is failed or cancelled

        lock (_lock)
        {
            _unfinished++;
        }

        _pending.Add(job);
    }

    /// <summary>Blocks until every queued job has finished (for demos and tests).</summary>
    public void WaitForAll()
    {
        lock (_lock)
        {
            while (_unfinished > 0)
                Monitor.Wait(_lock);
        }
    }

    // ----- The worker -----

    private void Work()
    {
        foreach (var job in _pending.GetConsumingEnumerable())
        {
            if (job.Status == ExportJobStatus.Queued)
                Run(job);   // otherwise it was cancelled while waiting

            lock (_lock)
            {
                _unfinished--;
                Monitor.PulseAll(_lock);
            }
        }
    }

    private void Run(ExportJob job)
    {
        using var cts = new CancellationTokenSource();

        lock (_lock)
        {
            _running[job.Id] = cts;
        }

        try
        {
            job.Start();
            var summary = _renderer.Render(job, cts.Token);
            job.Complete(summary);
        }
        catch (OperationCanceledException)
        {
            FinishIfRunning(() => job.Cancel(), job);
        }
        catch (Exception ex)
        {
            FinishIfRunning(() => job.Fail(ex.Message), job);
        }
        finally
        {
            lock (_lock)
            {
                _running.Remove(job.Id);
            }
        }
    }

    private static void FinishIfRunning(Action finish, ExportJob job)
    {
        if (job.Status != ExportJobStatus.Running)
            return;

        try
        {
            finish();
        }
        catch (InvalidOperationException)
        {
            // Someone else already finished the job.
        }
    }

    public void Dispose()
    {
        _pending.CompleteAdding();

        lock (_lock)
        {
            foreach (var cts in _running.Values)
            {
                try
                {
                    cts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                }
            }
        }

        if (_worker.Join(2000))
            _pending.Dispose();
    }
}