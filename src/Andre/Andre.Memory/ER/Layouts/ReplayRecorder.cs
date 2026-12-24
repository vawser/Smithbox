using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayRecorder</summary>
[GameClass("CS::ReplayRecorder", Vtable = 0x2A4CA40, Size = 0x860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x860)]
public unsafe struct ReplayRecorder
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public float Unk_48;
    [FieldOffset(0x5C)] public uint Unk_5C;
    [FieldOffset(0x2C0)] public NetPackingVector_BehaviorStateSyncInfo_unsigned_char NetPackingVector_BehaviorStateSyncInfo_unsigned_char;
    [FieldOffset(0x6B0)] public NetPackingVector_BehaviorStateSyncInfo_unsigned_char NetPackingVector_BehaviorStateSyncInfo_unsigned_char_6B0;
    [FieldOffset(0x851)] public byte Unk_851;
}
