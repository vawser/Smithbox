using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4MoWwisebankRepositoryImp</summary>
[GameClass("CS::CSFD4MoWwisebankRepositoryImp", Vtable = 0x2BCBFE0, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)] public nint DLPlainLightMutex;
    [FieldOffset(0x100)] public ulong Unk_100;
}
