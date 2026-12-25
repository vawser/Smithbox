using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::RendManImp points to at 0x198. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+198")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct RendMan_198
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::RendManImp+198.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rdx to 1316A00.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with argument rdx; set through 13156F0 to the result of CD1BC0; set to argument rdx.</summary>
    [FieldOffset(0xB4)]
    public uint Unk_B4;
}
