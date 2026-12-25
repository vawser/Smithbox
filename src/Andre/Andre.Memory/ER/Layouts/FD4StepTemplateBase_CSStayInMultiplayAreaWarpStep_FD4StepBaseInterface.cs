using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface&gt;</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface>", Vtable = 0x2BA0368, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSStayInMultiplayAreaWarpStep_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set through CB9410 to argument rdx, by CB9370 sets up or destroys CS::CSStepLocal&lt;CS::CSStayInMultiplayAreaWarpStep&gt;; set to argument r8.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 5; compared with -1.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface&gt;+40; compared with 6; used in add with FD4::FD4StepTemplateBase&lt;CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface&gt;+44.</summary>
    [FieldOffset(0x44)]
    public int Unk_44;

    /// <summary>Not named yet. Seen: returned by CBA650 virtual FD4::FD4StepTemplateBase&lt;CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface&gt;[28]; set to 0; set to 1.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface&gt;+40; copied to FD4::FD4StepTemplateBase&lt;CS::CSStayInMultiplayAreaWarpStep,FD4::FD4StepBaseInterface&gt;+44; set to -1.</summary>
    [FieldOffset(0xA4)]
    public uint Unk_A4;
}
