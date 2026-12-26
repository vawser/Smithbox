using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventSoundCtrl. Sounds started by event scripts</summary>
[GameClass("NS_SPRJ::SprjEventSoundCtrl", Vtable = 0x29929B0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SprjEventSoundCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 20 references to event sounds</summary>
    [FieldOffset(0x8)]
    [Source("constructor 6DF100 clears 20 counted references from here on")]
    public nint Sounds;
}
