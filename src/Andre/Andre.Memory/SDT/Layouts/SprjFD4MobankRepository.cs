using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4MobankRepositoryImp</summary>
[GameClass("NS_SPRJ::SprjFD4MobankRepositoryImp", Vtable = 0x2BA98B8, Size = 0x328)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x328)]
public unsafe struct SprjFD4MobankRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>vtable of an embedded NS_SPRJ::SprjFD4MobankIdProvider, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint MobankIdProvider;

    /// <summary>Not named yet. Seen: set to the result of 25DDFC0; compared with 0; set to 0.</summary>
    [FieldOffset(0x320)]
    public ulong Unk_320;
}
