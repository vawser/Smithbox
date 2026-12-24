using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::ProfileSummary</summary>
[GameClass("NS_FRPG::ProfileSummary", Vtable = 0x13DE888, Size = 0xFF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFF0)]
public unsafe struct ProfileSummary
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;
}
