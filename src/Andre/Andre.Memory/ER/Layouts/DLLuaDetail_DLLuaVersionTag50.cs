using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;</summary>
[GameClass("DLLU::DLLuaDetail<DLLU::DLLuaVersionTag50>", Vtable = 0x30EC3F0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct DLLuaDetail_DLLuaVersionTag50
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded DLLU::DLLuaThread&lt;DLLU::DLLuaVersionTag50&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint DLLuaThread_DLLuaVersionTag50;

    [FieldOffset(0x20)]
    public DLLuaDetail_DLLuaVersionTag50* Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
