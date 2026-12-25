using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSModelIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSModelIns")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSModelIns
{
    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 12C5FB0; passed as rcx to 12C6420.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
