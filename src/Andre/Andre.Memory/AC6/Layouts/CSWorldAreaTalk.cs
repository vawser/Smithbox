using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaTalk. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaTalk")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSWorldAreaTalk
{
    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;
}
