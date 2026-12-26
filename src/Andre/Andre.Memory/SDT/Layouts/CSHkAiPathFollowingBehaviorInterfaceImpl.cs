using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRouteNavigator::CSHkAiPathFollowingBehaviorInterfaceImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjRouteNavigator::CSHkAiPathFollowingBehaviorInterfaceImpl", Vtable = 0x294A9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSHkAiPathFollowingBehaviorInterfaceImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +1FC (Float32); passed as rcx to 5C0680.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
