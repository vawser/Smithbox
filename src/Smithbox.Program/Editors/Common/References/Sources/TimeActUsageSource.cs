using SoulsFormats;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.TimeActEditor;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages in time acts: every event parameter the TAE meta tags as this kind of reference. A ParamRef parameter holds a
/// row of the params it names, a Particles alias an FX, a Sounds alias a sound. Reads every time act of the project
/// (the open sources as they are in the editor, with their unsaved edits; the rest from the files), so it takes a
/// while in the larger games. BehaviorRef judge IDs aren't searched: which BehaviorParam row one picks depends on the
/// character's variation, which is only known on the main thread.
/// </summary>
public sealed class TimeActUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_WLD_Source_TimeActs");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        if (project.Handler.TimeActData?.PrimaryBank == null)
            return false;

        return t.Kind is RefKind.ParamRow or RefKind.Fx or RefKind.Sound;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        // The sources, their open time acts and templates are taken here, on the main thread
        var sources = new TimeActQueryRunner(null, project).GetGlobalSources();
        var data = project.Handler.TimeActData;
        var name = Name;

        // No parameter of any def can hold it (a param no ParamRef names): nothing to read
        if (!data.AnyFieldMeta(meta => Matches(meta, t)))
            return null;

        return (token, found) =>
        {
            foreach (var item in sources)
            {
                token.ThrowIfCancellationRequested();

                try
                {
                    Scan(item, data, t, name, found, token);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception e)
                {
                    // One source that can't be read doesn't stop the others
                    Smithbox.LogError(typeof(TimeActUsageSource), LOC.Get("REF_WLD_Source_Failed", item.Source.Name), e);
                }
            }
        };
    }

    private static void Scan(TimeActQuerySource item, TimeActData data, RefTarget t, string sourceName, Action<RefUsage> found,
        CancellationToken token)
    {
        var source = item.Source;
        var entries = item.Entries ?? source.ReadTimeActs();
        var categorySize = source.AnimationCategorySize;

        // The jump finds a character's or asset's source by name, so it isn't offered for a behbnd one
        var canGo = item.ListType is TimeActSourceListType.Character or TimeActSourceListType.Asset;

        foreach (var entry in entries)
        {
            token.ThrowIfCancellationRequested();

            entry.Load();
            if (entry.TimeAct == null)
                continue;

            foreach (var animation in entry.TimeAct.Animations.ToArray())
            {
                var fullId = entry.GetFullAnimationID(animation, categorySize);

                foreach (var ev in animation.Events.ToArray())
                {
                    var readable = entry.GetReadableEvent(ev, item.Template);
                    if (readable?.Parameters == null)
                        continue;

                    foreach (var parameter in readable.Parameters.Template.Values)
                    {
                        if (data.GetFieldMeta(readable, parameter.Name) is not { } meta || !Matches(meta, t))
                            continue;

                        if (!TimeActEventRefs.TryLong(readable.Parameters[parameter.Name], out var value) || value != t.Id)
                            continue;

                        var eventName = TimeActQueryMatcher.GetEventName(ev, item.Template);
                        var location = $"{source.Name}  {source.FormatAnimationName(fullId)}";
                        var sourceKey = source.Name;
                        var animationId = fullId;

                        found(new RefUsage(sourceName, location, $"{eventName}.{parameter.Name}",
                            canGo ? () => RefNav.Send("tae", "select", sourceKey, RefNav.N(animationId)) : null));
                    }
                }
            }
        }
    }

    private static bool Matches(TimeActField meta, RefTarget t) => t.Kind switch
    {
        RefKind.ParamRow => !string.IsNullOrEmpty(meta.ParamRef) &&
                            meta.ParamRef.Split(',', StringSplitOptions.TrimEntries).Contains(t.Sub),
        RefKind.Fx => meta.Alias == nameof(ProjectAliasType.Particles),
        RefKind.Sound => meta.Alias == nameof(ProjectAliasType.Sounds),
        _ => false,
    };
}
