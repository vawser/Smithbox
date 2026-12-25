using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDbgSignboardMngImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDbgSignboardMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSDbgSignboardMngImp
{
    /// <summary>Not named yet. Seen: compared with CS::CSDbgSignboardMngImp+10; points to an object: reads its +10 (Packed128_Float32); points to an object: reads its +0 (UInt32).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with CS::CSDbgSignboardMngImp+8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rdx to 16D28E5; tested for 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
