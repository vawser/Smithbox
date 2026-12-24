using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTaskGroupImp. The task groups that make up a frame</summary>
[GameClass("CS::CSTaskGroupImp", Vtable = 0x2C06F60, Size = 0x550)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x550)]
public unsafe struct CSTaskGroupImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Pointer to each task group, by group id 0 to 168: 0 FrameBegin, 7 SystemStep, 10 GameFlowStep, 25 EventMan, 74 HavokBehavior, 131 CameraStep, 145 GraphicsStep, 153 DrawStep, 161 FileStep, 164 Flip, 168 FrameEnd</summary>
    [FieldOffset(0x8)]
    [Source("look-up checks the id against 168 and indexes it; names come from the table FrameBegin to FrameEnd")]
    public fixed ulong TaskGroups[169];
}
