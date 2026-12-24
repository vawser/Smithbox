using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4MobankRepositoryImp</summary>
[GameClass("NS_SPRJ::SprjFD4MobankRepositoryImp", Vtable = 0x2BA98B8, Size = 0x328)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x328)]
public unsafe struct SprjFD4MobankRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::SprjFD4MobankIdProvider, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint MobankIdProvider;

    [FieldOffset(0x320)]
    public ulong Unk_320;
}
