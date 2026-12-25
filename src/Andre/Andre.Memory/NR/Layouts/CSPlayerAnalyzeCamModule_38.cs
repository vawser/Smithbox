using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSPlayerAnalyzeCamModule points to at 0x38. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSPlayerAnalyzeCamModule+38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSPlayerAnalyzeCamModule_38
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); address passed as rcx to 3EB300.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: inc; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
