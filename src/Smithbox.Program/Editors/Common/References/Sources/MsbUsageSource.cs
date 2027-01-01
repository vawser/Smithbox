using SoulsFormats;
using StudioCore.Editors.MapEditor;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages in maps: every part, region and event field the map meta tags as this kind of reference (entity IDs and
/// entity group IDs, ParamRef, FmgRef, EsdRef Talk, EventFlagAlias, ParticleAlias, SoundAlias), and the parts that
/// place a model. Maps loaded in the Map Editor are read as they are there, with their unsaved edits; the rest are
/// read from the project's files, so a search of every map takes a while. An entity ID with a known map searches that
/// map only. A param row is matched by the value as stored (a param's fixed offset isn't applied).
/// </summary>
public sealed class MsbUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_WLD_Source_Maps");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        if (project.Handler.MapData?.PrimaryBank?.Maps == null || project.Handler.MapData.Meta == null ||
            MsbGameAdapter.For(project.Descriptor.ProjectType) == null)
            return false;

        return t.Kind is RefKind.Entity or RefKind.ParamRow or RefKind.Model or RefKind.Text or RefKind.EventFlag
            or RefKind.Fx or RefKind.Sound or RefKind.EsdTalk;
    }

    // A map piece reference names its map with the model (m10_00_00_00_001000 for the m001000 of m10_00_00_00), as the
    // Model Editor lists map pieces
    private const int MapIdLength = 12;

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var mapData = project.Handler.MapData;
        var adapter = MsbGameAdapter.For(project.Descriptor.ProjectType);
        var fs = mapData.PrimaryBank.TargetFS;
        var meta = mapData.Meta;
        var name = Name;

        // No map field can hold the row or text (no ParamRef or FmgRef names it): nothing to read
        if (t.Kind is RefKind.ParamRow or RefKind.Text && !meta._MsbMetas.Values.Any(m => m?.Fields?.Values.Any(f =>
                t.Kind == RefKind.ParamRow
                    ? f.ParamRef.Count > 0 && (!string.IsNullOrEmpty(f.SpecialHandling) ||
                                               f.ParamRef.Any(r => string.Equals(r.ParamName, t.Sub, StringComparison.OrdinalIgnoreCase)))
                    : f.FmgRef.Any(r => r.fmg == t.Sub)) == true))
            return null;

        // Which map, and which model name, a reference limits the search to
        string onlyMap = t.Kind == RefKind.Entity ? t.Sub : null;
        string modelName = t.Kind == RefKind.Model ? t.Sub : null;

        if (t.Kind == RefKind.Model && t.Extra == "MapPiece" && t.Sub is { Length: > MapIdLength + 1 } piece &&
            piece[MapIdLength] == '_' && piece.StartsWith('m'))
        {
            onlyMap = piece[..MapIdLength];
            modelName = $"m{piece[(MapIdLength + 1)..]}";
        }

        // The maps, with the objects of the loaded ones taken here, on the main thread
        var maps = new List<(FileDictionaryEntry File, List<MsbEntity> Entities)>();
        foreach (var (fileEntry, wrapper) in mapData.PrimaryBank.Maps.OrderBy(e => e.Key.Filename))
        {
            if (onlyMap != null && !string.Equals(fileEntry.Filename, onlyMap, StringComparison.OrdinalIgnoreCase))
                continue;

            var container = wrapper?.MapContainer;
            var entities = container is { LoadState: MapListType.Loaded } ? MsbQueryRunner.GetEntities(container) : null;
            maps.Add((fileEntry, entities));
        }

        return (token, found) =>
        {
            var matcher = new MsbQueryMatcher(project);

            foreach (var (fileEntry, entities) in maps)
            {
                token.ThrowIfCancellationRequested();

                try
                {
                    var mapId = fileEntry.Filename;
                    List<MsbQueryEntry> entries;

                    if (entities != null)
                    {
                        entries = matcher.GetEntries(mapId, entities);
                    }
                    else
                    {
                        var msb = MsbQueryRunner.ReadMsb(adapter, fs, fileEntry);
                        if (msb == null)
                            continue;
                        entries = matcher.GetEntries(mapId, msb);
                    }

                    Scan(mapId, entries, matcher, meta, t, modelName, name, found, token);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception e)
                {
                    // One map that can't be read doesn't stop the others
                    Smithbox.LogError(typeof(MsbUsageSource), LOC.Get("REF_WLD_Source_Failed", fileEntry.Filename), e);
                }
            }
        };
    }

    private static void Scan(string mapId, List<MsbQueryEntry> entries, MsbQueryMatcher matcher, MsbMeta meta, RefTarget t,
        string modelName, string sourceName, Action<RefUsage> found, CancellationToken token)
    {
        foreach (var entry in entries)
        {
            token.ThrowIfCancellationRequested();

            if (t.Kind == RefKind.Model)
            {
                if (entry.Object is IMsbPart part && !string.IsNullOrEmpty(part.ModelName) &&
                    string.Equals(part.ModelName, modelName, StringComparison.OrdinalIgnoreCase))
                {
                    found(Usage(sourceName, mapId, entry, "ModelName"));
                }

                continue;
            }

            foreach (var field in matcher.GetFields(entry.Object))
            {
                if (field.Property == null || field.Owner == null)
                    continue;

                if (!MapEntityRefs.TryLong(field.Value, out var value) || value != t.Id)
                    continue;

                var fieldMeta = meta.GetFieldMeta(field.Property.Name, field.Owner.GetType());
                if (Matches(fieldMeta, field.Property.Name, mapId, t))
                    found(Usage(sourceName, mapId, entry, field.Path));
            }
        }
    }

    private static bool Matches(MapEntityPropertyFieldMeta fieldMeta, string propertyName, string mapId, RefTarget t)
    {
        if (t.Kind == RefKind.Entity && propertyName == MapEntityRefs.EntityGroupField)
            return true;

        if (fieldMeta == null || fieldMeta.IsEmpty)
            return false;

        return t.Kind switch
        {
            RefKind.Entity => fieldMeta.EntityIdentifierProperty,
            RefKind.ParamRow => fieldMeta.ParamRef.Count > 0 && MapEntityRefs.ParamNames(fieldMeta, mapId)
                .Any(n => string.Equals(n, t.Sub, StringComparison.OrdinalIgnoreCase)),
            RefKind.Text => fieldMeta.FmgRef.Any(r => r.fmg == t.Sub),
            RefKind.EventFlag => fieldMeta.ShowEventFlagList,
            RefKind.Fx => fieldMeta.ShowParticleList,
            RefKind.Sound => fieldMeta.ShowSoundList,
            RefKind.EsdTalk => fieldMeta.EsdRef == EsdReferenceHelper.TalkRef,
            _ => false,
        };
    }

    private static RefUsage Usage(string sourceName, string mapId, MsbQueryEntry entry, string detail)
    {
        var map = mapId;
        var entityName = entry.Name;
        var category = entry.Category.ToString();

        return new RefUsage(sourceName, $"{mapId}  {entry.Name}  [{entry.TypeName}]", detail, () =>
        {
            RefNav.Send("map", "load", map);
            RefNav.Send("map", "select", map, entityName, category);
        });
    }
}
