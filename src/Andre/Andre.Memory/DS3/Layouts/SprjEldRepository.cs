using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEldRepositoryImp</summary>
[GameClass("NS_SPRJ::SprjEldRepositoryImp", Vtable = 0x297BCA8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SprjEldRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
