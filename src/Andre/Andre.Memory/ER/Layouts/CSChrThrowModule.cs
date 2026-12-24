using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrThrowModule</summary>
[GameClass("CS::CSChrThrowModule", Vtable = 0x2A404B8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrThrowModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Points to a CS::CSThrowNode</summary>
    [FieldOffset(0x10)] public nint ThrowNode;
}
