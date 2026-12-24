using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrTimeActModule</summary>
[GameClass("CS::CSChrTimeActModule", Vtable = 0x2A39680, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSChrTimeActModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Points to a CS::CSChrTaeAnimEvent</summary>
    [FieldOffset(0x18)] public nint ChrTaeAnimEvent;
}
