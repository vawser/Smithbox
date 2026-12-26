using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkAiSilhouetteGeneratorHelper. Makes the silhouettes of moving physics bodies, so that the navmesh is cut where they are</summary>
[GameClass("NS_SPRJ::CSHkAiSilhouetteGeneratorHelper", Vtable = 0x2B701F0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSHkAiSilhouetteGeneratorHelper
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The listener it works for</summary>
    [FieldOffset(0x8)]
    [Source("constructor FE07D0 stores it")]
    public SprjHkAiPhysicsProxyListener* Listener;

    /// <summary>Allocator of WaitingBodies</summary>
    [FieldOffset(0x18)]
    [Source("vector that FE0C30 adds to")]
    public nint WaitingBodiesAllocator;

    /// <summary>Start of the list of bodies that wait for a silhouette</summary>
    [FieldOffset(0x20)]
    [Source("FE0C30 adds entries of 8 bytes, starting with the body ID")]
    public nint WaitingBodiesBegin;

    /// <summary>End of the list of waiting bodies</summary>
    [FieldOffset(0x28)]
    [Source("FE0C30 moves it on")]
    public nint WaitingBodiesEnd;

    /// <summary>End of the memory of the list</summary>
    [FieldOffset(0x30)]
    [Source("FE0C30 enlarges the list when the end reaches it")]
    public nint WaitingBodiesCapacityEnd;

    /// <summary>Threads that make the silhouettes</summary>
    [FieldOffset(0x38)]
    [Source("constructor FE07D0 creates it")]
    public CSEzWork* Worker;
}
