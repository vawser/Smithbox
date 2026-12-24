using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventScriptEventInfo</summary>
[GameClass("CS::CSEventScriptEventInfo", Vtable = 0x2A7A0F8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventScriptEventInfo
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
}
