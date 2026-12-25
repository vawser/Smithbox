using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiAreaObserve. A map region an AI script watches.</summary>
[GameClass("CS::CSAiAreaObserve", Vtable = 0x37763A8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSAiAreaObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number the script gave the area.</summary>
    [FieldOffset(0x8)]
    [Source("507060 searches it; AI Lua GetAreaObserveSlot returns it")]
    public byte Slot;

    /// <summary>Kind of watched area.</summary>
    [FieldOffset(0xC)]
    [Source("507060 only takes an area of the wanted type; 2 for this class")]
    public int Type;

    /// <summary>A target is in the area.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua GetAreaObserveSlot answers areas where it is set and WasInside is not as just entered")]
    public bool IsInside;

    /// <summary>A target was in the area in the last frame.</summary>
    [FieldOffset(0x11)]
    [Source("AI Lua GetAreaObserveSlot answers areas where it is set and IsInside is not as just left")]
    public bool WasInside;

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x18)]
    [Source("5091E0 gives it to 51EAB0, which turns it into the target to test; -2 for none")]
    public int ObservedTarget;

    /// <summary>Not named yet. Seen: compared with 0; passed as xmm3 to 51E9D0; address passed as rcx to AFA280.</summary>
    [FieldOffset(0x1C)]
    public float Unk_1C;

    /// <summary>Not named yet. Seen: compared with 0; passed as r8 to 51E9D0; set to 0.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;
}
