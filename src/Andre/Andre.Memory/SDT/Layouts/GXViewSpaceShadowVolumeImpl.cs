using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXViewSpaceShadowVolumeImpl</summary>
[GameClass("GXSR::GXViewSpaceShadowVolumeImpl", Vtable = 0x3264B58, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct GXViewSpaceShadowVolumeImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 237A000.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;
}
