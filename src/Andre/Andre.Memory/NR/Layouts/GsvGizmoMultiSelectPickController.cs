using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>Gsv::GsvGizmoMultiSelectPickController</summary>
[GameClass("Gsv::GsvGizmoMultiSelectPickController", Vtable = 0x2C98748, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct GsvGizmoMultiSelectPickController
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with Gsv::GsvGizmoMultiSelectPickController+2A0; points to an object: reads its +0 (UInt64); passed as rdx to D03328.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>Not named yet. Seen: compared with Gsv::GsvGizmoMultiSelectPickController+298; passed as rdx to 72A6F41; add -8.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;
}
