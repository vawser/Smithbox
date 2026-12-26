using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrTaeAnimEvent</summary>
[GameClass("NS_SPRJ::SprjChrTaeAnimEvent", Vtable = 0x2A7AE70, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjChrTaeAnimEvent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character that plays the animation</summary>
    [FieldOffset(0x10)]
    [Source("constructor B4FC60 stores its argument")]
    public ChrIns* Owner;
}
