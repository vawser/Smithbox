using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSStayParamRepository</summary>
[GameClass("CS::CSStayParamRepository", Vtable = 0x3AF6E98, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSStayParamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 15838B0 virtual CS::CSStayParamRepository[88]; returned by 15838C0 virtual CS::CSStayParamRepository[28].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 15839C0 virtual CS::CSStayParamRepository[30]; returned by 15839B0 virtual CS::CSStayParamRepository[90].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
