using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::MoveMapStep,FD4::FD4TaskBase>", Vtable = 0x2C88468)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct FD4StepTemplateBase_MoveMapStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with -1; returned by C32DB0 virtual FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;[28]; set to 0.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: passed as r8 to C32100; set through 7510ADE to argument rdx, by C37360; set to argument rdx.</summary>
    [FieldOffset(0x4C)]
    public uint Unk_4C;

    /// <summary>Not named yet. Seen: returned by C33000 virtual FD4::FD4StepTemplateBase&lt;CS::MoveMapStep,FD4::FD4TaskBase&gt;[30]; set to 0; set to 1.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 215CDB0; passed as r9 to C32100; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;
}
