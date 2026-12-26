using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FdpDataExModule. Stealth state</summary>
[GameClass("NS_SPRJ::FdpDataExModule", Vtable = 0x2A82350, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FdpDataExModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character sneaks.</summary>
    [FieldOffset(0x10)]
    [Source("HKS act 2000 SetStealthState; B98D50 clears it each frame")]
    public bool IsStealth;

    /// <summary>The player has asked to sneak or to stop.</summary>
    [FieldOffset(0x11)]
    [Source("debug text \"隠密状態リクエスト\"; HKS act 9101 ResetInputQueue clears it")]
    public bool IsStealthRequested;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::FdpDataExModule+14; set to 0.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::FdpDataExModule+1C; returned by B98FD0; asked for through B98FD0 by A04850 virtual NS_SPRJ::ChrIns[B0].</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;
}
