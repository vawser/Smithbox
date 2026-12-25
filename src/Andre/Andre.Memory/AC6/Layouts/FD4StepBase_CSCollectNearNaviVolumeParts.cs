using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;</summary>
[GameClass("FD4::FD4StepBase<CS::CSCollectNearNaviVolumeParts>", Vtable = 0x3ABC030, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSCollectNearNaviVolumeParts
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 5; is an index into a table; returned by 1442A40 virtual FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;[50].</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;+40; compared with 6; used in add with FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;+44.</summary>
    [FieldOffset(0x44)]
    public int Unk_44;

    /// <summary>Not named yet. Seen: returned by 1442CB0 virtual FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;[28]; set to 0.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;+44; copied to FD4::FD4StepBase&lt;CS::CSCollectNearNaviVolumeParts&gt;+40.</summary>
    [FieldOffset(0xA4)]
    public uint Unk_A4;
}
