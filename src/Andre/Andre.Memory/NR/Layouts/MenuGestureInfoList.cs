using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuGestureInfoList</summary>
[GameClass("CS::MenuGestureInfoList", Vtable = 0x2C3EE38, Size = 0x1218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1218)]
public unsafe struct MenuGestureInfoList
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: is an index into a table; returned by 8277F0 virtual CS::MenuGestureInfoList[8]; set to 0.</summary>
    [FieldOffset(0x1210)]
    public ulong Unk_1210;
}
