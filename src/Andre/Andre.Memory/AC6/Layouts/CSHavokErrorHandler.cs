using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHavokErrorHandler. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHavokErrorHandler")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSHavokErrorHandler
{
    /// <summary>Not named yet. Seen: passed as rdx to virtual 50 of CS::CSHavokErrorHandler; passed as rdx to 31707E9.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
