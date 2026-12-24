using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrEventModule</summary>
[GameClass("NS_SPRJ::SprjChrEventModule", Vtable = 0x289DBD0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjChrEventModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public nint Unk_28;
}
