using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrTimeActModule</summary>
[GameClass("NS_SPRJ::SprjChrTimeActModule", Vtable = 0x2895238, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct SprjChrTimeActModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public SprjChrTaeAnimEvent* ChrTaeAnimEvent;
}
