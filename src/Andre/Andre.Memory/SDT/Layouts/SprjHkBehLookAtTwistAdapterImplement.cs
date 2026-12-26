using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehLookAtTwistAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehLookAtTwistAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct SprjHkBehLookAtTwistAdapterImplement
{
    /// <summary>Asks the character how far to twist while looking at a target</summary>
    [FieldOffset(0x0)]
    [Source("inferred: 1042480 sets it to B42430 and 100CD00 calls it; the meaning is taken from the class's name")]
    public nint TwistCallback;
}
