using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrPhysicsModule. Position, collision capsule, gravity and ground contact of the character</summary>
[GameClass("CS::CSChrPhysicsModule", Vtable = 0x3821ED8, Size = 0x720)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x720)]
public unsafe struct CSChrPhysicsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character, as the map touch test keeps it.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 58CCFF6 of the CSChrPhysicsMapHitEvent at 10 stores the character at 8 of it; 8CA040 starts the map touch test with that block")]
    public ChrIns* TouchOwner;

    /// <summary>Not named yet. Seen: passed as xmm1 to 8D3477; copied to another object.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: compared with 0; returned by 8C3B10; passed as xmm0 to 8D3477.</summary>
    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    /// <summary>Not named yet. Seen: returned by 8C8FE0 virtual CS::CSChrPhysicsModule[80]; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Rotation of the character.</summary>
    [FieldOffset(0x50)]
    [Source("teleport 8CA1D0 converts the target's angles and stores them here; 8CA610 stores a new rotation")]
    public Quaternion Rotation;

    /// <summary>Position of the character (at its feet), in physics world space.</summary>
    [FieldOffset(0x60)]
    [Source("8C6060 stores the new position here; 8CA040 hands it to both proxies")]
    public Vector4 Position;

    /// <summary>Position before the move of the current update, in physics world space.</summary>
    [FieldOffset(0x70)]
    [Source("8CC4F0 copies Position into it in each update before 8CBCB0 moves the character; the forced move 8C6060 and the teleport 8CA1D0 set both to the same")]
    public Vector4 PreviousPosition;

    /// <summary>On the ground, or not subject to gravity. False means that the character is in the air.</summary>
    [FieldOffset(0x82)]
    [Source("8D7B00 (full move) and 8D25A0 (simple move) set it from the ground test, 8D0990 clears it, 8CBF70 sets it when gravity is off; 8CB170 lets AirTime run while it is off")]
    public bool IsSupported;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x84)]
    public ushort Unk_84;

    /// <summary>Havok capsule that moves through the world and collides with it.</summary>
    [FieldOffset(0xE0)]
    [Source("8C67D0 creates it; 8CA040 places it at Position and gives it ProxyListener")]
    public CsChrProxy* CharacterProxy;

    /// <summary>Second Havok capsule of the character, of another size.</summary>
    [FieldOffset(0xE8)]
    [Source("8CA040 calls the same functions on it as on CharacterProxy; 8C8A40 picks one of both by their size")]
    public nint SecondCharacterProxy;

    /// <summary>
    /// Receives the contacts of the character proxies.<br/>
    /// Points to a hknpCharacterProxyListener<br/>
    /// </summary>
    [FieldOffset(0xF0)]
    [Source("8CA040 creates it (1477100) and gives it to both proxies")]
    public nint ProxyListener;

    /// <summary>
    /// Collision shape of the capsule.<br/>
    /// Points to a hknpCapsuleShape<br/>
    /// </summary>
    [FieldOffset(0xF8)]
    [Source("rebuilt by 8D1270 from CapsuleHeight and CapsuleRadius")]
    public nint CapsuleShape;

    /// <summary>
    /// Shape that is cast down to find the ground.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0x108)]
    [Source("8C67D0 and 8C9310 cast it; 8D0AE0 creates it")]
    public nint GroundTestShape;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>The character is moved by the simple proxy move, without full collision.</summary>
    [FieldOffset(0x128)]
    [Source("8CB170 works it out in each update and then picks UpdateMode 3 in place of 2")]
    public bool UsesSimpleMove;

    [FieldOffset(0x130)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Height in metres the character is lifted by for the move, so that it climbs steps up to that height.</summary>
    [FieldOffset(0x184)]
    [Source("8D2E90 lifts the character by it before the move, limited by an upward cast (8D0510), and 8D7B00 casts back down from there; the constructor sets 1.5, setup 8C9090 stores the character's own")]
    public float StepUpHeight;

    /// <summary>Replaces StepUpHeight for one update; -1 is off.</summary>
    [FieldOffset(0x188)]
    [Source("8D2E90 and 8C9310 take it instead of StepUpHeight when it isn't negative; 8CC120 sets it back to -1")]
    public float StepUpHeightOverride;

    /// <summary>Height correction in metres that puts the feet on the ground after the move; negative is down.</summary>
    [FieldOffset(0x18C)]
    [Source("8D7B00 stores the height between the moved character and the ground, or takes the lift back when there is no ground; 8D2D70 adds it to the height of the proxies")]
    public float GroundOffset;

    /// <summary>Position the full move of this update led to, in physics world space, before GroundOffset is added.</summary>
    [FieldOffset(0x1B0)]
    [Source("8D28C0 reads the place of the proxy after its move and stores it without the lift; 8D7B00 tests the ground there, 8D2D70 adds GroundOffset and puts the proxies there")]
    public Vector4 MovedPosition;

    /// <summary>Last position before the character left the ground.</summary>
    [FieldOffset(0x1E0)]
    [Source("8CB170 copies Position into it while the character is on the ground")]
    public Vector4 FallStartPosition;

    /// <summary>Highest point since the character left the ground, from which the fall is measured.</summary>
    [FieldOffset(0x1F0)]
    [Source("8CB170 sets it to the height on the ground and in the air keeps the larger of both; 88E490 reads it for the fall height")]
    public float FallStartHeight;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1F4)]
    public byte Unk_1F4;

    /// <summary>Speed in metres per second added to the character's own for one update.</summary>
    [FieldOffset(0x200)]
    [Source("8C5E60 and 8C5EC0 add to it and set 1F4; 8CC120 hands it to the movement module when 1F4 is set and clears it")]
    public Vector4 ExtraVelocity;

    /// <summary>Turning speed in radians per second added for one update. Only the Y part is used.</summary>
    [FieldOffset(0x210)]
    [Source("turn step 8D6C30 multiplies the Y part by the frame time and turns the character by it; 8D8360 clears it")]
    public Vector4 ExtraTurnVelocity;

    /// <summary>How far the object under the character moves in this update, in metres.</summary>
    [FieldOffset(0x220)]
    [Source("754900 works out the speed of the object under the character, multiplies it by the frame time and stores it (8CA4C0); 8D7B00 widens the ground test by its height")]
    public Vector4 GroundMove;

    /// <summary>How far the object under the character turns in this update, in radians.</summary>
    [FieldOffset(0x230)]
    [Source("754900 stores it together with GroundMove (8CA4C0); turn step 8D6C30 turns the character by the Y part")]
    public Vector4 GroundTurn;

    /// <summary>How long the character has been in the air, in seconds.</summary>
    [FieldOffset(0x240)]
    [Source("8CB170 adds the frame time while IsSupported is off and sets it to 0 on the ground; 88E5C0 compares it with a limit")]
    public float AirTime;

    /// <summary>Seconds without ground under the feet, as the falling test counts them.</summary>
    [FieldOffset(0x248)]
    [Source("8CBF70 adds the frame time unless the character stands on the ground; 88E560 with UsesSimpleMove needs 1 second of it before the character counts as falling")]
    public float FallCheckTime;

    /// <summary>Not named yet. Seen: passed as xmm1 to 8CEDC0; passed as xmm0 to 8CEDC0; set to BF800000h.</summary>
    [FieldOffset(0x254)]
    public float Unk_254;

    /// <summary>The first collision filter as the setup gave it.</summary>
    [FieldOffset(0x264)]
    [Source("setup 8C9090 stores it from the setup block")]
    public uint SetupCollisionFilter;

    /// <summary>Gravity is off for this update.</summary>
    [FieldOffset(0x275)]
    [Source("inferred: time act event 0 type 27 sets it (76F970), throws set it too (8F7600); 8D39C0 uses it once and clears it")]
    public bool IsGravityOffByAnim;

    /// <summary>The current animation has event 0 type 38 on.</summary>
    [FieldOffset(0x279)]
    [Source("time act event 0 type 38 sets it; 8CB170 and 8D39C0 test it")]
    public bool IsAnimFlag38;

    /// <summary>Not named yet. Seen: passed as r9 to 8CEDC0; set through 8CA310 to 0, by 8E7E10; set through 8CA310 to 1, by 8E7090.</summary>
    [FieldOffset(0x27B)]
    public byte Unk_27B;

    /// <summary>The next update runs in full although the character doesn't move.</summary>
    [FieldOffset(0x27F)]
    [Source("8C6060, 8CA1D0 and 8D60E0 set it with a new position, 8CB170 clears it")]
    public bool IsMoveForced;

    [FieldOffset(0x288)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_288;

    /// <summary>Transform of the object the character stands on, in physics world space.</summary>
    [FieldOffset(0x2B0)]
    [Source("8E02C0 stores the transform of the body the ground test hit; 8C62A0 and 754900 read it; 8D0990 copies it to 330 when the character leaves the ground")]
    public Matrix4x4 GroundTransform;

    /// <summary>Handle of the map object or map piece the character stands on; -1 is none.</summary>
    [FieldOffset(0x300)]
    [Source("8D28C0 looks the object up unless it is -1")]
    public ulong GroundInsHandle;

    [FieldOffset(0x320)]
    public CSHitFloorInfo HitFloorInfo;

    [FieldOffset(0x3A0)]
    public CSHitFloorInfo HitFloorInfo_3A0;

    /// <summary>vtable of an embedded CS::CSSlopeCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x420)]
    public nint SlopeCtrl;

    [FieldOffset(0x440)]
    public CSHitWallInfo HitWallInfo;

    /// <summary>Position the character was set up at.</summary>
    [FieldOffset(0x500)]
    [Source("setup 8C9090 copies the setup block here; 8D0D70 creates the proxy at it")]
    public Vector4 SetupPosition;

    /// <summary>Rotation the character was set up with, as angles in radians.</summary>
    [FieldOffset(0x510)]
    [Source("setup 8C9090 copies the setup block here; 8D0D70 creates the proxy with it")]
    public Vector4 SetupAngles;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x520)]
    public ulong Unk_520;

    /// <summary>Not named yet. Seen: returned by 8C7CF0; passed as xmm0 to 835A20; passed as xmm0 to 8C7D00.</summary>
    [FieldOffset(0x528)]
    public ulong Unk_528;

    /// <summary>Not named yet. Seen: returned by 8C7D00; passed as r8 to 14B2260; passed as r9 to 8DD2C0.</summary>
    [FieldOffset(0x534)]
    public uint Unk_534;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1488350; set to 0.</summary>
    [FieldOffset(0x550)]
    public float Unk_550;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 1 tested; bits 2 tested.</summary>
    [FieldOffset(0x554)]
    public byte Unk_554;

    /// <summary>Not named yet. Seen: bits 1 tested; and FEh.</summary>
    [FieldOffset(0x555)]
    public byte Unk_555;

    /// <summary>Height of CharacterProxy, with the round ends.</summary>
    [FieldOffset(0x560)]
    [Source("getter 8C7C20; 8D0D70 builds CharacterProxy with it")]
    public float ProxyHeight;

    /// <summary>Radius of CharacterProxy.</summary>
    [FieldOffset(0x564)]
    [Source("getter 8C7C30; 8D0D70 builds CharacterProxy with it")]
    public float ProxyRadius;

    /// <summary>Collision filter of CharacterProxy.</summary>
    [FieldOffset(0x568)]
    [Source("8CA78C sets it with CapsuleFilter; 8D37C0 and 8D0D70 give it to the proxy")]
    public uint ProxyFilter;

    /// <summary>Height of the collision capsule and of SecondCharacterProxy, with the round ends.</summary>
    [FieldOffset(0x56C)]
    [Source("getter 8C83A0; 8D0D70 compares it with ProxyHeight and makes the second proxy when it differs")]
    public float CapsuleHeight;

    /// <summary>Radius of the collision capsule and of SecondCharacterProxy.</summary>
    [FieldOffset(0x570)]
    [Source("getter 8C83B0; 8D0AE0 builds the capsule from it, 8D0D70 the second proxy")]
    public float CapsuleRadius;

    /// <summary>Collision filter of SecondCharacterProxy.</summary>
    [FieldOffset(0x574)]
    [Source("8CA78C sets it with ProxyFilter; 8D37C0 gives it to the second proxy")]
    public uint CapsuleFilter;

    /// <summary>Not named yet. Seen: set to the result of 9660C0; compared with a calculation with the result of 9660C0; set to 1f.</summary>
    [FieldOffset(0x578)]
    public float Unk_578;

    [FieldOffset(0x580)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_580;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x5A0)]
    public ulong Unk_5A0;

    /// <summary>How the character moves in this update: 1 not at all, 2 with full collision, 3 with the simple proxy move, 4 and 5 with the ground test only.</summary>
    [FieldOffset(0x5C0)]
    [Source("8CB170 picks it: 1 when the proxy is asleep or nothing is to be done, 4 without full collision, 2 or 3 (UsesSimpleMove); 8D60E0 stores 5; 8CBCB0 and 8CBF70 go by it, 8CC120 clears it")]
    public int UpdateMode;

    /// <summary>Time step of the current update.</summary>
    [FieldOffset(0x5C8)]
    [Source("8CA040 creates it; 8CBF70 and 8D28C0 read the frame time at 8 of it")]
    public nint UpdateTime;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x5D0)]
    public ulong Unk_5D0;

    /// <summary>Not named yet. Seen: compared with CS::CSChrPhysicsModule+5E0; points to an object: reads its +0 (UInt32); add 4.</summary>
    [FieldOffset(0x5D8)]
    public ulong Unk_5D8;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSChrPhysicsModule+5D8; compared with CS::CSChrPhysicsModule+5D8; set to 0.</summary>
    [FieldOffset(0x5E0)]
    public ulong Unk_5E0;

    /// <summary>Not named yet. Seen: set to the result of 95D6A0; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x6C0)]
    public ulong Unk_6C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Packed128_Float32); returned by 8C7DE0; passed as xmm0 to 7435F0.</summary>
    [FieldOffset(0x6D0)]
    public Vector4 Unk_6D0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x6E0)]
    public ulong Unk_6E0;

    /// <summary>Not named yet. Seen: compared with the result of 8E00D0; set to 18h.</summary>
    [FieldOffset(0x6EC)]
    public uint Unk_6EC;

    /// <summary>Not named yet. Seen: set to the result of D894F0; addss CS::CSChrPhysicsModule+64 Position+4.</summary>
    [FieldOffset(0x6F0)]
    public float Unk_6F0;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 8DD260; passed as rcx to 8D9510.</summary>
    [FieldOffset(0x6F8)]
    public ulong Unk_6F8;
}
