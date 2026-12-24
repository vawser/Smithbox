using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FaceGenManImp. Makes the faces of characters from face data, on a thread of its own</summary>
[GameClass("CS::FaceGenManImp", Vtable = 0x29D40F8, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSFgCtlIns* FgCtlIns;

    /// <summary>Face texture basis the skin texture is made from</summary>
    [FieldOffset(0x10)]
    [Source("made from the EGT file in 1EC7C0")]
    public CSFgEgtIns* TextureModel;

    /// <summary>Average face texture the skin texture starts from</summary>
    [FieldOffset(0x18)]
    [Source("used unless the second one is chosen (1EA350)")]
    public CSFgMeanImageIns* MeanImage;

    /// <summary>Second average face texture, used for the other kind of face</summary>
    [FieldOffset(0x20)]
    [Source("the other average image of 1EA350")]
    public CSFgMeanImageIns* MeanImage2;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Face textures the thread works on, a linked list</summary>
    [FieldOffset(0x30)]
    [Source("list head; entries moved from QueuedTextures and worked on by the thread (1ED2F0)")]
    public nint RunningTextures;

    /// <summary>Number of entries in RunningTextures</summary>
    [FieldOffset(0x38)]
    [Source("size of that list")]
    public ulong RunningTextureCount;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Face models the thread works on, a linked list</summary>
    [FieldOffset(0x48)]
    [Source("list head; entries moved from QueuedModels and worked on by the thread (1ED1A0)")]
    public nint RunningModels;

    /// <summary>Number of entries in RunningModels</summary>
    [FieldOffset(0x50)]
    [Source("size of that list")]
    public ulong RunningModelCount;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Face textures waiting for the thread, a linked list</summary>
    [FieldOffset(0x60)]
    [Source("list head; emptied into RunningTextures (1ED2F0)")]
    public nint QueuedTextures;

    /// <summary>Number of entries in QueuedTextures</summary>
    [FieldOffset(0x68)]
    [Source("size of that list")]
    public ulong QueuedTextureCount;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Face models waiting for the thread, a linked list</summary>
    [FieldOffset(0x78)]
    [Source("list head; 1EC180 adds a new face model here")]
    public nint QueuedModels;

    /// <summary>Number of entries in QueuedModels</summary>
    [FieldOffset(0x80)]
    [Source("size of that list")]
    public ulong QueuedModelCount;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public DLThread* DLThread;

    [FieldOffset(0xC0)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xF0)]
    public DLPlainLightMutex DLPlainLightMutex_F0;

    [FieldOffset(0x120)]
    public DLPlainLightMutex DLPlainLightMutex_120;

    /// <summary>Texture file of the face generator</summary>
    [FieldOffset(0x170)]
    [Source("the FaceGenTexture file made in 1EC7C0, given back to TpfRepositoryImp")]
    public nint TextureFile;

    [FieldOffset(0x178)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
}
