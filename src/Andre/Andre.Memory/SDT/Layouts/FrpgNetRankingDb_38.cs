using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::FrpgNetRankingDb points to at 0x38. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::FrpgNetRankingDb+38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FrpgNetRankingDb_38
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
