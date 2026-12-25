using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBehCharaProxyDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBehCharaProxyDriver")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSBehCharaProxyDriver
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 43B350.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 43B350.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
