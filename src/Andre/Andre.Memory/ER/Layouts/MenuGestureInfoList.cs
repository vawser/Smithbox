using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuGestureInfoList</summary>
[GameClass("CS::MenuGestureInfoList", Vtable = 0x2AB3540, Size = 0x1018)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1018)]
public unsafe struct MenuGestureInfoList
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 7C9050 virtual CS::MenuGestureInfoList[8]; shl 6; set to 0.</summary>
    [FieldOffset(0x1010)]
    public ulong Unk_1010;
}
