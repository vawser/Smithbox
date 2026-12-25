using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NetworkManipulator. Moves another player's character by the states that their game sends</summary>
[GameClass("CS::NetworkManipulator", Vtable = 0x37DDAB0, Size = 0x3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct NetworkManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Not named yet. Seen: set to a new object of 70h bytes; compared with 0; points to an object: reads its +30 (Float64).</summary>
    [FieldOffset(0x1A0)]
    public NetworkManipulator_1A0* Unk_1A0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; points to an object: reads its +8 (UInt16); passed as rcx to 953040.</summary>
    [FieldOffset(0x1A8)]
    public NetworkManipulator_1A8* Unk_1A8;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to 953330; tested for 0.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: set to the result of 2923280; compared with 0; set to 0.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: set to the result of 952200; passed as rcx to 952A20; passed as rcx to 1A3AF7.</summary>
    [FieldOffset(0x1C0)]
    public NetworkManipulator_1C0* Unk_1C0;

    /// <summary>Connection the states come from.</summary>
    [FieldOffset(0x1C8)]
    [Source("constructor 71C6D0 stores its argument; 71D480 asks it for the received packets by number")]
    public nint Session;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 0.</summary>
    [FieldOffset(0x1D0)]
    public byte Unk_1D0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1D1)]
    public byte Unk_1D1;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0x1E0)]
    [Source("71EA20 stores the received position; 71D480 takes the present position off it")]
    public Vector4 TargetPosition;

    /// <summary>TargetPosition of the last state.</summary>
    [FieldOffset(0x1F0)]
    [Source("71EA20 copies TargetPosition here before it stores the new one")]
    public Vector4 PreviousTargetPosition;

    /// <summary>Speed the other player's game sent.</summary>
    [FieldOffset(0x200)]
    [Source("71EA20 stores the received speed (952A90); 71D480 uses it when IsVelocitySynced is set")]
    public Vector3 SyncedVelocity;

    /// <summary>Rotation the character should have (radians).</summary>
    [FieldOffset(0x210)]
    [Source("71EA20 stores the received rotation (952940); getter 71D190")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0x220)]
    [Source("71EA20 divides the difference of the positions by the time; 71D480 moves the character with it and clears it after a jump")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation (radians).</summary>
    [FieldOffset(0x230)]
    [Source("71EA20 divides the difference of the rotations by the time")]
    public Vector4 TurnVelocity;

    /// <summary>Not named yet. Seen: used in addss with CS::NetworkManipulator+1E0 TargetPosition.</summary>
    [FieldOffset(0x240)]
    public Vector4 Unk_240;

    [FieldOffset(0x250)]
    public Vector4 Unk_250;

    /// <summary>Not named yet. Seen: returned by 71D0A0 virtual CS::NetworkManipulator[F0]; copied to another object.</summary>
    [FieldOffset(0x260)]
    public Vector4 Unk_260;

    /// <summary>Not named yet. Seen: returned by 71D300 virtual CS::NetworkManipulator[120]; set to 0.</summary>
    [FieldOffset(0x270)]
    public uint Unk_270;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x274)]
    public uint Unk_274;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x278)]
    public byte Unk_278;

    /// <summary>Not named yet. Seen: returned by 71D2F0 virtual CS::NetworkManipulator[240].</summary>
    [FieldOffset(0x279)]
    public byte Unk_279;

    /// <summary>Not named yet. Seen: used in subss with CS::NetworkManipulator+1A0+64; set to 0.</summary>
    [FieldOffset(0x27C)]
    public float Unk_27C;

    /// <summary>Not named yet. Seen: copied to CS::NetworkManipulator+284; changed by a calculation with itself (addss CS::NetworkManipulator+280); compared with 2f.</summary>
    [FieldOffset(0x280)]
    public float Unk_280;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::NetworkManipulator+28C); changed by a calculation with itself (addss CS::NetworkManipulator+29C); changed by a calculation with itself (addss CS::NetworkManipulator+2A4).</summary>
    [FieldOffset(0x284)]
    public float Unk_284;

    /// <summary>Not named yet. Seen: address passed as rcx to 306E660; used in addss with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x288)]
    public float Unk_288;

    /// <summary>Not named yet. Seen: nop; used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x28C)]
    public float Unk_28C;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x290)]
    public float Unk_290;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x294)]
    public float Unk_294;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x298)]
    public float Unk_298;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x29C)]
    public float Unk_29C;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x2A0)]
    public float Unk_2A0;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::NetworkManipulator+284.</summary>
    [FieldOffset(0x2A4)]
    public float Unk_2A4;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and 1Fh); is an index into a table at CS::ChrManipulator+0; set to 0.</summary>
    [FieldOffset(0x308)]
    public uint Unk_308;

    /// <summary>Not named yet. Seen: copied to CS::NetworkManipulator+284; set to 0.1f.</summary>
    [FieldOffset(0x30C)]
    public uint Unk_30C;

    /// <summary>Not named yet. Seen: returned by 71D180 virtual CS::NetworkManipulator[238]; set to 0.0167f.</summary>
    [FieldOffset(0x310)]
    public float Unk_310;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and 3); is an index into a table; set to 0.</summary>
    [FieldOffset(0x344)]
    public uint Unk_344;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::NetworkManipulator+348); passed as xmm1 to 73CA10; set to 0.</summary>
    [FieldOffset(0x348)]
    public float Unk_348;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x34C)]
    public byte Unk_34C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x350)]
    public float Unk_350;

    /// <summary>Factor for the time in which a wrong position is made up for.</summary>
    [FieldOffset(0x358)]
    [Source("constructor 71C6D0: NetworkParam.RemoteDeltaPosDelayGain, for spectators RemoteDeltaPosDelayGainAudience, at least 0.1")]
    public float DeltaPosDelayGain;

    /// <summary>Largest difference of position that is made up for by moving.</summary>
    [FieldOffset(0x35C)]
    [Source("constructor 71C6D0: NetworkParam.RemotePosDelta_Max")]
    public float PosDeltaMax;

    /// <summary>Not named yet. Seen: returned by 71D290 virtual CS::NetworkManipulator[1A8]; inc; set to 0.</summary>
    [FieldOffset(0x360)]
    public uint Unk_360;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::NetworkManipulator+364); compared with 0.5f; passed as xmm0 to 73CA10.</summary>
    [FieldOffset(0x364)]
    public float Unk_364;

    /// <summary>Not named yet. Seen: compared with 0; compared with 1; copied to another object.</summary>
    [FieldOffset(0x368)]
    public byte Unk_368;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x369)]
    public byte Unk_369;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x370)]
    public Vector4 Unk_370;

    /// <summary>The sent speed is used.</summary>
    [FieldOffset(0x380)]
    [Source("constructor 71C6D0 reads the property Game.Network.IsUseSyncVelPlayer")]
    public bool IsVelocitySynced;

    /// <summary>The movement is predicted between two states.</summary>
    [FieldOffset(0x381)]
    [Source("constructor 71C6D0 reads the property Game.Network.IsUseSyncPredictionMove; off for spectators")]
    public bool IsMovePredicted;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x382)]
    public ushort Unk_382;

    /// <summary>Not named yet. Seen: copied to CS::NetworkManipulator+388; tested for 0; set to -1.</summary>
    [FieldOffset(0x384)]
    public uint Unk_384;

    /// <summary>Not named yet. Seen: compared with 0; set to CS::NetworkManipulator+384; dec.</summary>
    [FieldOffset(0x388)]
    public uint Unk_388;

    /// <summary>Not named yet. Seen: copied to CS::NetworkManipulator+390; set to 1.</summary>
    [FieldOffset(0x38C)]
    public ulong Unk_38C;
}
