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

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x68)]
    public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to D9F9A0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to DCAD50.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public CSFD4LocationMtx44Entity* CSFD4LocationMtx44Entity_90;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint FD4TimeTemplate_float_F0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;
}
