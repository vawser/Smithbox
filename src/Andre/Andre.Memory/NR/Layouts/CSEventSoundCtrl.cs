using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventSoundCtrl. Sounds started by event scripts</summary>
[GameClass("CS::CSEventSoundCtrl", Vtable = 0x2C2E020, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSEventSoundCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 20 references to event sounds</summary>
    [FieldOffset(0x8)]
    [Source("708BFAF clears the counted references from here on")]
    public nint Sounds;
}
