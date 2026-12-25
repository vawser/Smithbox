using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitNoUpdateTask,*&gt;. A task that calls a member function of its owner.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitNoUpdateTask,*>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitNoUpdateTask
{
    /// <summary>The object that runs the task.</summary>
    [FieldOffset(0x20)]
    [Source("constructor A97150 sets it to the event it builds")]
    public nint Owner;

    /// <summary>Member function the task calls.</summary>
    [FieldOffset(0x28)]
    [Source("constructor A97150 stores the update A9A470")]
    public nint Function;
}
