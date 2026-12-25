using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x510. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+510")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct CSWorldGeomDynamicIns_510
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint FD4TimeTemplate_float;

    /// <summary>Not named yet. Seen: passed as xmm0 to 6E73D0.</summary>
    [FieldOffset(0x10)]
    public float Unk_10;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint FD4TimeTemplate_float_18;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomDynamicIns+510+10.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;
}
