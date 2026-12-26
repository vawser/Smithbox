using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDebugChrCreator. Debug: puts any character into the world</summary>
[GameClass("NS_SPRJ::CSDebugChrCreator", Vtable = 0x2A952A8, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct CSDebugChrCreator
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDebugChrCreator Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 6501E0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSDebugChrCreator+D0; compared with NS_SPRJ::CSDebugChrCreator+D0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::CSDebugChrCreator+C8; set to NS_SPRJ::CSDebugChrCreator+C8; sub NS_SPRJ::CSDebugChrCreator+C8.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Debug: NpcThinkParam row of the new character.</summary>
    [FieldOffset(0x114)]
    [Source("debug menu C0F3A0; starts as option AI.DefaultCreateNpcThinkParamId")]
    public int NpcThinkParamId;

    /// <summary>Debug: NpcParam row of the new character.</summary>
    [FieldOffset(0x118)]
    [Source("debug menu C0F3A0; starts as option AI.DefaultCreateNpcParamId")]
    public int NpcParamId;

    /// <summary>Debug: model number of the new character.</summary>
    [FieldOffset(0x1A0)]
    [Source("debug menu C0F3A0")]
    public int ChrId;

    /// <summary>Debug: distance from the player in metres.</summary>
    [FieldOffset(0x1A4)]
    [Source("debug menu C0F3A0 create length")]
    public float CreateDistance;

    /// <summary>Debug: height above the player in metres.</summary>
    [FieldOffset(0x1A8)]
    [Source("debug menu C0F3A0 create height")]
    public float CreateHeight;

    /// <summary>Debug: direction the character faces in degrees; 0 is the same as the player.</summary>
    [FieldOffset(0x1AC)]
    [Source("debug menu C0F3A0 create Angle")]
    public float CreateAngle;
}
