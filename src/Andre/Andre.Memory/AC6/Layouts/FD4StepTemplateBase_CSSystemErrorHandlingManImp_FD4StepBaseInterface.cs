using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSSystemErrorHandlingManImp,FD4::FD4StepBaseInterface&gt;</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSSystemErrorHandlingManImp,FD4::FD4StepBaseInterface>", Vtable = 0x3B38BA0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSSystemErrorHandlingManImp_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); compared with argument rdx; compared with 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 1; returned by 16BF650 virtual CS::CSSystemErrorHandlingManImp[138].</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;CS::CSSystemErrorHandlingManImp,FD4::FD4StepBaseInterface&gt;+40; compared with 2; used in add with FD4::FD4StepTemplateBase&lt;CS::CSSystemErrorHandlingManImp,FD4::FD4StepBaseInterface&gt;+44.</summary>
    [FieldOffset(0x44)]
    public int Unk_44;

    /// <summary>Not named yet. Seen: returned by 16BF840 virtual FD4::FD4StepTemplateBase&lt;CS::CSSystemErrorHandlingManImp,FD4::FD4StepBaseInterface&gt;[28]; set to 0; set to 1.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as rdx to A8578A; tested for 0.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;
}
