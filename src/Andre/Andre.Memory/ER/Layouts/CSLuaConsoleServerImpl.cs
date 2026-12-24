using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLuaConsoleServerImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLuaConsoleServerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSLuaConsoleServerImpl
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
