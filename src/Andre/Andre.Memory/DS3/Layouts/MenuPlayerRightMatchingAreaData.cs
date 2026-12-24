using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::MenuPlayerRightMatchingAreaData</summary>
[GameClass("NS_SPRJ::MenuPlayerRightMatchingAreaData", Vtable = 0x29234E8, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct MenuPlayerRightMatchingAreaData
{
    [FieldOffset(0x0)]
    public SprjStepTask_MenuPlayerRightMatchingAreaData Base;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x138)]
    public nint Global_4929E28;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x150)]
    public nint Global_4929E28_150;
}
