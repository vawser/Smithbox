using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDbgSignboardMngImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDbgSignboardMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSDbgSignboardMngImp
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
