using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::SoloParamMan</summary>
[GameClass("NS_FRPG::SoloParamMan", Vtable = 0x13727D8, Size = 0xB10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB10)]
public unsafe struct SoloParamMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xB08)]
    public ulong Unk_B08;
}
