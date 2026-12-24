using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrCliffWindModule</summary>
[GameClass("CS::CSChrCliffWindModule", Vtable = 0x2C10A08, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSChrCliffWindModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint FD4Time;

    [FieldOffset(0x68)]
    public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity;

    [FieldOffset(0x90)]
    public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity_90;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint FD4Time_F0;
}
