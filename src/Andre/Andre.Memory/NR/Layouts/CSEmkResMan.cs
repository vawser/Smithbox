using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmkResManImp. Its size isn't known: the struct ends at the last field found. Loads and keeps the event scripts.</summary>
[GameClass("CS::CSEmkResManImp", Vtable = 0x2CA6760)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4F8)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>File with the event instruction definitions (test data).</summary>
    [FieldOffset(0x490)]
    [Source("E26BE0 requests testdata:/event/common.emedf")]
    public nint CommonEmedfFile;

    /// <summary>Debug names for common.emevd (test data).</summary>
    [FieldOffset(0x498)]
    [Source("E26BE0 requests testdata:/event/common.emeld")]
    public nint CommonEmeldFile;

    /// <summary>Events that run in every map.</summary>
    [FieldOffset(0x4A0)]
    [Source("E26BE0 requests event:/common.emevd")]
    public nint CommonEmevdFile;

    /// <summary>Debug names for common_func.emevd (test data).</summary>
    [FieldOffset(0x4A8)]
    [Source("E26BE0 requests testdata:/event/common_func.emeld")]
    public nint CommonFuncEmeldFile;

    /// <summary>Event templates that the maps share.</summary>
    [FieldOffset(0x4B0)]
    [Source("E26BE0 requests event:/common_func.emevd")]
    public nint CommonFuncEmevdFile;

    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    [FieldOffset(0x4D8)]
    public ulong Unk_4D8;

    [FieldOffset(0x4F0)]
    public ulong Unk_4F0;
}
