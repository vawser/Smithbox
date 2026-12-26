using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUITweakerGroupItem</summary>
[GameClass("GuiFramework::GUITweakerGroupItem", Vtable = 0x3275DF0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GUITweakerGroupItem
{
    [FieldOffset(0x0)]
    public GUITweakerItem Base;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +8 (UInt32); points to an object: reads its +50 (UInt8).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
