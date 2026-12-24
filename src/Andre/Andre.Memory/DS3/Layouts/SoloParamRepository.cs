using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SoloParamRepositoryImp</summary>
[GameClass("NS_SPRJ::SoloParamRepositoryImp", Vtable = 0x298A4F8, Size = 0x1BF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1BF0)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF08)]
    public uint Unk_F08;

    [FieldOffset(0xF10)]
    public ulong Unk_F10;

    /// <summary>vtable of an embedded NS_SPRJ::CSWepReinforceTree, whose own fields aren't traced</summary>
    [FieldOffset(0x1BB0)]
    public nint WepReinforceTree;

    [FieldOffset(0x1BC8)]
    public ulong Unk_1BC8;

    [FieldOffset(0x1BD0)]
    public ulong Unk_1BD0;

    [FieldOffset(0x1BD8)]
    public ulong Unk_1BD8;

    [FieldOffset(0x1BE0)]
    public ulong Unk_1BE0;

    [FieldOffset(0x1BE8)]
    public ulong Unk_1BE8;
}
