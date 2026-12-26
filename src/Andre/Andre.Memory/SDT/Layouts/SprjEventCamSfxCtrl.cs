using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventCamSfxCtrl</summary>
[GameClass("NS_SPRJ::SprjEventCamSfxCtrl", Vtable = 0x2991700, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjEventCamSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 0; points to an object: reads its +80 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
