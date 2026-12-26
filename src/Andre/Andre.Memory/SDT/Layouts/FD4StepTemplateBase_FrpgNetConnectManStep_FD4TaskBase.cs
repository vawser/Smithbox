using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4StepTemplateBase&lt;NS_SPRJ::FrpgNetConnectManStep,FD4::FD4TaskBase&gt;</summary>
[GameClass("FD4::FD4StepTemplateBase<NS_SPRJ::FrpgNetConnectManStep,FD4::FD4TaskBase>", Vtable = 0x29B1A10, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_FrpgNetConnectManStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set through 770DB0 to argument rdx, by 770EA0 sets up or destroys NS_SPRJ::SprjStepTask&lt;NS_SPRJ::FrpgNetConnectManStep&gt;; set to argument r8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 3; is an index into a table; compared with -1.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;NS_SPRJ::FrpgNetConnectManStep,FD4::FD4TaskBase&gt;+48; compared with 4; add FD4::FD4StepTemplateBase&lt;NS_SPRJ::FrpgNetConnectManStep,FD4::FD4TaskBase&gt;+4C.</summary>
    [FieldOffset(0x4C)]
    public int Unk_4C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0.</summary>
    [FieldOffset(0x60)]
    public byte Unk_60;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;

    /// <summary>Not named yet. Seen: passed as rcx to 19DD420; tested for 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA8)]
    public byte Unk_A8;

    /// <summary>Not named yet. Seen: copied to FD4::FD4StepTemplateBase&lt;NS_SPRJ::FrpgNetConnectManStep,FD4::FD4TaskBase&gt;+48; copied to FD4::FD4StepTemplateBase&lt;NS_SPRJ::FrpgNetConnectManStep,FD4::FD4TaskBase&gt;+4C; set to -1.</summary>
    [FieldOffset(0xAC)]
    public uint Unk_AC;
}
