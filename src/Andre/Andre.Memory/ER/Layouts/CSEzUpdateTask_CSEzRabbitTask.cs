using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,*&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,*>", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask
{
    /// <summary>Object the task works for</summary>
    [FieldOffset(0x20)]
    [Source("constructor of CS::WorldChrManImp 504D20 stores the manager here in every task of this type")]
    public nint Owner;

    /// <summary>Function of the owner that the task runs</summary>
    [FieldOffset(0x28)]
    [Source("constructor of CS::WorldChrManImp 504D20 stores the function to run here")]
    public nint Function;
}
