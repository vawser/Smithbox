using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ComManipulator. Lets the AI control a character.</summary>
[GameClass("CS::ComManipulator", Vtable = 0x37DB7F0, Size = 0x3C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C0)]
public unsafe struct ComManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>The object that runs the AI of the character.</summary>
    [FieldOffset(0x1A0)]
    [Source("713260 takes it from the AI manager's pool, 713B30 and 713C30 do nothing without it")]
    public CSAiThink* AiThink;

    /// <summary>Gives the AI its view of the character: position, rotation, state.</summary>
    [FieldOffset(0x1A8)]
    [Source("713260 sets up the AI with it")]
    public CSAiThinkOwner AiThinkOwner;

    /// <summary>Not named yet. Seen: address passed as rcx to 957260; address passed as rdx to 9581F0; address passed as rdx to 958210.</summary>
    [FieldOffset(0x1C0)]
    public uint Unk_1C0;

    [FieldOffset(0x1C4)]
    public uint Unk_1C4;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x1D0)]
    public nint TargetAccessorBase;

    /// <summary>Not named yet. Seen: address passed as rdx to 712240; used in shufps with CS::ComManipulator+220; shufps CS::ComManipulator+220.</summary>
    [FieldOffset(0x220)]
    public Vector4 Unk_220;

    [FieldOffset(0x230)]
    public Vector4 Unk_230;

    /// <summary>Not named yet. Seen: compared with 2; compared with 0; address passed as rcx to 667ECB2.</summary>
    [FieldOffset(0x240)]
    public byte Unk_240;

    /// <summary>Not named yet. Seen: returned by 714000 virtual CS::ComManipulator[168]; copied to another object.</summary>
    [FieldOffset(0x244)]
    public float Unk_244;

    /// <summary>Not named yet. Seen: returned by 714010 virtual CS::ComManipulator[170]; copied to another object.</summary>
    [FieldOffset(0x248)]
    public float Unk_248;

    /// <summary>Not named yet. Seen: passed as xmm0 to 7456E0; passed as xmm0 to 73CA80; shufps CS::ComManipulator+250.</summary>
    [FieldOffset(0x250)]
    public Vector4 Unk_250;

    /// <summary>Not named yet. Seen: used in shufps with CS::ComManipulator+260; shufps CS::ComManipulator+260; used in mulss with CS::ComManipulator+260.</summary>
    [FieldOffset(0x260)]
    public Vector4 Unk_260;

    /// <summary>Not named yet. Seen: used in shufps with CS::ComManipulator+270; shufps CS::ComManipulator+270.</summary>
    [FieldOffset(0x270)]
    public Vector4 Unk_270;

    /// <summary>Not named yet. Seen: shufps CS::ComManipulator+280; used in shufps with CS::ComManipulator+280.</summary>
    [FieldOffset(0x280)]
    public Vector4 Unk_280;

    /// <summary>Not named yet. Seen: passed as xmm2 to 2ACC20; passed as xmm0 to 2ACC20.</summary>
    [FieldOffset(0x294)]
    public float Unk_294;

    /// <summary>Not named yet. Seen: shufps CS::ComManipulator+2B0; used in shufps with CS::ComManipulator+2B0.</summary>
    [FieldOffset(0x2B0)]
    public Vector4 Unk_2B0;

    /// <summary>Not named yet. Seen: returned by 713FA0 virtual CS::ComManipulator[188]; copied to another object.</summary>
    [FieldOffset(0x2C0)]
    public Vector4 Unk_2C0;

    /// <summary>Not named yet. Seen: compared with 80000000h; passed as rdx to 710A40.</summary>
    [FieldOffset(0x2D0)]
    public uint Unk_2D0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2D8)]
    public byte Unk_2D8;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33430.</summary>
    [FieldOffset(0x2D9)]
    public byte Unk_2D9;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionRequestModule+33431.</summary>
    [FieldOffset(0x2DA)]
    public byte Unk_2DA;

    /// <summary>Not named yet. Seen: compared with 2; compared with 0.</summary>
    [FieldOffset(0x2DB)]
    public byte Unk_2DB;

    /// <summary>Not named yet. Seen: passed as rdx to 51F7C0; tested for 0; set to 0.</summary>
    [FieldOffset(0x360)]
    public byte Unk_360;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x361)]
    public byte Unk_361;

    /// <summary>Not named yet. Seen: set to the result of 740FB0.</summary>
    [FieldOffset(0x362)]
    public byte Unk_362;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x363)]
    public byte Unk_363;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x364)]
    public ushort Unk_364;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::ComManipulator+370); address passed as rdx to 2FFC30.</summary>
    [FieldOffset(0x370)]
    public Vector4 Unk_370;

    /// <summary>Not named yet. Seen: passed as rdx to 604D131; set through 712FB0 to CS::ChrIns+3B8, by B6E830; set through 712FB0 to CS::ReplayEnemyIns+3B8 (CS::ReplayEnemyIns+3B8*), by 949BB0.</summary>
    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>Handle of the character the AI controls.</summary>
    [FieldOffset(0x388)]
    [Source("713260 asks the AI manager for a CSAiThink with it")]
    public long CharacterHandle;

    /// <summary>Map ID the AI is made for.</summary>
    [FieldOffset(0x390)]
    [Source("713260 passes it with CharacterHandle")]
    public int MapId;

    /// <summary>NpcParam row for the AI.</summary>
    [FieldOffset(0x394)]
    [Source("713260 sets up the AI with it")]
    public int NpcParamId;

    /// <summary>NpcThinkParam row for the AI.</summary>
    [FieldOffset(0x398)]
    [Source("713260 sets up the AI with it")]
    public int NpcThinkParamId;

    /// <summary>Not named yet. Seen: address passed as r8 to 70DE10.</summary>
    [FieldOffset(0x3B0)]
    public Vector4 Unk_3B0;
}
