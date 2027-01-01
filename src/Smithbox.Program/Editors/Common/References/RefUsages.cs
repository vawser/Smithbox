using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Editors.Common;

/// <summary>
/// One place a reference is used: which system (Params, EMEVD, ESD, Time Act, Maps, Lua...), where in it, what holds
/// the value, and how to go there.
/// </summary>
public sealed record RefUsage(string Source, string Location, string Detail, Action Go);

/// <summary>
/// A system that can say where references are used. Found by reflection: any non-abstract class implementing this
/// with a parameterless constructor is a source, so a new one needs no registration.
/// </summary>
public interface IRefUsageSource
{
    /// <summary>The system's name, shown beside its results ("EMEVD", "Params"...)</summary>
    string Name { get; }

    /// <summary>Whether this source can have usages of this kind of reference, for this project (its data exists)</summary>
    bool Handles(ProjectEntry project, RefTarget target);

    /// <summary>
    /// Called on the main thread: take what the scan needs from the editors' data (lists of files, open sources,
    /// metadata), then return the scan, which runs on a worker thread and reports each usage it finds. Work that is
    /// only safe on the main thread (reading params) may be done here, reporting straight away and returning null.
    /// </summary>
    Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget target, Action<RefUsage> report);
}

/// <summary>
/// "Find usages" for any reference: every <see cref="IRefUsageSource"/> that handles it scans at once (each on its
/// own worker), and the results show in the Usages window (<see cref="RefUsagesWindow"/>).
/// </summary>
public static class RefUsages
{
    private static List<IRefUsageSource> _sources;

    /// <summary>Every usage source in the program</summary>
    public static IReadOnlyList<IRefUsageSource> Sources
    {
        get
        {
            if (_sources == null)
            {
                var list = new List<IRefUsageSource>();
                foreach (var type in typeof(IRefUsageSource).Assembly.GetTypes())
                {
                    if (type.IsAbstract || type.IsInterface || !typeof(IRefUsageSource).IsAssignableFrom(type)
                        || type.GetConstructor(Type.EmptyTypes) == null)
                        continue;

                    try
                    {
                        list.Add((IRefUsageSource)Activator.CreateInstance(type));
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(typeof(RefUsages), LOC.Get("REF_Usages_Source_Failed", type.Name), e);
                    }
                }
                _sources = list.OrderBy(s => s.Name).ToList();
            }
            return _sources;
        }
    }

    /// <summary>The search shown in the Usages window (the last one started), or null</summary>
    public static RefUsageSearch Current { get; private set; }

    /// <summary>Whether any source can look for this reference's usages</summary>
    public static bool CanFind(ProjectEntry project, RefTarget t)
    {
        if (project?.Handler == null || t.IsEmptyValue)
            return false;

        return Sources.Any(s => SafeHandles(s, project, t));
    }

    /// <summary>Starts a search for a reference's usages (stopping the one before) and shows the Usages window</summary>
    public static void Find(ProjectEntry project, RefTarget t)
    {
        Current?.Cancel();
        Current = new RefUsageSearch(project, t);
        Current.Start(Sources.Where(s => SafeHandles(s, project, t)).ToList());
        RefUsagesWindow.Show();
    }

    /// <summary>Stops and forgets the current search</summary>
    public static void Clear()
    {
        Current?.Cancel();
        Current = null;
    }

    private static bool SafeHandles(IRefUsageSource s, ProjectEntry project, RefTarget t)
    {
        try
        {
            return s.Handles(project, t);
        }
        catch
        {
            return false;
        }
    }
}

/// <summary>One "find usages" run: the reference, each source's state, and the usages found so far</summary>
public sealed class RefUsageSearch
{
    public enum SourceState { Scanning, Done, Failed, Cancelled }

    public sealed class SourceStatus
    {
        public string Name;
        public volatile SourceState State;
        public int Count;
        public string Error;
    }

    public ProjectEntry Project { get; }
    public RefTarget Target { get; }
    public DateTime Started { get; } = DateTime.Now;

    /// <summary>Usages found, in the order they came (read on the main thread through <see cref="Drain"/>)</summary>
    public List<RefUsage> Results { get; } = new();

    public List<SourceStatus> Statuses { get; } = new();

    private readonly ConcurrentQueue<RefUsage> Incoming = new();
    private readonly CancellationTokenSource Cts = new();

    public RefUsageSearch(ProjectEntry project, RefTarget target)
    {
        Project = project;
        Target = target;
    }

    public bool IsRunning => Statuses.Any(s => s.State == SourceState.Scanning);

    public void Cancel() => Cts.Cancel();

    internal void Start(List<IRefUsageSource> sources)
    {
        foreach (var source in sources)
        {
            var status = new SourceStatus { Name = source.Name, State = SourceState.Scanning };
            Statuses.Add(status);

            void Report(RefUsage u)
            {
                if (u == null || Cts.IsCancellationRequested)
                    return;
                Interlocked.Increment(ref status.Count);
                Incoming.Enqueue(u);
            }

            Action<CancellationToken, Action<RefUsage>> scan;
            try
            {
                scan = source.Prepare(Project, Target, Report);
            }
            catch (Exception e)
            {
                Fail(status, e);
                continue;
            }

            if (scan == null)
            {
                status.State = SourceState.Done;
                continue;
            }

            var token = Cts.Token;
            Task.Run(() =>
            {
                try
                {
                    scan(token, Report);
                    status.State = token.IsCancellationRequested ? SourceState.Cancelled : SourceState.Done;
                }
                catch (OperationCanceledException)
                {
                    status.State = SourceState.Cancelled;
                }
                catch (Exception e)
                {
                    Fail(status, e);
                }
            });
        }
    }

    private void Fail(SourceStatus status, Exception e)
    {
        status.Error = e.Message;
        status.State = SourceState.Failed;
        Smithbox.LogError(this, LOC.Get("REF_Usages_Scan_Failed", status.Name, Target.Label), e);
    }

    /// <summary>Moves the usages the workers found into <see cref="Results"/> (main thread)</summary>
    public void Drain()
    {
        while (Incoming.TryDequeue(out var u))
            Results.Add(u);
    }
}
