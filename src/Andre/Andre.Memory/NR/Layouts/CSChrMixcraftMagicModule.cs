using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrMixcraftMagicModule. Mixed magic of one character</summary>
[GameClass("CS::CSChrMixcraftMagicModule", Vtable = 0x2C13448, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSChrMixcraftMagicModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Sound that plays at the moment.</summary>
    [FieldOffset(0x18)]
    [Source("destructor 45B3F0 lets go of it with 183460, as for other sound handles")]
    public nint SoundHandle;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
