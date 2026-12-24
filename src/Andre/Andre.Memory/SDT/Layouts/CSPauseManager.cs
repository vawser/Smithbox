using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPauseManagerImp</summary>
[GameClass("NS_SPRJ::CSPauseManagerImp", Vtable = 0x2BBEBB8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSPauseManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public CSPauseInsBase* PauseInsBase;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
