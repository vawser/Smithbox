using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehAnimIdOffsetAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehAnimIdOffsetAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct SprjHkBehAnimIdOffsetAdapterImplement
{
    /// <summary>Asks the character for the offset of an animation ID</summary>
    [FieldOffset(0x0)]
    [Source("1042480 sets it to B41BF0, which works out the offset from the kind asked for and the character's state (B417A0); FE9140 calls it")]
    public nint OffsetCallback;
}
