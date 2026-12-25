using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4DbgSoundPlayer</summary>
[GameClass("CS::CSFD4DbgSoundPlayer", Vtable = 0x2BC5E38, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSFD4DbgSoundPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
