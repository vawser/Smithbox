using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrRideModule. Riding: the mount of a rider, or the rider of a mount</summary>
[GameClass("CS::CSChrRideModule", Vtable = 0x3824A50, Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct CSChrRideModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public CSRideNode* RideNode;

    /// <summary>Mount the character could get on.</summary>
    [FieldOffset(0x18)]
    [Source("8E5AA0 hands the address of this member and of the next to the search")]
    public ChrIns* RideTarget;

    /// <summary>RideParam row for RideTarget.</summary>
    [FieldOffset(0x20)]
    [Source("the constructor 8E4340 sets it to -1; 8E5AA0 has it filled together with RideTarget")]
    public int RideParamId;

    /// <summary>On a mount: handle of the character that has reserved it; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("8E4B90 refuses another one while it isn't -1; 8E5C60 looks the character up with it and clears it when it is gone")]
    public ulong ReservedRiderHandle;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;

    /// <summary>Transform that stands for the character while it rides.</summary>
    [FieldOffset(0x40)]
    [Source("8E5C60 copies the transform of the partner's body here in each update (73D4F0)")]
    public Matrix4x4 RideTransform;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt8); set to 0.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: compared with 3Fh; is an index into a table at CS::CSChrRideModule+188; passed as r8 to 2DBBA0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Not named yet. Seen: compared with 10h; compared with 3Fh; set to 0.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>Not named yet. Seen: add a calculation with CS::CSChrRideModule+1C8; set to 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;
}
