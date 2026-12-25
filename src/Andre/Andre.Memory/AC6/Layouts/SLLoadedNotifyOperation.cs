using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLLoadedNotifyOperation</summary>
[GameClass("SaveLoad2::SLLoadedNotifyOperation", Vtable = 0x419C0E8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLLoadedNotifyOperation
{
    [FieldOffset(0x0)]
    public SLNotifyOperation Base;
}
