using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSDlcPlatformImp_forSteam</summary>
[GameClass("CS::CSDlcPlatformImp_forSteam", Vtable = 0x3B34B40, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSDlcPlatformImp_forSteam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 16B21E0 virtual CS::CSDlcPlatformImp_forSteam[38]; set to 0; set to 2.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x108)]
    public CCallbackImpl_4 CCallbackImpl_4;
}
