using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventControlEzState</summary>
[GameClass("CS::CSEventControlEzState", Vtable = 0x2CDEAF8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSEventControlEzState
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventControlEzState Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 18.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: copied to CS::CSEventControlEzState+C0; tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: set to CS::CSEventControlEzState+B8; set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 18.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: copied to CS::CSEventControlEzState+E0; compared with CS::CSEventControlEzState+E0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: compared with CS::CSEventControlEzState+D8; compared with a calculation with CS::CSEventControlEzState+D8; set to CS::CSEventControlEzState+D8.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
