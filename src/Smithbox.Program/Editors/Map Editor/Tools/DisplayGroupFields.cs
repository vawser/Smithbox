using StudioCore.Editors.Common;
using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// Which version of the groups the viewport tests.
/// </summary>
public enum DisplayGroupLoaderMode
{
    /// <summary>The groups exactly as stored in the MSB.</summary>
    Stored,

    /// <summary>The loader with its state byte at 0 (the value GameMan starts with): alternate groups merged in.</summary>
    Merged,

    /// <summary>The loader with its state byte at 1: alternate display groups replace the display groups.</summary>
    Replaced,

    /// <summary>The loader with its state byte at 0xFF: no alternate groups.</summary>
    NoAlternate
}

/// <summary>
/// Which pair of group arrays the Display Groups list's edit columns work on.
/// </summary>
public enum DisplayGroupEditSet
{
    Main,
    Alternate,
    AlternateMask,

    /// <summary>
    /// ER layout: the DrawGroups field of a map object whose own groups are in DisplayGroups. Never decides what is
    /// drawn: a character standing on the object stays active (not drawn) where these groups are shown (§3.4).
    /// </summary>
    StandingDraw,

    Backread,
    Navmesh,

    /// <summary>
    /// ER ConnectCollision: the target map's groups shown from it (DisplayGroupStruct: Condition bit and DispGroups)
    /// </summary>
    ConnectTarget
}

/// <summary>
/// Reads group fields from MSB parts by name, through at most one nested struct, with the lookups cached per type.
/// </summary>
public static class DisplayGroupFields
{
    private static readonly ConcurrentDictionary<(Type, string), Func<object, object>> Getters = new();

    public static object Get(object part, string name)
    {
        if (part == null)
            return null;

        var getter = Getters.GetOrAdd((part.GetType(), name), key => Build(key.Item1, key.Item2));
        return getter?.Invoke(part);
    }

    public static uint[] GetArray(object part, string name)
    {
        return Get(part, name) as uint[];
    }

    public static bool Has(object part, string name)
    {
        return part != null && Getters.GetOrAdd((part.GetType(), name), key => Build(key.Item1, key.Item2)) != null;
    }

    private static Func<object, object> Build(Type type, string name)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;

        var direct = type.GetProperty(name, flags);
        if (direct != null)
            return o => direct.GetValue(o);

        foreach (var outer in type.GetProperties(flags))
        {
            var pt = outer.PropertyType;
            if (outer.GetIndexParameters().Length > 0 || !pt.IsClass || pt == typeof(string) || pt.IsArray || !pt.IsNested)
                continue;

            var inner = pt.GetProperty(name, flags);
            if (inner != null)
            {
                return o =>
                {
                    var s = outer.GetValue(o);
                    return s == null ? null : inner.GetValue(s);
                };
            }
        }

        return null;
    }

    /// <summary>
    /// Whether a part keeps its groups (the groups it is drawn with) in its DisplayGroups array: a part with ER's
    /// six-array layout (ER, NR, DB_NT, DB) other than a connect collision. Traced in eldenring.exe
    /// (`Claude/Documentation/Draw Groups (ER) Analysis.md` §3.4): map pieces, assets, collisions and characters are
    /// all drawn by a DisplayGroups array; DrawGroups only keeps characters active while they aren't drawn.
    /// </summary>
    public static bool GroupsInDisplayArray(object part)
    {
        return part != null && part.GetType().Name != "ConnectCollision" && Has(part, "AltDisplayGroups");
    }

    /// <summary>Whether a part is a connect collision (any MSB format)</summary>
    public static bool IsConnectCollision(object part)
    {
        return part?.GetType().Name == "ConnectCollision";
    }

    /// <summary>
    /// The groups a connect collision ORs into the mask of the map(s) it names, while the player stands on its
    /// collision: ER's DisplayGroupStruct (Condition bit + DispGroups), otherwise its own DispGroups field (DS1R, DS3:
    /// `Draw Groups (DS1R, DS3) Analysis` §4.3, §4.9). Null when it has neither.
    /// </summary>
    public static uint[] ConnectGroups(object part)
    {
        if (!IsConnectCollision(part))
            return null;

        if (Has(part, "DisplayGroupStruct"))
            return StructGroups(part);

        return IsLegacyLayout(part) ? FieldArray(part, true) : null;
    }

    /// <summary>A connect collision's MapID as bytes (some formats store sbytes), or null</summary>
    public static byte[] ConnectMapId(object part)
    {
        return Get(part, "MapID") switch
        {
            byte[] b => b,
            sbyte[] s => Array.ConvertAll(s, v => unchecked((byte)v)),
            _ => null
        };
    }

    /// <summary>
    /// Whether a connect's MapID bytes of 255 (-1) match any map number, as in DS1R and DS3 (`12_00_*_*` names both
    /// m12_00_00_00 and m12_00_00_01). ER reads them as 0 (<see cref="ConnectCollisions.TargetName" />); its
    /// connects carry a DisplayGroupStruct, so the layout tells them apart.
    /// </summary>
    public static bool ConnectUsesWildcards(object part)
    {
        return IsConnectCollision(part) && !Has(part, "DisplayGroupStruct");
    }

    /// <summary>
    /// Whether the part has the layout DS1R and DS3 use: DrawGroups and DispGroups fields, without ER's alternate
    /// arrays or a DisplayGroupStruct (MSB1 / MSBD / MSB3 / MSBB; DS2's MSB2 is left out by <see cref="IsMsb2Layout"/>).
    /// </summary>
    public static bool IsLegacyLayout(object part)
    {
        return part != null && Has(part, "DrawGroups") && Has(part, "DispGroups")
            && !Has(part, "AltDisplayGroups") && !Has(part, "DisplayGroupStruct") && !IsMsb2Layout(part);
    }

    /// <summary>DS2's layout: NvmGroups on every part (MSB2), whose rules weren't traced</summary>
    private static bool IsMsb2Layout(object part)
    {
        var prop = part.GetType().GetProperty("NvmGroups", BindingFlags.Public | BindingFlags.Instance);
        return prop != null && prop.DeclaringType?.Name == "Part";
    }

    /// <summary>
    /// Whether a collision or navmesh carries NvmGroups that DS1R's back mask reads (MSB1 / MSBD: declared on those
    /// part types, not on every part as in DS2).
    /// </summary>
    public static bool HasBackMaskNvmGroups(object part)
    {
        if (part == null || IsMsb2Layout(part))
            return false;

        return part.GetType().GetProperty("NvmGroups", BindingFlags.Public | BindingFlags.Instance) != null;
    }

    /// <summary>
    /// Hit filters whose collisions keep zero groups (DS1R 9, 11–16, 18–23; DS3 9, 11–16, 18–25; DS1R has no 24 or 25:
    /// `Draw Groups (DS1R, DS3) Analysis` §4.1, §4.7, §8).
    /// </summary>
    private const ulong ZeroGroupHitFilters = 0x3FDFA00UL;

    /// <summary>
    /// A legacy-layout collision's group array as the game loads it: zero becomes group 0, except for the hit filters
    /// in <see cref="ZeroGroupHitFilters"/>. Returns the array itself when the rule doesn't change it.
    /// </summary>
    public static uint[] CollisionZeroRule(object part, uint[] groups)
    {
        if (groups == null || !EntityHelper.IsPartCollision(part) || !IsLegacyLayout(part)
            || !Array.TrueForAll(groups, w => w == 0))
            return groups;

        if (Get(part, "HitFilterID") is byte hf && hf < 64 && ((ZeroGroupHitFilters >> hf) & 1) != 0)
            return groups;

        var result = new uint[groups.Length];
        if (result.Length > 0)
            result[0] = 1;
        return result;
    }

    /// <summary>
    /// The part types whose alternate groups the ER loader merges or swaps in (bit set 0x2023, §3.1). The others
    /// (characters, dummies, connect collisions) keep their stored arrays.
    /// </summary>
    public static bool IsLoaderType(object part)
    {
        return part?.GetType().Name is "MapPiece" or "Collision" or "Asset";
    }

    /// <summary>
    /// A part's stored group arrays by role: the groups it is drawn with, and (on collisions) the groups shown while
    /// the player stands on it. In ER's layout (<see cref="GroupsInDisplayArray"/>) these are DisplayGroups and, for a
    /// collision, its own group in DisplayGroupStruct (<see cref="StructGroups"/>).
    /// </summary>
    public static (uint[] draw, uint[] display) GroupArrays(object part, bool isCollision)
    {
        // DisplayGroups before DispGroups: in SDT/ER/NR "DispGroups" also names an unrelated nested struct's array
        var display = GetArray(part, "DisplayGroups") ?? GetArray(part, "DispGroups");

        if (GroupsInDisplayArray(part))
            return (display, isCollision ? StructGroups(part) : null);

        return (GetArray(part, "DrawGroups"), display);
    }

    /// <summary>
    /// A stored group field by its MSB name (DrawGroups, or DisplayGroups / DispGroups), whatever role it has.
    /// </summary>
    public static uint[] FieldArray(object part, bool display)
    {
        return display ? GetArray(part, "DisplayGroups") ?? GetArray(part, "DispGroups") : GetArray(part, "DrawGroups");
    }

    // One array per DisplayGroupStruct, so edits and the renderer share it; and the struct behind each array
    private static readonly ConditionalWeakTable<object, uint[]> StructArrays = new();
    private static readonly ConditionalWeakTable<uint[], object> StructOfArray = new();

    /// <summary>
    /// The groups of a part's DisplayGroupStruct as one array: the Condition bit (none when negative) OR DispGroups,
    /// as the game reads it (0x140CF58F0). On a collision these are its own group, the mask shown while the player
    /// stands on it; on a connect collision, the groups shown in its target map. Null when the part has none.
    /// The array is the same object on every call, refreshed from the struct; write edits back with
    /// <see cref="StoreStructGroups"/>.
    /// </summary>
    public static uint[] StructGroups(object part)
    {
        var groupStruct = Get(part, "DisplayGroupStruct");
        if (groupStruct == null || GetArray(groupStruct, "DispGroups") is not { } dispGroups)
            return null;

        var array = StructArrays.GetValue(groupStruct, s =>
        {
            var created = new uint[dispGroups.Length];
            StructOfArray.AddOrUpdate(created, s);
            return created;
        });

        int condition = Get(groupStruct, "Condition") is int c ? c : -1;

        for (int i = 0; i < array.Length; i++)
            array[i] = i < dispGroups.Length ? dispGroups[i] : 0;

        if (condition >= 0 && condition < array.Length * 32)
            array[condition / 32] |= 1u << (condition % 32);

        return array;
    }

    /// <summary>
    /// After an array from <see cref="StructGroups"/> was edited in place: writes it back into its struct. The
    /// Condition is kept while its bit is still set; otherwise the lowest group becomes the Condition (retail keeps a
    /// collision's own group there), or -1 when no group is left. DispGroups holds the rest. Other arrays are ignored.
    /// </summary>
    public static void StoreStructGroups(uint[] array)
    {
        if (array == null || !StructOfArray.TryGetValue(array, out var groupStruct)
            || GetArray(groupStruct, "DispGroups") is not { } dispGroups)
            return;

        var conditionProp = groupStruct.GetType().GetProperty("Condition");
        int condition = conditionProp?.GetValue(groupStruct) is int c ? c : -1;

        bool HasBit(int bit) => bit >= 0 && bit < array.Length * 32 && (array[bit / 32] >> (bit % 32) & 1) != 0;

        if (!HasBit(condition))
        {
            condition = -1;
            for (int bit = 0; bit < array.Length * 32 && condition < 0; bit++)
            {
                if (HasBit(bit))
                    condition = bit;
            }
        }

        for (int i = 0; i < dispGroups.Length; i++)
            dispGroups[i] = i < array.Length ? array[i] : 0;

        if (condition >= 0)
            dispGroups[condition / 32] &= ~(1u << (condition % 32));

        conditionProp?.SetValue(groupStruct, condition);
    }

    /// <summary>
    /// The mask shown while the player stands on a collision, from its loaded groups by role: in ER's layout its own
    /// group (DisplayGroupStruct) when set, else its DisplayGroups (0x14070691A); in the other games its display
    /// groups.
    /// </summary>
    public static uint[] GroundMask(object part, uint[] draw, uint[] display)
    {
        if (GroupsInDisplayArray(part) && (display == null || Array.TrueForAll(display, w => w == 0)))
            return draw;

        return display;
    }

    /// <summary>
    /// Whether a part with no groups is never drawn in a loader state: the game turns zero groups into all groups
    /// only while its state byte is 0 (0x140679A70), for the parts it loads with alternate groups.
    /// </summary>
    public static bool ZeroGroupsHidden(object part, DisplayGroupLoaderMode mode)
    {
        return mode is DisplayGroupLoaderMode.Replaced or DisplayGroupLoaderMode.NoAlternate
            && IsLoaderType(part) && Has(part, "UseAltGroups");
    }

    /// <summary>
    /// The alternate array and mask that the loader merges into one of a part's main arrays (found by reference), or
    /// nulls when it has none.
    /// </summary>
    public static (uint[] alternate, uint[] mask) AlternateOf(object part, uint[] main)
    {
        if (main == null || part == null)
            return (null, null);

        if (ReferenceEquals(main, GetArray(part, "DisplayGroups")))
            return (GetArray(part, "AltDisplayGroups"), GetArray(part, "AltDisplayGroupsMask"));

        if (ReferenceEquals(main, GetArray(part, "DrawGroups")))
            return (GetArray(part, "AltDrawGroups"), GetArray(part, "AltDrawGroupsMask"));

        return (null, null);
    }

    /// <summary>
    /// The names of the arrays an edit set works on: the first for the Draw column, the second for the Display
    /// column (null when the set has one array).
    /// </summary>
    public static (string first, string second) ArrayNames(DisplayGroupEditSet set) => set switch
    {
        DisplayGroupEditSet.StandingDraw => ("DrawGroups", null),
        DisplayGroupEditSet.Alternate => ("AltDrawGroups", "AltDisplayGroups"),
        DisplayGroupEditSet.AlternateMask => ("AltDrawGroupsMask", "AltDisplayGroupsMask"),
        DisplayGroupEditSet.Backread => ("BackreadGroups", null),
        DisplayGroupEditSet.Navmesh => ("NvmGroups", null),
        DisplayGroupEditSet.ConnectTarget => ("DispGroups", null), // the tool edits StructGroups instead
        _ => ("DrawGroups", null) // Main uses the entity's resolved arrays instead
    };

    /// <summary>
    /// Applies the ER loader (MsbResCap, 0x140CF9B62) to a part's groups. NR and DB_NT share its layout and are
    /// assumed to share its rules. Returns null when the mode is Stored, or the part has no alternate groups or is a
    /// type the loader leaves alone (<see cref="IsLoaderType"/>).
    /// </summary>
    public static (uint[] draw, uint[] display)? ApplyLoader(Entity owner, uint[] storedDraw, uint[] storedDisplay,
        DisplayGroupLoaderMode mode)
    {
        if (owner?.WrappedObject == null)
            return null;

        return ApplyLoader(owner.WrappedObject, EntityHelper.IsPartCollision(owner), storedDraw, storedDisplay, mode);
    }

    /// <summary>
    /// <see cref="ApplyLoader(Entity, uint[], uint[], DisplayGroupLoaderMode)" /> for an MSB part that isn't an entity
    /// (the Cutscene Editor's map backdrop). <paramref name="isCollision" /> says whether it is a collision part.
    /// </summary>
    public static (uint[] draw, uint[] display)? ApplyLoader(object part, bool isCollision, uint[] storedDraw,
        uint[] storedDisplay, DisplayGroupLoaderMode mode)
    {
        if (mode == DisplayGroupLoaderMode.Stored || part == null || storedDraw == null)
            return null;

        // Characters, dummies and connect collisions keep their stored arrays (§3.1)
        if (!IsLoaderType(part) || Get(part, "UseAltGroups") is not byte useAlt)
            return null;

        bool noMerge = Get(part, "NoAltGroupMerge") is byte nm && nm != 0;

        // Each array by the field it is (a map object's groups may be its DisplayGroups: GroupsInDisplayArray)
        var draw = useAlt != 0 ? Load(part, storedDraw, mode, noMerge) : (uint[])storedDraw.Clone();
        var display = storedDisplay == null ? new uint[draw.Length]
            : useAlt != 0 ? Load(part, storedDisplay, mode, noMerge) : (uint[])storedDisplay.Clone();

        // The loader ORs a collision's DisplayGroups into its DrawGroups (all loader states). In ER's layout the draw
        // role is the DisplayGroups field itself and the display role the struct, so this only applies otherwise.
        if (isCollision && ReferenceEquals(storedDraw, GetArray(part, "DrawGroups")))
        {
            for (int i = 0; i < draw.Length && i < display.Length; i++)
                draw[i] |= display[i];
        }

        return (draw, display);
    }

    /// <summary>
    /// One main array as the loader leaves it: the DisplayGroups field is replaced by its alternate in the Replaced
    /// state; either field is merged with its alternate through its mask in the Merged state (unless NoAltGroupMerge).
    /// </summary>
    private static uint[] Load(object part, uint[] stored, DisplayGroupLoaderMode mode, bool noMerge)
    {
        var result = (uint[])stored.Clone();
        var (alt, mask) = AlternateOf(part, stored);

        if (alt == null)
            return result;

        if (mode == DisplayGroupLoaderMode.Replaced)
        {
            if (ReferenceEquals(stored, GetArray(part, "DisplayGroups")))
            {
                for (int i = 0; i < result.Length && i < alt.Length; i++)
                    result[i] = alt[i];
            }
        }
        else if (mode == DisplayGroupLoaderMode.Merged && !noMerge && mask != null)
        {
            for (int i = 0; i < result.Length && i < alt.Length && i < mask.Length; i++)
                result[i] = (result[i] & mask[i]) | (alt[i] & ~mask[i]);
        }

        return result;
    }
}
