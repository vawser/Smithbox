using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSDbgSignboardMng. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSDbgSignboardMng")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4)]
public unsafe struct CSDbgSignboardMng
{
    [FieldOffset(0x0)]
    public uint Unk_0;
}
