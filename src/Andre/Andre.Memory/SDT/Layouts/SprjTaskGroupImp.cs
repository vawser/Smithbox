using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTaskGroupImp. The task groups that make up a frame</summary>
[GameClass("NS_SPRJ::SprjTaskGroupImp", Vtable = 0x2BD8978, Size = 0x3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct SprjTaskGroupImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Pointer to each task group, by group id 0 to 114: 0 FrameBegin, 2 SystemStep, 7 GameFlowStep, 17 WorldChrMan_PrePhysics, 23 HavokBehavior, 63 SoundStep, 79 MenuMan, 83 CameraStep, 99 GraphicsStep, 106 DrawStep, 111 Flip, 114 FrameEnd</summary>
    [FieldOffset(0x8)]
    [Source("11DFAD0 fills 73h entries in a loop; 11E00E0 makes the groups from the table at 2BD8A50 that holds id, name and worker threads")]
    public fixed ulong TaskGroups[115];
}
