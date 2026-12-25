using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCollectNearNaviVolumeParts. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCollectNearNaviVolumeParts", Vtable = 0x3ABC1B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct CSCollectNearNaviVolumeParts
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSCollectNearNaviVolumeParts Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1444560.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 1444560.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;
}
