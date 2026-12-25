using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::AnimThreadManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::AnimThreadManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct AnimThreadMan
{
    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x0)]
    public byte Unk_0;

    /// <summary>Not named yet. Seen: passed as rdx to B3EF20.</summary>
    [FieldOffset(0x4)]
    public uint Unk_4;
}
