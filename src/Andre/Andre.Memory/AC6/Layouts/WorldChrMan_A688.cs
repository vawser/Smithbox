using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::WorldChrManImp points to at 0xA688. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+A688")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct WorldChrMan_A688
{
    /// <summary>Not named yet. Seen: returned by 12C3F50; passed as xmm0 to 11CA415; passed as rcx to 11CA415.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: returned by 12C3F70; asked for through 12C3F70 by 12C3A30.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
