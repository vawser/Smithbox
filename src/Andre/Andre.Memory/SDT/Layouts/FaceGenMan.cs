using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FaceGenManImp. Its size isn't known: the struct ends at the last field found. Makes the faces of characters from face data, on a thread of its own</summary>
[GameClass("NS_SPRJ::FaceGenManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct FaceGenMan
{
    /// <summary>Data that turns the face sliders into a face shape</summary>
    [FieldOffset(0x8)]
    [Source("made in 991390 (992020) from the file with id 0 of the face archive")]
    public FrpgFgCtlIns* FaceControls;

    /// <summary>Face texture basis the skin texture is made from</summary>
    [FieldOffset(0x10)]
    [Source("made from the EGT file in 991390 (992820)")]
    public FrpgFgEgtIns* TextureModel;

    /// <summary>Average face texture the skin texture starts from</summary>
    [FieldOffset(0x18)]
    [Source("made in 991390 (992E10) from the file with id 3 of the face archive")]
    public FrpgFgMeanImageIns* MeanImage;

    /// <summary>Second average face texture, used for the other kind of face</summary>
    [FieldOffset(0x20)]
    [Source("made in 991390 (992E10) from the file with id 67h of the face archive")]
    public FrpgFgMeanImageIns* MeanImage2;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Face textures the thread works on, a linked list</summary>
    [FieldOffset(0x30)]
    [Source("991050 looks a cancelled face texture up in it under TextureMutex and takes it out")]
    public nint RunningTextures;

    /// <summary>Number of entries in RunningTextures</summary>
    [FieldOffset(0x38)]
    [Source("size of that list")]
    public ulong RunningTextureCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Face models the thread works on, a linked list</summary>
    [FieldOffset(0x48)]
    [Source("990E90 looks a cancelled face model up in it under ModelMutex and takes it out")]
    public nint RunningModels;

    /// <summary>Number of entries in RunningModels</summary>
    [FieldOffset(0x50)]
    [Source("size of that list")]
    public ulong RunningModelCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Face textures waiting for the thread, a linked list</summary>
    [FieldOffset(0x60)]
    [Source("990DA0 adds a new face texture; 991050 takes a cancelled one out")]
    public nint QueuedTextures;

    /// <summary>Number of entries in QueuedTextures</summary>
    [FieldOffset(0x68)]
    [Source("size of that list")]
    public ulong QueuedTextureCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 990B00.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Face models waiting for the thread, a linked list</summary>
    [FieldOffset(0x78)]
    [Source("list head; 990C80 adds a new face model here")]
    public nint QueuedModels;

    /// <summary>Number of entries in QueuedModels</summary>
    [FieldOffset(0x80)]
    [Source("size of that list")]
    public ulong QueuedModelCount;

    /// <summary>Face models to delete once the thread is done with them, a linked list</summary>
    [FieldOffset(0xA8)]
    [Source("990E90 puts a face model here that the thread is working on and nobody wants any more")]
    public nint CancelledModels;

    /// <summary>Number of entries in CancelledModels</summary>
    [FieldOffset(0xB0)]
    [Source("990E90 adds one")]
    public ulong CancelledModelCount;

    /// <summary>Thread that makes the faces</summary>
    [FieldOffset(0xB8)]
    [Source("991250 and 9912F0 send it a message for each face model or texture to make")]
    public DLThread* Thread;

    /// <summary>Lock of QueuedModels and QueuedTextures</summary>
    [FieldOffset(0xC0)]
    [Source("locked in 990C80, 990DA0, 990E90 and 991050 around the lists of queued work")]
    public DLPlainLightMutex QueueMutex;

    /// <summary>Lock of RunningTextures</summary>
    [FieldOffset(0xF0)]
    [Source("locked in 991050 around RunningTextures")]
    public DLPlainLightMutex TextureMutex;

    /// <summary>Lock of RunningModels</summary>
    [FieldOffset(0x120)]
    [Source("990E90 locks it around RunningModels")]
    public DLPlainLightMutex ModelMutex;

    /// <summary>Texture file of the face generator</summary>
    [FieldOffset(0x170)]
    [Source("the FaceGenTexture file made in 991390, given back to TpfRepositoryImp")]
    public nint TextureFile;
}
