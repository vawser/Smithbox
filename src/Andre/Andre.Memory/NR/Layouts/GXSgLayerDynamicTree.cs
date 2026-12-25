using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXSgLayerDynamicTree. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgLayerDynamicTree")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x384)]
public unsafe struct GXSgLayerDynamicTree
{
    /// <summary>Not named yet. Seen: address passed as rcx to 1CA1740; address passed as rcx to 1CA1670; address passed as rcx to 1CA16C0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: used in add with a calculation with a calculation with argument rdx.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +68 (UInt64).</summary>
    [FieldOffset(0x380)]
    public uint Unk_380;
}
