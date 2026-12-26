using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLMO::MOFmodCue</summary>
[GameClass("DLMO::MOFmodCue", Vtable = 0x2E4A610, Size = 0x308)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x308)]
public unsafe struct MOFmodCue
{
    [FieldOffset(0x0)]
    public MOFmodCueBase Base;

    /// <summary>Not named yet. Seen: sub 1; tested for 0; set to 2.</summary>
    [FieldOffset(0x270)]
    public uint Unk_270;

    /// <summary>Not named yet. Seen: set to the result of 1CA0BE0; compared with 0; address passed as rdx to 1C9A110.</summary>
    [FieldOffset(0x274)]
    public byte Unk_274;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 1C9A110; passed as rcx to 1C9A120.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x280)]
    public byte Unk_280;

    /// <summary>Not named yet. Seen: subss DLMO::MOFmodCue+290; set to 0.</summary>
    [FieldOffset(0x28C)]
    public float Unk_28C;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1C7C610; used in subss with DLMO::MOFmodCue+28C; addss argument xmm1.</summary>
    [FieldOffset(0x290)]
    public float Unk_290;

    /// <summary>Not named yet. Seen: set to 0; set to FFFFh.</summary>
    [FieldOffset(0x294)]
    public ushort Unk_294;

    /// <summary>Not named yet. Seen: set to 0; set to -1.</summary>
    [FieldOffset(0x298)]
    public uint Unk_298;

    /// <summary>Not named yet. Seen: set to 0; set to FFFFh.</summary>
    [FieldOffset(0x29C)]
    public ushort Unk_29C;

    /// <summary>Not named yet. Seen: set to 0; set to -1.</summary>
    [FieldOffset(0x2A0)]
    public uint Unk_2A0;

    /// <summary>Not named yet. Seen: compared with -1; address passed as rdx to 1CAA080; set to -1.</summary>
    [FieldOffset(0x2A4)]
    public uint Unk_2A4;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x2A8)]
    public byte Unk_2A8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x2A9)]
    public byte Unk_2A9;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>Not named yet. Seen: copied to DLMO::MOFmodCue+2C0; set to the result of 1CB0800; passed as rcx to 237A230.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 100h.</summary>
    [FieldOffset(0x2D0)]
    public byte Unk_2D0;

    /// <summary>Not named yet. Seen: compared with 0; set to argument rdx.</summary>
    [FieldOffset(0x2D1)]
    public byte Unk_2D1;

    /// <summary>The FMOD event of the sound; null while there is none.</summary>
    [FieldOffset(0x2D8)]
    [Source("1CA00C0 fetches it by the sound's name; pause and stop (1C9F890, 1CA0670) pass it to FMOD; 1CA07B0 gives it back and clears it")]
    public nint FmodEvent;

    /// <summary>FMOD group the event belongs to.</summary>
    [FieldOffset(0x2E0)]
    [Source("1C9F990 gets it with Event::getParentGroup; 1CA00C0 asks it for the event by name, 1CA07B0 and 1C9F780 give the event back to it")]
    public nint EventGroup;

    /// <summary>FMOD parameter that tells the event how many of it are playing; null when the event has none.</summary>
    [FieldOffset(0x2E8)]
    [Source("1C9F990 gets the event parameter \"NumCueInstances\"; 1CA19C0 writes a number from Event::getInfo to it in every update")]
    public nint InstanceCountParameter;

    /// <summary>The sound is too far from the listener to be played.</summary>
    [FieldOffset(0x2F0)]
    [Source("1CA9480 sets it when the distance to the nearest listener is above the \"StopDistance\" in EventSettings and 1C9F710 allows it, otherwise it stops the sound for good; it clears it when the sound goes on; 1CA19C0 does not start the sound while it is set")]
    public bool IsOutOfRange;

    /// <summary>FMOD's own bits for the state of the event.</summary>
    [FieldOffset(0x2F4)]
    [Source("1CA19C0 fills it with Event::getState; 1CA0670 compares it with 1")]
    public uint FmodState;

    /// <summary>FmodState when PlaybackFlags was last brought up to date.</summary>
    [FieldOffset(0x2F8)]
    [Source("1C9F580 compares it with FmodState, stores that in it and changes PlaybackFlags only when they differ")]
    public uint LastFmodState;

    /// <summary>Volume the game sets for this sound.</summary>
    [FieldOffset(0x2FC)]
    [Source("setter 1CA0660; 1CA0A00 multiplies the category's volume by it for Event::setVolume; starts at 1")]
    public float Volume;

    /// <summary>Not named yet. Seen: set to a calculation with DLMO::MOFmodCueBase+248 VolumeDecibels; copied to another object; set to C2700000h.</summary>
    [FieldOffset(0x300)]
    public float Unk_300;
}
