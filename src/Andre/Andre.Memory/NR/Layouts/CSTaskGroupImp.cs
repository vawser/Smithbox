using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTaskGroupImp. The task groups that make up a frame</summary>
[GameClass("CS::CSTaskGroupImp", Vtable = 0x2CDF868, Size = 0x4E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4E8)]
public unsafe struct CSTaskGroupImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Pointer to each task group, by group id: 0 FrameBegin, 7 SystemStep, 9 PadStep, 10 GameFlowStep, 25 EventMan, 62 HavokBehavior, 91 CameraStep, 94 SoundStep, 130 GraphicsStep, 137 DrawStep, 149 FileStep, 150 Flip, 154 FrameEnd, 155 Dummy; not the numbers of Elden Ring</summary>
    [FieldOffset(0x8)]
    [Source("constructor FEC930 fills 156 entries in order; ids and names come from the table of 32-byte rows at 2CDF8E0, all named here read from it")]
    public fixed ulong TaskGroups[156];
}
