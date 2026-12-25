using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17520. It has no vtable, so the game doesn't tell its name. Where the models that belong to it are drawn</summary>
[GameClass("CS::WorldChrManImp+17520")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ModelDrawHolder
{
    /// <summary>Render layer its models are drawn in</summary>
    [FieldOffset(0x0)]
    [Source("C6B3A0 stores a layer of CS::StageRend here, 51BBC0 the one at StageRend.FlatLayer; C6AE00 moves models to it")]
    public nint DrawLayer;

    /// <summary>Not named yet. Seen: returned by C6B350; asked for through C6B350 by C6AE00.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Which draw groups its models belong to</summary>
    [FieldOffset(0x10)]
    [Source("C6B390 stores 32 bytes here")]
    public fixed uint DrawMask[8];
}
