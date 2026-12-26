using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPauseInsBase. One request to pause the game; the kinds differ in when they end</summary>
[GameClass("NS_SPRJ::CSPauseInsBase", Vtable = 0x2BBEBC8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSPauseInsBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Next request in the ring, as the address of its own link</summary>
    [FieldOffset(0x8)]
    [Source("11737A0 links it into the ring")]
    public nint Next;

    /// <summary>Previous request in the ring, as the address of its own link</summary>
    [FieldOffset(0x10)]
    [Source("11737A0 links it into the ring; 1173910 walks along it")]
    public nint Previous;
}
