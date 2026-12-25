using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrRes. Its size isn't known: the struct ends at the last field found. Files of one character: models, animations, sounds, effects and AI scripts</summary>
[GameClass("CS::ChrRes")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x172)]
public unsafe struct ChrRes
{
    /// <summary>Not named yet. Seen: address passed as rcx to virtual 50 of CS::ChrRes; address passed as rcx to virtual 8 of CS::ChrRes.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>The high-resolution textures are wanted.</summary>
    [FieldOffset(0x121)]
    [Source("7467C0 then asks 914090 whether the second texture file is loaded and gives it to the model")]
    public bool IsHighTextureRequested;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x122)]
    public byte Unk_122;

    /// <summary>Not named yet. Seen: returned by 73B0F0; passed as rcx to 93EE30; tested for 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to BFD1D0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x171)]
    public byte Unk_171;
}
