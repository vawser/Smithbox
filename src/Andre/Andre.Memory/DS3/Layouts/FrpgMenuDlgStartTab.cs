using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgMenuDlgStartTab</summary>
[GameClass("NS_SPRJ::FrpgMenuDlgStartTab", Vtable = 0x27FF5A8, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct FrpgMenuDlgStartTab
{
    [FieldOffset(0x0)] public FrpgMenuDialog Base;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
}
