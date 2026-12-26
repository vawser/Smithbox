using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSCamFadeSlot</summary>
[GameClass("NS_SPRJ::CSCamFadeSlot", Vtable = 0x2A709C8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSCamFadeSlot
{
    [FieldOffset(0x0)]
    public FD4SlotBase Base;
}
