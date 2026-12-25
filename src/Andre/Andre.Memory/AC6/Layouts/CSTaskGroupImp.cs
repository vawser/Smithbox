using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTaskGroupImp. The task groups that make up a frame</summary>
[GameClass("CS::CSTaskGroupImp", Vtable = 0x3B8C400, Size = 0x520)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x520)]
public unsafe struct CSTaskGroupImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Pointer to each task group, by group id, among them: 0 FrameBegin, 8 SystemStep, 9 FileStep, 11 PadStep, 12 GameFlowStep, 30 EventMan, 62 ChrIns_AILogic, 71 ChrBehavior, 77 ChrIns_HavokProxy, 104 CameraStep, 107 SoundStep, 113 ChrIns_UpdateDraw, 124 MenuMan, 139 GraphicsStep, 150 DrawStep, 159 Flip, 162 FrameEnd; the numbers don't give the order in the frame and aren't those of Elden Ring</summary>
    [FieldOffset(0x8)]
    [Source("constructor 17CB890 stores the group of each id from 0 to 162; 17CBDD0 registers the names from a table of ids and names, FrameBegin to FrameEnd")]
    public fixed ulong TaskGroups[163];
}
