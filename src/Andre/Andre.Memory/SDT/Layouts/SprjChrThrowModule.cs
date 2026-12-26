using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrThrowModule. Deathblows, grabs and other paired animations</summary>
[GameClass("NS_SPRJ::SprjChrThrowModule", Vtable = 0x2A8E8B0, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct SprjChrThrowModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Throw state of the character. Its byte at 18 is the state; 6 is killed by the throw.</summary>
    [FieldOffset(0x10)]
    [Source("BDFB70 returns it; BE16A0 sets its state, BE0930 asks whether it is in a throw")]
    public CSThrowNode* ThrowNode;

    /// <summary>Position the throw moves the character to.</summary>
    [FieldOffset(0x20)]
    [Source("BE1660 stores it; BE1D90 moves the character there")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the throw turns the character to.</summary>
    [FieldOffset(0x40)]
    [Source("BE1660 stores it; BE1D90 turns the character to it")]
    public Vector4 TargetRotation;

    /// <summary>TargetPosition and TargetRotation are to be used.</summary>
    [FieldOffset(0x60)]
    [Source("BE1660 sets it, BE1D90 clears it when done")]
    public bool IsPositionRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x62)]
    public byte Unk_62;

    /// <summary>The event that starts the throw is sent in this frame.</summary>
    [FieldOffset(0x63)]
    [Source("BE15A0 sets it on both characters when a throw starts, BE1B10 clears it in the next update; HKS env 3031 IsThrowEventFrame")]
    public bool IsThrowEventFrame;

    /// <summary>0 none, 1 throws, 2 is thrown.</summary>
    [FieldOffset(0x64)]
    [Source("BE1470 sets 1 on the one who throws, BE14A0 sets 2 on the one who is thrown; BE16B0 sets 0")]
    public int ThrowRole;

    /// <summary>Number that says which kinds of throw the animation lets the character start. 0 leaves it to AttackerThrowStateByScript, but during a throw it allows none.</summary>
    [FieldOffset(0x78)]
    [Source("time act event stores it (B59170), 7DF060 sets 0 each update; BE3520 looks it up with ThrowKindParam.throwKindCategory in the table of BE0950; debug text \"投げ可能状態ID（投げ側）\" (BE2070)")]
    public byte AttackerThrowStateByAnim;

    /// <summary>Number that says which kinds of throw the behaviour script lets the character start; 0 is none.</summary>
    [FieldOffset(0x79)]
    [Source("HKS act 160 SetThrowPossibilityState_Attacker stores its number, 7DF060 sets 0 each update; BE3520 uses it when AttackerThrowStateByAnim is 0")]
    public byte AttackerThrowStateByScript;

    /// <summary>Number that says which kinds of throw can be done to the character during the animation. 0 leaves it to DefenderThrowStateByScript, but during a throw it allows none.</summary>
    [FieldOffset(0x7A)]
    [Source("time act event stores it (B59170), 7DF060 sets 0 each update; BE3810 looks it up with ThrowKindParam.throwKindCategory in the table of BE0A40; debug text \"投げ可能状態ID（受け側）\" (BE2070)")]
    public byte DefenderThrowStateByAnim;

    /// <summary>Number that says which kinds of throw the behaviour script lets others do to the character; 0 is none.</summary>
    [FieldOffset(0x7B)]
    [Source("HKS act 161 SetThrowPossibilityState_Defender stores its number, 7DF060 sets 0 each update; BE3810 uses it when DefenderThrowStateByAnim is 0")]
    public byte DefenderThrowStateByScript;

    /// <summary>Number added to choose another set of throws.</summary>
    [FieldOffset(0x7C)]
    [Source("debug menu BDFD40; BE1B50 takes it from OverwriteThrowChangeId or the character")]
    public int ThrowChangeId;

    /// <summary>Not named yet. Seen: set to the result of BDCCA0; passed as rcx to BDCD10; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x80)]
    public nint Unk_80;

    /// <summary>Debug: used instead of the character's number; -1 none.</summary>
    [FieldOffset(0xE4)]
    [Source("debug menu BDFD40; BE1B50")]
    public int OverwriteThrowChangeId;

    /// <summary>Debug: throw whose checks are printed.</summary>
    [FieldOffset(0xE8)]
    [Source("debug text \"OutputLogThrowId\" (BDFD40); BDE1C0")]
    public int LogThrowId;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to BE4200.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: set to the result of BE4340; set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;
}
