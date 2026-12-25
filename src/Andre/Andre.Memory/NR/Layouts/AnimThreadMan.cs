using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AnimThreadManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::AnimThreadManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1)]
public unsafe struct AnimThreadMan
{
    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x0)]
    public byte Unk_0;
}
