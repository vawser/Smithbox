using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRideNode</summary>
[GameClass("CS::CSRideNode", Vtable = 0x2A3F458, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSRideNode
{
    [FieldOffset(0x0)] public CSPairAnimNode Base;
    [FieldOffset(0x50)] [Source("state machine 500 騎乗中か")] public uint RideState;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x71)] public byte Unk_71;
}
