using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4LocationExternalRigidArrayModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationExternalRigidArrayModifier")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSFD4LocationExternalRigidArrayModifier
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8); passed as xmm0 to C72CC0; passed as r8 to 28E870.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rcx to 14A61D0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: points to an object: reads its +4 (UInt32).</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: compared with CS::CSFD4LocationExternalRigidArrayModifier+AC; set to CS::CSFD4LocationExternalRigidArrayModifier+AC.</summary>
    [FieldOffset(0xA8)]
    public uint Unk_A8;

    /// <summary>Not named yet. Seen: copied to CS::CSFD4LocationExternalRigidArrayModifier+A8; compared with -1; compared with argument rdx.</summary>
    [FieldOffset(0xAC)]
    public uint Unk_AC;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and -3); bits 2 tested; or 2.</summary>
    [FieldOffset(0xB0)]
    public uint Unk_B0;

    /// <summary>Not named yet. Seen: passed as rdx to 13064A0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
