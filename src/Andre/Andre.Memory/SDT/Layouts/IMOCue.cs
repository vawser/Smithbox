using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLMO::IMOCue. A playing sound of the FMOD sound library</summary>
[GameClass("DLMO::IMOCue", Vtable = 0x2E4BAF0, Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct IMOCue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Name of the sound event</summary>
    [FieldOffset(0x8)]
    [Source("1C8B9F0 copies at most 100h characters of the sound's name here; 1CAA510 passes it on")]
    public fixed byte Name[256];

    /// <summary>Object the sound is placed at in the world; null for none</summary>
    [FieldOffset(0x108)]
    [Source("1CA9480 needs it; 1CAA2C0 releases it as a counted object")]
    public nint Emitter;

    /// <summary>Not named yet. Seen: passed as rcx to 1CAD070; add 18h; tested for 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1CAA1D0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 1C927F0; set to 1.</summary>
    [FieldOffset(0x14C)]
    public byte Unk_14C;
}
