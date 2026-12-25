using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::MoveMapStep,FD4::FD4TaskBase>", Vtable = 0x2B64E80, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_MoveMapStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set through AF3FB0 to argument rdx, by AF3F00 sets up or destroys CS::CSStepTask&lt;CS::MoveMapStep&gt;; set to argument r8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 15h; set to FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;+4C.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;+48; compared with 16h; add FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;+4C.</summary>
    [FieldOffset(0x4C)]
    public int Unk_4C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; tested for 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x69)]
    public byte Unk_69;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA8)]
    public byte Unk_A8;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;+48; copied to FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;+4C; set to -1.</summary>
    [FieldOffset(0xAC)]
    public uint Unk_AC;
}
