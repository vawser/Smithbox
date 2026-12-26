using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEntityIdProxy. An entity ID that stands in for the player in event instructions.</summary>
[GameClass("NS_SPRJ::SprjEntityIdProxy", Vtable = 0x298E340, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjEntityIdProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The entity ID.</summary>
    [FieldOffset(0x8)]
    [Source("65F4C0 stores the ID in the proxy of an event, 65DD20 and 65E000 set it back")]
    public int EntityId;
}
