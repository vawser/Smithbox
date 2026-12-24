using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::UserConfigImpl</summary>
[GameClass("CS::UserConfigImpl", Vtable = 0x2BFDCB8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct UserConfigImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
