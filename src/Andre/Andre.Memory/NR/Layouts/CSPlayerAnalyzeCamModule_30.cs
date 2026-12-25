using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSPlayerAnalyzeCamModule points to at 0x30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSPlayerAnalyzeCamModule+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSPlayerAnalyzeCamModule_30
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with ; compared with CS::CSPlayerAnalyzeCamModule+30+8; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
