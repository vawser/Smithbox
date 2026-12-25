using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E550. It has no vtable, so the game doesn't tell its name. Where the models that belong to it are drawn</summary>
[GameClass("CS::WorldChrManImp+1E550")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ModelDrawHolder
{
    /// <summary>Render layer its models are drawn in</summary>
    [FieldOffset(0x0)]
    [Source("getter B30E90 returns it; B308D0 moves a model to it when it differs from the model's own")]
    public nint DrawLayer;

    /// <summary>Not named yet. Seen: returned by B30EA0; address passed as rcx to 1EBD760.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Which draw groups its models belong to</summary>
    [FieldOffset(0x10)]
    [Source("50CB60 and 50BEC0 store 32 bytes here through B30F00")]
    public fixed uint DrawMask[8];
}
