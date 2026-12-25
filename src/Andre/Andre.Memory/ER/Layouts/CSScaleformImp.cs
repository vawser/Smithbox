using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformImp</summary>
[GameClass("CS::CSScaleformImp", Vtable = 0x2BBE6C8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScaleformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSScaleformSystem* ScaleformSystem;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to E1D770.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to E1D770.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>True to leave out one update of the menus</summary>
    [FieldOffset(0x20)]
    [Source("AA88F0 sets it while a cutscene waits; D6E570 requests no update when it is set and clears it")]
    public bool SkipNextUpdate;
}
