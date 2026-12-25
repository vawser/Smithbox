using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzTask,*&gt;. A task that calls a member function of its owner on every update.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzTask,*>", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzUpdateTask_CSEzTask
{
    /// <summary>The object that runs the task.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 3C08F0 sets it to the CSNetManImp it builds")]
    public nint Owner;

    /// <summary>Member function the task calls.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 3C08F0 stores the update 3C1870; run function 3C1230 jumps to it with Owner")]
    public nint Function;
}
