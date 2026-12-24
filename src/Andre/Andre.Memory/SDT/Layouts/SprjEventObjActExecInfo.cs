using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventObjActExecInfo</summary>
[GameClass("NS_SPRJ::SprjEventObjActExecInfo", Vtable = 0x2991FF8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventObjActExecInfo
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}
