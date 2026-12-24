using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TrainingAreaViewModel</summary>
[GameClass("CS::TrainingAreaViewModel", Vtable = 0x2C49E58, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct TrainingAreaViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;
}
