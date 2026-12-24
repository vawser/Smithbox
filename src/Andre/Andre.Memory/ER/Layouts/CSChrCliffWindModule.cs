using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrCliffWindModule</summary>
[GameClass("CS::CSChrCliffWindModule", Vtable = 0x2A39AE8, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSChrCliffWindModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint FD4TimeTemplate_float;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x68)]
    public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity_90;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint FD4TimeTemplate_float_F0;

    [FieldOffset(0x110)]
    public ulong Unk_110;
}
