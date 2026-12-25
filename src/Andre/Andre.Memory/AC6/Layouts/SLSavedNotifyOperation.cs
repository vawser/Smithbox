using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSavedNotifyOperation</summary>
[GameClass("SaveLoad2::SLSavedNotifyOperation", Vtable = 0x419BF30, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLSavedNotifyOperation
{
    [FieldOffset(0x0)]
    public SLNotifyOperation Base;
}
