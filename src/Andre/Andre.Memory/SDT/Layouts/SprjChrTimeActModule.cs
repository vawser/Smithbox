using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrTimeActModule</summary>
[GameClass("NS_SPRJ::SprjChrTimeActModule", Vtable = 0x2A7B4D0, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct SprjChrTimeActModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public SprjChrTaeAnimEvent* ChrTaeAnimEvent;
}
