using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MoWwiseSoundObj. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MoWwiseSoundObj", Vtable = 0x2CB91A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6F0)]
public unsafe struct MoWwiseSoundObj
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); set through 5E1D838 to argument rdx, by 728A75; set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Position and rotation the sound follows</summary>
    [FieldOffset(0x18)]
    [Source("F0F2A0 swaps it and counts references")]
    public CSFD4LocationMtx44Entity* Location;

    /// <summary>Reverb type the object's buses were last set for</summary>
    [FieldOffset(0x28)]
    [Source("F12BE0 compares it with the reverb type of the buses before it sets the buses again")]
    public int BusReverbType;

    /// <summary>
    /// Bit 0: IsPlaying. Whether the object plays a sound (F12CB0: any PlayingSoundInfo, or a playing ID at +6B0)<br/>
    /// Bit 1: IsEmitter. Whether the sound comes from a shape instead of a point (set for shape types 1-3; the emitter at +100 is then used instead of the game object at +A0)<br/>
    /// Bit 2: IsRegistered. Whether the object is registered with Wwise (F111D0 sets it when Wwise accepts the object; every call needs it)<br/>
    /// Bit 7: IsFixedSfxSound. Whether this is an effect sound that uses the stored position (F105D0 sets it for effect sounds with the position at +6C0)<br/>
    /// </summary>
    [FieldOffset(0x160)]
    public byte Flags_160;
    public readonly bool IsPlaying => (Flags_160 >> 0 & 1) != 0;
    public readonly bool IsEmitter => (Flags_160 >> 1 & 1) != 0;
    public readonly bool IsRegistered => (Flags_160 >> 2 & 1) != 0;
    public readonly bool IsFixedSfxSound => (Flags_160 >> 7 & 1) != 0;

    /// <summary>Bit 2: IsIndoor. Whether the emitter counts as indoors (F11620 sets it and refreshes the reverb buses)</summary>
    [FieldOffset(0x161)]
    public byte Flags_161;
    public readonly bool IsIndoor => (Flags_161 >> 2 & 1) != 0;

    /// <summary>Number of sounds playing on this object</summary>
    [FieldOffset(0x67C)]
    [Source("compared with 32 before a sound is added")]
    public int PlayingSoundCount;

    /// <summary>Oldest sound playing on this object</summary>
    [FieldOffset(0x680)]
    [Source("head of the linked infos; it is stopped when 32 are playing")]
    public nint OldestPlayingSound;

    /// <summary>Wwise playing ID of the effect sound</summary>
    [FieldOffset(0x6B0)]
    [Source("Wwise playing ID of the effect sound; set by F10210")]
    public int SfxPlayingId;

    /// <summary>Sound of the effect (type and ID)</summary>
    [FieldOffset(0x6B4)]
    [Source("F10210 stores the sound type and ID; used for \"Stop_%s\"")]
    public long SfxSoundId;

    /// <summary>Position of the effect sound</summary>
    [FieldOffset(0x6C0)]
    [Source("translation of the matrix given to F105D0")]
    public Vector4 SfxPosition;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6D7)]
    public byte Unk_6D7;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x6E0)]
    public ulong Unk_6E0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x6E8)]
    public ulong Unk_6E8;
}
