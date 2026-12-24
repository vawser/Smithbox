using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgMenuDlgStartTab</summary>
[GameClass("NS_FRPG::FrpgMenuDlgStartTab", Vtable = 0x13ADE30, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct FrpgMenuDlgStartTab
{
    [FieldOffset(0x0)] public FrpgMenuDialog Base;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x220)] public ulong Unk_220;
    [FieldOffset(0x258)] public ulong Unk_258;
}
