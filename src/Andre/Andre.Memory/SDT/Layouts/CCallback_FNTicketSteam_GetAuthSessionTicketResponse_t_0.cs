using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>CCallback&lt;FromNet::FNTicketSteam,GetAuthSessionTicketResponse_t,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallback<FromNet::FNTicketSteam,GetAuthSessionTicketResponse_t,0>", Vtable = 0x30938C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CCallback_FNTicketSteam_GetAuthSessionTicketResponse_t_0
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
