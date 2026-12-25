using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPillarBoxMan. Its size isn't known: the struct ends at the last field found. Black bars at the edges of the picture on screens that are wider or taller than 16:9</summary>
[GameClass("CSPillarBoxMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E)]
public unsafe struct CSPillarBoxMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CSPillarBoxMan.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>How far the bars are faded in, 0 to 1</summary>
    [FieldOffset(0x8)]
    [Source("13DBCF0 raises and lowers it over time and sets 1 behind a message box; mixed into the bar colours")]
    public float Opacity;

    /// <summary>Not named yet. Seen: set to the result of 2DC810; copied to another object.</summary>
    [FieldOffset(0xC)]
    public uint Unk_C;

    /// <summary>Colour of the bars</summary>
    [FieldOffset(0x10)]
    [Source("13DBCF0 packs it from the fade planes; 1314D20 hands it to the renderer")]
    public uint Color;

    /// <summary>Not named yet. Seen: set to the result of 2DC810; copied to another object.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Height in pixels of the bars at the top and bottom</summary>
    [FieldOffset(0x18)]
    [Source("13DBCF0: half of the screen height minus nine sixteenths of its width, 0 on wide screens")]
    public float TopBarHeight;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Width in pixels of the bars at the sides</summary>
    [FieldOffset(0x24)]
    [Source("13DBCF0: half of the screen width minus 21 ninths of its height; made narrower while a cutscene blends its picture shape")]
    public float SideBarWidth;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2C)]
    public byte Unk_2C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x2D)]
    public byte Unk_2D;
}
