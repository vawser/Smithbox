using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAddAnimModule. Animations laid over the current one</summary>
[GameClass("CS::CSAddAnimModule", Vtable = 0x37EAD78, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct CSAddAnimModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>First of up to six added animations that are playing.</summary>
    [FieldOffset(0x10)]
    [Source("76A8B0 and update 76A990 go through the entries in steps of 28")]
    public CSAddAnimEntry FirstAddAnim;

    /// <summary>Not named yet. Seen: returned by 769E40 virtual CS::CSAddAnimModule[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 769E80 virtual CS::CSAddAnimModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Number of added animations that are playing.</summary>
    [FieldOffset(0x108)]
    [Source("76A8B0 and update 76A990 go through as many entries; the update refuses a seventh")]
    public ulong AddAnimCount;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 0; inc.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: set to the result of 76B750; points to an object: reads its +8 (UInt64); set to 0.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>The added animations for heavy parts are set up again in the next update.</summary>
    [FieldOffset(0x150)]
    [Source("76BB40 works HasHeavyWeightAddAnim out again while it is set, then clears it; 769E90 sets it")]
    public bool IsHeavyWeightCheckNeeded;

    /// <summary>The arms, the legs and at least one weapon are heavy enough for the added animations.</summary>
    [FieldOffset(0x151)]
    [Source("76BB40 stores the result of 76A470, which needs EquipParamProtector.isHeavyWeightAddAnim on both the arms and the legs and EquipParamWeapon.isHeavyWeightAddAnim on one of the four weapons")]
    public bool HasHeavyWeightAddAnim;

    /// <summary>Added animation for a heavy left side.</summary>
    [FieldOffset(0x154)]
    [Source("76BB40 runs it with TentativePlayerParam.heavyWeightAddAnimLeftId")]
    public CSHeavyWeightAnim LeftHeavyWeightAnim;

    /// <summary>Added animation for a heavy right side.</summary>
    [FieldOffset(0x170)]
    [Source("76BB40 runs it with TentativePlayerParam.heavyWeightAddAnimRightId")]
    public CSHeavyWeightAnim RightHeavyWeightAnim;
}
