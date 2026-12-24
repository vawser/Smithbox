using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::UserManImp</summary>
[GameClass("NS_FRPG::UserManImp", Vtable = 0x12D4188, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct UserMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF)]
    public byte Unk_F;

    [FieldOffset(0x27)]
    public ulong Unk_27;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
