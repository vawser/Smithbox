using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlaygoImp</summary>
[GameClass("NS_SPRJ::CSPlaygoImp", Vtable = 0x2BBF240, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSPlaygoImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a NS_SPRJ::CSPlaygoPlatformImp_forWIN64</summary>
    [FieldOffset(0x8)]
    public nint PlaygoPlatformImp_forWIN64;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSPlaygoImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSPlaygoImp;

    [FieldOffset(0x30)]
    public CSPlaygoImp* Unk_30;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x5A)]
    public byte Unk_5A;

    [FieldOffset(0x5B)]
    public byte Unk_5B;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
