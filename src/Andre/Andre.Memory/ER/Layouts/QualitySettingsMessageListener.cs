using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXFogVolume::_QualitySettingsMessageListener</summary>
[GameClass("GXSR::GXFogVolume::_QualitySettingsMessageListener", Vtable = 0x2F14C58, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct QualitySettingsMessageListener
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
