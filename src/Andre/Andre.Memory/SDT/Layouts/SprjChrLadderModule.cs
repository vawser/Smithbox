using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrLadderModule. Climbing ladders</summary>
[GameClass("NS_SPRJ::SprjChrLadderModule", Vtable = 0x2A84750, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjChrLadderModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object of the ladder in use; -1 none.</summary>
    [FieldOffset(0x10)]
    [Source("BA59C0 and BA5A40 look the object up in WorldObjManImp with it (899310) and take its dummy points 191 and 192; HKS env 302 and 306 read it; state machine 302 はしごイベント終了か")]
    public int LadderObjId;

    /// <summary>Not named yet. Seen: bits 1 tested; and FCh.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;
}
