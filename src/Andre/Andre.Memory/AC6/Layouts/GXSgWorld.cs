using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXSgWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgWorld", Vtable = 0x3E60D10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct GXSgWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: add -1; inc.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;
}
