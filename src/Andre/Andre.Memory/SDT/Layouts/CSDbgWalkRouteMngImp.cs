using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgWalkRouteMngImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSDbgWalkRouteMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSDbgWalkRouteMngImp
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
