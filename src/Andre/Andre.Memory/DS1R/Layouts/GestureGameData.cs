using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::GestureGameData</summary>
[GameClass("NS_FRPG::GestureGameData", Vtable = 0x13DC958, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GestureGameData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;

    [FieldOffset(0x12)]
    public short Unk_12;
}
