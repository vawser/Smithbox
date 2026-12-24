using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetworkViewModel</summary>
[GameClass("CS::NetworkViewModel", Vtable = 0x2C48D18, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetworkViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;
}
