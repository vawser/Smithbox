using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRideNode. Riding state of a rider or a mount</summary>
[GameClass("CS::CSRideNode", Vtable = 0x2A3F458, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSRideNode
{
    [FieldOffset(0x0)]
    public CSPairAnimNode Base;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x50)]
    [Source("state machine 500 騎乗中か")]
    public uint RideState;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;

    /// <summary>RideParam row that joins the rider and the mount</summary>
    [FieldOffset(0x60)]
    [Source("function 478A50 looks up RideParam with it and stores it in both halves")]
    public int RideParamId;

    [FieldOffset(0x64)]
    public uint Unk_64;

    /// <summary>Dummy poly of the mount the rider is placed on; -1 when unset</summary>
    [FieldOffset(0x68)]
    [Source("function 478A50 copies RideParam.defAdjustDmyId")]
    public int MountDummyPolyId;

    /// <summary>Animation played when getting on; -1 when unset</summary>
    [FieldOffset(0x6C)]
    [Source("function 478A50 copies RideParam.atkChrAnimId for the rider and defChrAnimId for the mount")]
    public int MountingAnimId;

    [FieldOffset(0x71)]
    public byte Unk_71;
}
