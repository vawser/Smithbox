using SoulsFormats;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// One place a value ends up used with a role: the instruction line and arg (in the event that holds it), and how it
/// got there. Path is empty for the arg itself; otherwise each step is an event the value was passed into, with the
/// parameter slot it arrived in. Bytes: how many of the passed bytes reach the arg (a parameter can read fewer).
/// </summary>
public record EmevdRoleUse(EmevdLine Line, EmevdArg Arg, IReadOnlyList<EmevdRoleStep> Path, int Bytes);

/// <summary>A step of a value's path: passed into event Event (in File) as parameter slot X&lt;Source&gt;_&lt;Size&gt;</summary>
public record EmevdRoleStep(object File, EMEVD.Event Event, long Source, int Size);

/// <summary>
/// What a value refers to when its own arg has no role: an Initialize Event's passed args are read by the started
/// event through its parameters (Parameter.SourceStartByte = the arg's offset past the event ID), so the roles of the
/// args those parameters write give the value's meaning. Calls inside the started event are followed the same way, up
/// to <see cref="MaxDepth"/> events, never twice into the same slot. Pure (EmevdEditorCheck code runs it).
/// </summary>
public static class EmevdValueRoles
{
    public const int MaxDepth = 4;

    /// <summary>Finds the event an Initialize Event in a file starts (own file, then common_func, then common)</summary>
    public delegate (object File, EMEVD.Event Event) Resolver(object file, long eventId);

    /// <summary>Where the passed args of a call begin: right after the event ID</summary>
    public static int PassedStart(EmevdLine line) => line.FlowArgOffset + 4;

    /// <summary>The arg is one of an Initialize Event's passed args, to a target stored in the line</summary>
    public static bool IsPassed(EmevdLine line, EmevdArg arg) =>
        line.Kind == EmevdBlockKind.Call && !line.CallTargetIsParam && line.CallTarget >= 0 && arg.Offset >= PassedStart(line);

    /// <summary>
    /// Every use with a role of the value an arg holds: the arg itself when its layout gives it a role; for a passed
    /// arg, its uses in the started event (and further). Empty when nothing gives it a meaning.
    /// </summary>
    public static List<EmevdRoleUse> Uses(EmevdCatalog catalog, object file, EmevdLine line, EmevdArg arg, Resolver resolve)
    {
        var uses = new List<EmevdRoleUse>();
        if (arg.Def == null)
            return uses;

        if (arg.Def.Role != EmevdArgRole.None)
        {
            uses.Add(new EmevdRoleUse(line, arg, Array.Empty<EmevdRoleStep>(), arg.Size));
            return uses;
        }

        if (IsPassed(line, arg) && resolve != null)
            Follow(catalog, file, line, arg.Offset - PassedStart(line), arg.Size, resolve, new List<EmevdRoleStep>(), new HashSet<(EMEVD.Event, long)>(), uses);

        return uses;
    }

    /// <summary>Every use with a role of an event's parameter slot (what X&lt;source&gt;_&lt;size&gt; is used as), following calls</summary>
    public static List<EmevdRoleUse> SlotUses(EmevdCatalog catalog, object file, EMEVD.Event ev, long source, int size, Resolver resolve)
    {
        var uses = new List<EmevdRoleUse>();
        Slot(catalog, file, ev, source, size, resolve, new List<EmevdRoleStep>(), new HashSet<(EMEVD.Event, long)>(), uses);
        return uses;
    }

    private static void Follow(EmevdCatalog catalog, object file, EmevdLine call, long source, int size, Resolver resolve,
        List<EmevdRoleStep> path, HashSet<(EMEVD.Event, long)> seen, List<EmevdRoleUse> uses)
    {
        if (path.Count >= MaxDepth)
            return;

        var (targetFile, target) = resolve(file, call.CallTarget);
        if (target == null)
            return;

        path.Add(new EmevdRoleStep(targetFile, target, source, size));
        Slot(catalog, targetFile, target, source, size, resolve, path, seen, uses);
        path.RemoveAt(path.Count - 1);
    }

    private static void Slot(EmevdCatalog catalog, object file, EMEVD.Event ev, long source, int size, Resolver resolve,
        List<EmevdRoleStep> path, HashSet<(EMEVD.Event, long)> seen, List<EmevdRoleUse> uses)
    {
        if (!seen.Add((ev, source)))
            return;

        var parameters = ev.Parameters.Where(p => p.SourceStartByte == source).ToList();
        if (parameters.Count == 0)
            return;

        var script = EmevdScript.Build(catalog, ev);
        foreach (var p in parameters)
        {
            if (p.InstructionIndex < 0 || p.InstructionIndex >= script.Lines.Count)
                continue;

            var line = script.Lines[(int)p.InstructionIndex];
            if (!line.Decoded.Fits)
                continue;

            var arg = line.Decoded.Args.FirstOrDefault(a => a.Offset == p.TargetStartByte);
            if (arg.Def == null)
                continue;

            var bytes = Math.Min(size, p.ByteCount);
            if (arg.Def.Role != EmevdArgRole.None)
            {
                uses.Add(new EmevdRoleUse(line, arg, path.ToList(), bytes));
                continue;
            }

            // Passed on again
            if (IsPassed(line, arg))
                Follow(catalog, file, line, arg.Offset - PassedStart(line), bytes, resolve, path, seen, uses);
        }
    }

    /// <summary>
    /// The value a use sees: the first Bytes bytes of the value passed (little-endian), read as the use's arg type,
    /// -1 for "none" in either signedness (as EmevdRoleLinks.ValueOf)
    /// </summary>
    public static long ValueAt(EmevdRoleUse use, long passed)
    {
        var bits = Math.Clamp(use.Bytes, 1, 4) * 8;
        var raw = bits >= 64 ? passed : passed & ((1L << bits) - 1);
        var type = use.Arg.Type;
        var size = EmevdDecoded.SizeOf(type) * 8;
        raw &= size >= 64 ? -1L : (1L << size) - 1;

        long v = type switch
        {
            EmevdArgType.S8 => (sbyte)raw,
            EmevdArgType.S16 => (short)raw,
            EmevdArgType.S32 => (int)raw,
            _ => raw,
        };
        return type == EmevdArgType.U32 && v == uint.MaxValue ? -1 : v;
    }
}
