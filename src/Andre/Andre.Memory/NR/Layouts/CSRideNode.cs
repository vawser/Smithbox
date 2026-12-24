using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRideNode</summary>
[GameClass("CS::CSRideNode", Vtable = 0x2C13EE0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSRideNode
{
    [FieldOffset(0x0)] public CSPairAnimNode Base;
    [FieldOffset(0x44)] public byte Unk_44;
    [FieldOffset(0x50)] [Source("state machine 500 騎乗中か")] public uint RideState;
    [FieldOffset(0x54)] public float Unk_54;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x5C)] public float Unk_5C;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x71)] public byte Unk_71;
}
