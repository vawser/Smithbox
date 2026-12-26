using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSBloodMessageCreaterStepIns</summary>
[GameClass("NS_SPRJ::CSBloodMessageCreaterStepIns", Vtable = 0x2B32128, Size = 0x770)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x770)]
public unsafe struct CSBloodMessageCreaterStepIns
{
    [FieldOffset(0x0)]
    public SprjStepTask_CSBloodMessageCreaterStepIns Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +11D0 (UInt64); set through E8BD70 to NS_SPRJ::CSBloodMessageCreater+8, by E8B430; set to argument rdx.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Not named yet. Seen: is an index into a table; sub 1; tested for 0.</summary>
    [FieldOffset(0x250)]
    public byte Unk_250;

    [FieldOffset(0x258)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Not named yet. Seen: passed as rcx to 115B7F0; tested for 0; set to 0.</summary>
    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x280)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x740)]
    public nint ChrBodyScale;
}
