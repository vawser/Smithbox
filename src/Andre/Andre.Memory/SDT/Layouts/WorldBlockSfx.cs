using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockSfx. Effects placed on one map block</summary>
[GameClass("NS_SPRJ::WorldBlockSfx", Vtable = 0x29ED1C0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct WorldBlockSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of effects in Sfx</summary>
    [FieldOffset(0x5C)]
    [Source("8A26C0 loops over +60 with it")]
    public int SfxCount;

    /// <summary>Effects placed on the block by the map</summary>
    [FieldOffset(0x60)]
    [Source("8A26C0 updates each entry of 480h bytes")]
    public nint Sfx;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 8A2970.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: set to the result of 8A27A0; points to an object: reads its +0 (UInt64); passed as r9 to 8A2A00.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
