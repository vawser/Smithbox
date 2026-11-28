using SoulsFormats;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// Event and file equality, shared by the event list's vanilla colours (EmevdFileWrapper) and the Merge tool
/// (Claude/Documentation/EMEVD Merge Plan.md §2). Names (.emeld) and the write-layout detail
/// <see cref="EMEVD.Event.EmptyParametersOffset"/> are not compared. No editor dependencies.
/// </summary>
public static class EmevdCompare
{
    /// <summary>Same rest behaviour, and the same body (<see cref="SameBody"/>)</summary>
    public static bool SameEvent(EMEVD.Event a, EMEVD.Event b)
    {
        return a.RestBehavior == b.RestBehavior && SameBody(a, b);
    }

    /// <summary>The same instructions (bank, ID, layer, argument bytes) and parameters, in order</summary>
    public static bool SameBody(EMEVD.Event a, EMEVD.Event b)
    {
        if (a.Instructions.Count != b.Instructions.Count || a.Parameters.Count != b.Parameters.Count)
            return false;

        for (var i = 0; i < a.Instructions.Count; i++)
        {
            if (!SameInstruction(a.Instructions[i], b.Instructions[i]))
                return false;
        }

        for (var i = 0; i < a.Parameters.Count; i++)
        {
            if (!SameParameter(a.Parameters[i], b.Parameters[i]))
                return false;
        }

        return true;
    }

    public static bool SameInstruction(EMEVD.Instruction x, EMEVD.Instruction y)
    {
        return x.Bank == y.Bank && x.ID == y.ID && x.Layer == y.Layer &&
               (x.ArgData ?? Array.Empty<byte>()).AsSpan().SequenceEqual(y.ArgData ?? Array.Empty<byte>());
    }

    public static bool SameParameter(EMEVD.Parameter x, EMEVD.Parameter y)
    {
        return x.InstructionIndex == y.InstructionIndex && x.TargetStartByte == y.TargetStartByte &&
               x.SourceStartByte == y.SourceStartByte && x.ByteCount == y.ByteCount && x.UnkID == y.UnkID;
    }

    /// <summary>
    /// The file's own fields: format, linked files and string data. Compression isn't compared: the editor saves
    /// with the compression it read, whatever the other copy used.
    /// </summary>
    public static bool SameProperties(EMEVD a, EMEVD b)
    {
        return a.Format == b.Format &&
               a.LinkedFileOffsets.SequenceEqual(b.LinkedFileOffsets) &&
               (a.StringData ?? Array.Empty<byte>()).AsSpan().SequenceEqual(b.StringData ?? Array.Empty<byte>());
    }

    /// <summary>A deep copy of a file: its fields and every event</summary>
    public static EMEVD CloneFile(EMEVD file)
    {
        var copy = new EMEVD(file.Format)
        {
            Compression = file.Compression,
            LinkedFileOffsets = file.LinkedFileOffsets.ToList(),
            StringData = (byte[])(file.StringData ?? Array.Empty<byte>()).Clone()
        };

        copy.Events.AddRange(file.Events.Select(Clone));
        return copy;
    }

    /// <summary>A deep copy of an event (instructions, argument bytes, parameters), keeping its ID and name</summary>
    public static EMEVD.Event Clone(EMEVD.Event ev)
    {
        var copy = new EMEVD.Event(ev.ID, ev.RestBehavior)
        {
            Name = ev.Name,
            EmptyParametersOffset = ev.EmptyParametersOffset
        };

        foreach (var instr in ev.Instructions)
            copy.Instructions.Add(new EMEVD.Instruction(instr.Bank, instr.ID, (byte[])(instr.ArgData ?? Array.Empty<byte>()).Clone()) { Layer = instr.Layer });

        foreach (var p in ev.Parameters)
            copy.Parameters.Add(new EMEVD.Parameter(p.InstructionIndex, p.TargetStartByte, p.SourceStartByte, p.ByteCount) { UnkID = p.UnkID });

        return copy;
    }
}
