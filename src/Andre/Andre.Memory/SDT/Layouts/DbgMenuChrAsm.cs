using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DbgMenuChrAsm</summary>
[GameClass("NS_SPRJ::DbgMenuChrAsm", Vtable = 0x2A26698, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct DbgMenuChrAsm
{
    [FieldOffset(0x0)]
    public ChrAsm Base;
}
