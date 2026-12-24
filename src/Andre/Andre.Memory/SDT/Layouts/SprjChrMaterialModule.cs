using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrMaterialModule</summary>
[GameClass("NS_SPRJ::SprjChrMaterialModule", Vtable = 0x2A85538, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjChrMaterialModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ushort Unk_10;
}
