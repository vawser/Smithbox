using Andre.Formats;
using SoulsFormats;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// A kind of entry the Contents tree can create: the class of the new entry, its category, and the entity it goes
/// under (null for MSB entries, which go under the map root). Label names the file when the category has several.
/// </summary>
public record CreateTarget(Type Type, MsbEntityType Category, Entity Parent, string Label);

/// <summary>
/// Creating blank entries of every category the Contents tree lists, other than navmeshes: the Create entries of
/// its group right-click menus
/// </summary>
public partial class CreateAction
{
    private static readonly Lazy<List<Type>> AcbAssetClasses = new(() => typeof(ACB.Asset).Assembly.GetTypes()
        .Where(t => t.IsSubclassOf(typeof(ACB.Asset)) && !t.IsAbstract)
        .OrderBy(t => t.Name)
        .ToList());

    /// <summary>
    /// What can be created in the map for the category, one target per class and per loaded file it can go in.
    /// Empty for a category the map has no file for (no AIP, MPW… loaded), and for navmeshes.
    /// </summary>
    public List<CreateTarget> GetCreateTargets(MapContainer map, MsbEntityType category)
    {
        var targets = new List<CreateTarget>();

        if (map == null)
            return targets;

        void Classes(List<(string, Type)> classes)
        {
            foreach (var (_, type) in classes)
                targets.Add(new CreateTarget(type, category, null, type.Name));
        }

        // One target per file parent; the label names the file only when there are several to pick from
        void InFiles(Type type, IEnumerable<Entity> parents)
        {
            var list = parents?.Where(p => p != null).ToList() ?? new List<Entity>();

            foreach (var parent in list)
            {
                var label = list.Count > 1 ? $"{type.Name} ({parent.WrappedObject})" : type.Name;
                targets.Add(new CreateTarget(type, category, parent, label));
            }
        }

        switch (category)
        {
            case MsbEntityType.Part:
                Classes(PartsClasses);
                break;

            case MsbEntityType.Region:
                Classes(RegionClasses);
                break;

            case MsbEntityType.Event:
                Classes(EventClasses);
                break;

            case MsbEntityType.Light:
                InFiles(typeof(BTL.Light), map.BTLParents);
                break;

            case MsbEntityType.AutoInvadePoint:
                InFiles(typeof(AIP.AutoInvadePointInstance), new[] { map.AutoInvadeParent });
                break;

            case MsbEntityType.MultiPlayerWall:
                InFiles(typeof(MPW.Panel), new[] { map.MultiPlayerWallParent });
                break;

            case MsbEntityType.FogVolume:
                InFiles(typeof(FVB.Volume), map.FogVolumeParents);
                break;

            case MsbEntityType.MapLimitArea:
                InFiles(typeof(MSLD.Area), new[] { map.MapLimitParent });
                break;

            case MsbEntityType.LightAtlas:
                InFiles(typeof(BTAB.Entry), map.LightAtlasParents);
                break;

            case MsbEntityType.LightProbeVolume:
                InFiles(typeof(BTPB.Group), map.LightProbeParents);
                break;

            case MsbEntityType.AssetConfiguration:
                foreach (var type in AcbAssetClasses.Value)
                {
                    InFiles(type, new[] { map.AssetConfigurationParent });
                }
                break;

            case MsbEntityType.PartPose:
                var poseType = Project.Descriptor.ProjectType switch
                {
                    ProjectType.DS2 or ProjectType.DS2S => typeof(MSB2.PartPose),
                    ProjectType.DS3 => typeof(MSB3.PartsPose),
                    _ => null
                };

                if (poseType != null)
                    targets.Add(new CreateTarget(poseType, category, map.RootObject, poseType.Name));
                break;

            // DS2's generators and events are rows of the map's params
            case MsbEntityType.DS2Generator:
                if (map.DS2GeneratorsLoaded)
                    targets.Add(new CreateTarget(typeof(MergedParamRow), category, map.MapOffsetNode ?? map.RootObject, "Generator"));
                break;

            case MsbEntityType.DS2GeneratorRegist:
                if (map.DS2GeneratorsLoaded)
                    targets.Add(new CreateTarget(typeof(Param.Row), category, map.RootObject, "Generator Regist"));
                break;

            case MsbEntityType.DS2Event:
                if (map.DS2GeneratorsLoaded)
                    targets.Add(new CreateTarget(typeof(Param.Row), category, map.RootObject, "Event"));
                break;

            case MsbEntityType.DS2EventLocation:
                if (map.DS2GeneratorsLoaded)
                    targets.Add(new CreateTarget(typeof(Param.Row), category, map.MapOffsetNode ?? map.RootObject, "Event Location"));
                break;
        }

        return targets;
    }

    /// <summary>
    /// The target for a new edge of an MSLD area
    /// </summary>
    public CreateTarget GetEdgeTarget(Entity area)
    {
        return area is MsbEntity { Type: MsbEntityType.MapLimitArea }
            ? new CreateTarget(typeof(MSLD.Edge), MsbEntityType.MapLimitEdge, area, "Edge")
            : null;
    }

    /// <summary>
    /// Creates a blank entry of the target, at the placement orb where it has a position, selected, as one undo step
    /// </summary>
    public MsbEntity Create(MapContainer map, CreateTarget target)
    {
        if (map == null || target == null)
            return null;

        MsbEntity created;

        switch (target.Category)
        {
            case MsbEntityType.Part:
            case MsbEntityType.Region:
            case MsbEntityType.Event:
                return CreateInMap(target.Type, map);

            case MsbEntityType.DS2Generator:
            case MsbEntityType.DS2GeneratorRegist:
            case MsbEntityType.DS2Event:
            case MsbEntityType.DS2EventLocation:
                created = CreateDS2Row(map, target);
                break;

            default:
                // Volumes, lights and part poses have names; the other files' entries are listed by index
                var named = target.Category is MsbEntityType.Light or MsbEntityType.FogVolume or MsbEntityType.PartPose;

                created = AddNewEntity(target.Type, target.Category, map, target.Parent, supportsName: named);
                break;
        }

        View.DelayPicking();

        return created;
    }

    // The param of the map each DS2 category is saved to, and the name a new row is given (as at load)
    private static (string Param, string Prefix) DS2ParamFor(MsbEntityType category) => category switch
    {
        MsbEntityType.DS2GeneratorRegist => ("generatorregistparam", "regist_"),
        MsbEntityType.DS2Event => ("eventparam", "event_"),
        MsbEntityType.DS2EventLocation => ("eventlocation", "eventloc_"),
        _ => ("generatorlocation", "generator_")
    };

    /// <summary>
    /// A new DS2 param row (a generator is a location row and a generator row of one ID), with every field zero and
    /// the next free ID among the map's objects of that category. The rows are written to the params on save.
    /// </summary>
    private MsbEntity CreateDS2Row(MapContainer map, CreateTarget target)
    {
        var bank = Project.Handler.ParamData.PrimaryBank.Params;
        var (paramName, prefix) = DS2ParamFor(target.Category);

        if (!bank.TryGetValue($"{paramName}_{map.Name}", out var param))
        {
            Smithbox.LogError<CreateAction>($"The map's {paramName} param isn't loaded.");
            return null;
        }

        var used = map.Objects
            .OfType<MsbEntity>()
            .Where(e => e.Type == target.Category)
            .Select(e => e.WrappedObject switch
            {
                Param.Row r => r.ID,
                MergedParamRow m => m.ID,
                _ => 0
            })
            .ToList();

        var id = used.Count > 0 ? used.Max() + 1 : 0;
        var name = prefix + id;

        object wrapped;
        Param.Row placed;

        if (target.Category == MsbEntityType.DS2Generator)
        {
            if (!bank.TryGetValue($"generatorparam_{map.Name}", out var genParam))
            {
                Smithbox.LogError<CreateAction>("The map's generatorparam param isn't loaded.");
                return null;
            }

            placed = new Param.Row(id, name, param);

            var merged = new MergedParamRow("GENERATOR_MERGED_PARAM");
            merged.AddRow("generator-loc", placed);
            merged.AddRow("generator", new Param.Row(id, name, genParam));

            wrapped = merged;
        }
        else
        {
            placed = new Param.Row(id, name, param);
            wrapped = placed;
        }

        // Locations are placed at the orb, in the space of the map offset node they go under
        if (target.Category is MsbEntityType.DS2Generator or MsbEntityType.DS2EventLocation)
        {
            var local = GetLocalOrbPosition(target.Parent);

            if (local != null)
            {
                placed.GetCellHandleOrThrow("PositionX").SetValue(local.Value.X);
                placed.GetCellHandleOrThrow("PositionY").SetValue(local.Value.Y);
                placed.GetCellHandleOrThrow("PositionZ").SetValue(local.Value.Z);
            }

            // A zero-size event box can't be seen or picked
            if (target.Category == MsbEntityType.DS2EventLocation)
            {
                foreach (var axis in new[] { "ScaleX", "ScaleY", "ScaleZ" })
                {
                    if (placed.Columns.Any(c => c.Def.InternalName == axis))
                        placed.GetCellHandleOrThrow(axis).SetValue(1.0f);
                }
            }
        }

        MsbEntity obj = new(View.Universe, map, wrapped, target.Category);

        EntAddAction act = new(View, map, new List<MsbEntity> { obj }, target.Parent ?? map.RootObject);
        View.ViewportActionManager.ExecuteAction(act);

        return obj;
    }
}
