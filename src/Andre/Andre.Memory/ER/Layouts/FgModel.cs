using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FgModel</summary>
[GameClass("CS::FgModel", Vtable = 0x29D42C0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FgModel
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Points to a CS::CSFgFgIns</summary>
    [FieldOffset(0x18)] public nint FgFgIns;
}
