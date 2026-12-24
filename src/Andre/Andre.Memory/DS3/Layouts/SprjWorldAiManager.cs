using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjWorldAiManagerImp</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp", Vtable = 0x2766B90, Size = 0x4EB90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4EB90)]
public unsafe struct SprjWorldAiManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x43F4)]
    public uint Unk_43F4;

    [FieldOffset(0x43F8)]
    public SprjAiLua* AiLua;

    [FieldOffset(0x4400)]
    public SprjWorldAiManager_4400* Unk_4400;

    [FieldOffset(0x4438)]
    public ulong Unk_4438;

    [FieldOffset(0x4440)]
    public ulong Unk_4440;

    [FieldOffset(0x4448)]
    public ulong Unk_4448;

    [FieldOffset(0x4450)]
    public ulong Unk_4450;

    [FieldOffset(0x4458)]
    public ulong Unk_4458;

    [FieldOffset(0x4460)]
    public ulong Unk_4460;

    [FieldOffset(0x4468)]
    public ulong Unk_4468;

    [FieldOffset(0x4470)]
    public ulong Unk_4470;

    [FieldOffset(0x4478)]
    public uint Unk_4478;

    [FieldOffset(0x4EAE0)]
    public ulong Unk_4EAE0;

    [FieldOffset(0x4EAE8)]
    public ulong Unk_4EAE8;

    [FieldOffset(0x4EAF0)]
    public ulong Unk_4EAF0;

    [FieldOffset(0x4EB00)]
    public ulong Unk_4EB00;

    [FieldOffset(0x4EB08)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x4EB48)]
    public ulong Unk_4EB48;

    [FieldOffset(0x4EB50)]
    public byte Unk_4EB50;

    [FieldOffset(0x4EB52)]
    public byte Unk_4EB52;

    [FieldOffset(0x4EB58)]
    public ulong Unk_4EB58;
}
