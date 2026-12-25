using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXSgLayer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgLayer", Vtable = 0x3B67B30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSgLayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 24733D0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); compared with argument rdx; compared with GXSG::GXSgLayer+20.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSG::GXSgLayer+18; compared with GXSG::GXSgLayer+18; compared with argument rdx.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
