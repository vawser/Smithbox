using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLMOW::MOListenerObject</summary>
[GameClass("DLMOW::MOListenerObject", Vtable = 0x3147FA0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MOListenerObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wwise ID of the listener</summary>
    [FieldOffset(0x8)]
    [Source("2219BE0 and 2219C40 pass it with the name at +10 to the sound engine")]
    public ulong ObjectId;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x44)]
    public byte Unk_44;
}
