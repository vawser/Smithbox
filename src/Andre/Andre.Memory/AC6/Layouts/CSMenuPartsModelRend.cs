using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMenuPartsModelRend. Draws the model of one AC part for the menus: assembly, shop and similar.</summary>
[GameClass("CS::CSMenuPartsModelRend", Vtable = 0x3AA5158, Size = 0x670)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x670)]
public unsafe struct CSMenuPartsModelRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 13BC840 virtual CS::CSMenuPartsModelRend[140].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    /// <summary>Not named yet. Seen: compared with CS::CSMenuPartsModelRend+148; points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSMenuPartsModelRend+140; compared with CS::CSMenuPartsModelRend+140; add -8.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Mask that cuts the model out of its background.</summary>
    [FieldOffset(0x1B8)]
    [Source("13BE870 creates it; 13BDC00 writes the current opacity to 50 of it")]
    public nint AlphaMask;

    /// <summary>Files of the part that is shown.</summary>
    [FieldOffset(0x1C8)]
    [Source("13BFBC0 loads the files of the wanted part (13BF130); 13BF650 gives them back")]
    public nint PartsResource;

    /// <summary>Files of the map asset AEG898_000.</summary>
    [FieldOffset(0x1D0)]
    [Source("13BF2C0 loads the file of AEG898_000 once; 13BE940 makes StageModel from it")]
    public nint StageResource;

    /// <summary>Model of the part that is shown.</summary>
    [FieldOffset(0x1D8)]
    [Source("13BF7B0 makes \"PartsModel_0\" from PartsResource")]
    public nint PartsModel;

    [FieldOffset(0x1E0)]
    [Source("13BF7B0 makes \"PartsModel_1\", for parts of two or more models")]
    public nint PartsModel1;

    [FieldOffset(0x1E8)]
    [Source("13BF7B0 makes \"PartsModel_2\", for parts of three models")]
    public nint PartsModel2;

    /// <summary>Surroundings of the part.</summary>
    [FieldOffset(0x1F0)]
    [Source("13BE940 makes it from the asset AEG898_000; 13BDC00 changes a texture on it")]
    public nint StageModel;

    /// <summary>Not named yet. Seen: set to a new object of B8h bytes; points to an object: reads its +B0 (UInt8); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x1F8)]
    public CSMenuPartsModelRend_1F8* Unk_1F8;

    /// <summary>Not named yet. Seen: set to a new object of 80h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSMenuPartsModelRend+200.</summary>
    [FieldOffset(0x200)]
    public CSMenuPartsModelRend_200* Unk_200;

    /// <summary>Not named yet. Seen: set to the result of 39E5A0; passed as rcx to 39D7B0; passed as r9 to 10FB950.</summary>
    [FieldOffset(0x208)]
    public ulong Unk_208;

    /// <summary>Kind of part to show.</summary>
    [FieldOffset(0x560)]
    [Source("13BFBC0 loads the part of this type unless it is 15; 13BE0A0 reads EquipParamProtector when it is 1")]
    public byte WantedPartsType;

    /// <summary>Row of the part to show.</summary>
    [FieldOffset(0x564)]
    [Source("13BFBC0 loads this row unless it is -1")]
    public int WantedPartsId;

    /// <summary>Kind of the part that is shown.</summary>
    [FieldOffset(0x568)]
    [Source("13BFBC0 copies WantedPartsType here; 13BF7B0 loads again when they differ")]
    public byte LoadedPartsType;

    /// <summary>Row of the part that is shown.</summary>
    [FieldOffset(0x56C)]
    [Source("13BFBC0 copies WantedPartsId here")]
    public int LoadedPartsId;

    [FieldOffset(0x570)]
    [Source("13BDC00 puts the angles back to the starting ones and clears it")]
    public bool ResetsView;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x573)]
    public byte Unk_573;

    [FieldOffset(0x57C)]
    [Source("13BDC00 puts it back to InitialAngleY; 6598519 turns the model by it")]
    public float ViewAngleY;

    [FieldOffset(0x580)]
    [Source("13BDC00 puts it back to InitialAngleX")]
    public float ViewAngleX;

    [FieldOffset(0x584)]
    [Source("13BE740 converts MenuPartsModelRendParam.initModelDegX to radians; 13BF7B0 stores it")]
    public float InitialAngleX;

    [FieldOffset(0x588)]
    [Source("13BE740 converts MenuPartsModelRendParam.initModelDegY to radians; 13BF7B0 stores it")]
    public float InitialAngleY;

    /// <summary>How far the model has faded in, in seconds.</summary>
    [FieldOffset(0x58C)]
    [Source("13BDC00 counts it with the frame time between 0 and 0.14, or 0.08 while fading out; its share becomes the opacity of the model")]
    public float FadeTime;

    [FieldOffset(0x590)]
    [Source("13BDC00 multiplies the frame time with it: above 0 fades in, below 0 fades out and then lets go of the part")]
    public float FadeDirection;

    [FieldOffset(0x5A0)]
    public Vector4 Unk_5A0;

    /// <summary>Not named yet. Seen: shufps a calculation with CS::CSMenuPartsModelRend+620.</summary>
    [FieldOffset(0x620)]
    public Vector4 Unk_620;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x630)]
    public byte Unk_630;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x631)]
    public byte Unk_631;

    /// <summary>Not named yet. Seen: set to the result of 1398750; compared with 0; address passed as rcx to 1399410.</summary>
    [FieldOffset(0x638)]
    public nint Unk_638;

    /// <summary>Not named yet. Seen: set to a new object of 48h bytes; points to an object: reads its +0 (UInt64); passed as rcx to 8B0A50.</summary>
    [FieldOffset(0x660)]
    public CSMenuPartsModelRend_660* Unk_660;
}
