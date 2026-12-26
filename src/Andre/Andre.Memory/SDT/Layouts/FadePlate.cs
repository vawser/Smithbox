using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprFD4FadePlate. One full screen colour that fades from one value to another</summary>
[GameClass("NS_SPRJ::SprFD4FadePlate", Vtable = 0x2B4DA78, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FadePlate
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Colour of the plate now, RGBA.</summary>
    [FieldOffset(0x10)]
    [Source("F26F00 moves it towards the target")]
    public Vector4 Color;

    /// <summary>Colour the fade ends with, RGBA.</summary>
    [FieldOffset(0x20)]
    [Source("F26F00 moves Color to it; debug text TargetColor")]
    public Vector4 TargetColor;

    /// <summary>Seconds until TargetColor is reached.</summary>
    [FieldOffset(0x38)]
    [Source("F26F00 takes the frame time off")]
    public float RemainingTime;

    /// <summary>Allocator of the name.</summary>
    [FieldOffset(0x48)]
    [Source("F26C90 stores the plate's name in memory from it")]
    public nint NameAllocator;

    /// <summary>Not named yet. Seen: passed as r8 to 25E2AA0; address passed as r8 to 25E2AA0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
