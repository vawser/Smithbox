using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface&gt;</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface>", Vtable = 0x389A668, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSEventWorldAreaTimeCtrl_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set through B1B180 to argument rdx, by B1B0E0 sets up or destroys CS::CSStepLocal&lt;CS::CSEventWorldAreaTimeCtrl&gt;; set to argument r8.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: is an index into a table; compared with -1; compared with 6.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface&gt;+40; compared with 7; add FD4::FD4StepTemplateBase&lt;CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface&gt;+44.</summary>
    [FieldOffset(0x44)]
    public int Unk_44;

    /// <summary>Not named yet. Seen: returned by B1C930 virtual FD4::FD4StepTemplateBase&lt;CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface&gt;[28]; set to 0; set to 1.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x60)]
    public byte Unk_60;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x70)]
    public ushort Unk_70;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface&gt;+44; copied to FD4::FD4StepTemplateBase&lt;CS::CSEventWorldAreaTimeCtrl,FD4::FD4StepBaseInterface&gt;+40; set to -1.</summary>
    [FieldOffset(0xA4)]
    public uint Unk_A4;
}
