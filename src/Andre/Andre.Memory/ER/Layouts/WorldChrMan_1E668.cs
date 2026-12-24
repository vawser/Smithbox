using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E668. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+1E668")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x25)]
public unsafe struct WorldChrMan_1E668
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x24)]
    public byte Unk_24;
}
