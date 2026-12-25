using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMenuMarkersSaveData</summary>
[GameClass("CS::CSMenuMarkersSaveData", Vtable = 0x2C43358, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMenuMarkersSaveData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5CC276D.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
