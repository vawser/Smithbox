using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkbCharacterControllerDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbCharacterControllerDriver", Vtable = 0x2E2AB40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA4)]
public unsafe struct hkbCharacterControllerDriver
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 30.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1CFE55E; set to 0.</summary>
    [FieldOffset(0x40)]
    public float Unk_40;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x44)]
    public byte Unk_44;

    /// <summary>Whether the driver moves the character</summary>
    [FieldOffset(0x90)]
    [Source("15EECF0 does nothing while it is 0; D7FBF0 stores it")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: returned by 15EEFA0 virtual hkbCharacterControllerDriver[88]; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Index of the character controller setup in use</summary>
    [FieldOffset(0xA0)]
    [Source("15EEBE0 stores it; 15EECF0 compares it with the wanted setup before it changes over")]
    public int ControllerSetup;
}
