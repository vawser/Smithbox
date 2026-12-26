using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrAsmModelIns. Model of a player-like character, put together from separate models of armour, weapons, hair and body</summary>
[GameClass("NS_SPRJ::CSChrAsmModelIns", Vtable = 0x2B2EBA8, Size = 0x3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct CSChrAsmModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Skeleton model that the parts are attached to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor E724D0 stores its argument; E74DE0 attaches the parts to it")]
    public SprjModelIns* BodyModel;

    /// <summary>Holder that the parts are drawn with; null while they aren't drawn.</summary>
    [FieldOffset(0x18)]
    [Source("E729F0 stores it and hands it to every part, E72DF0 clears it")]
    public nint DrawHolder;

    /// <summary>Meant as the face that the face parts take their shape from. Null in cutscenes.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: E74DE0 hands the pointer at 10 in it only to part 0 and parts 17 to 23; E73290 stores it, called only by the menu model FC4140 with CSMenuAsmModelRend 5E8, which was only seen to be null")]
    public nint FaceModel;

    /// <summary>Models of the parts, one for each slot of AsmModelRes; null when empty (pointers).</summary>
    [FieldOffset(0x30)]
    [Source("E74DE0 fills a slot; E73DD0 goes through all 30")]
    public fixed ulong PartModels[30];

    /// <summary>Finds the dummy points of the part in the same slot (pointers).</summary>
    [FieldOffset(0x120)]
    [Source("constructor E724D0 makes 30, the first is a CSFD4LocationChrAsmMdlDmypolyProxy; E72D10 picks one by part")]
    public fixed ulong PartDmypolyProxies[30];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to 23595A0.</summary>
    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    /// <summary>0 no weapon in hand, 1 one-handed, 2 left weapon in both hands, 3 right weapon in both hands.</summary>
    [FieldOffset(0x2D8)]
    [Source("constructor makes the same block as in ChrAsm (BF1460); E73850 copies it from there")]
    public int ArmStyle;

    /// <summary>Not named yet. Seen: passed as rdx to E77720; set to -1.</summary>
    [FieldOffset(0x380)]
    public uint Unk_380;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss NS_SPRJ::CSChrAsmModelIns+384); passed as xmm2 to E77720; used in addss with argument xmm1.</summary>
    [FieldOffset(0x384)]
    public float Unk_384;
}
