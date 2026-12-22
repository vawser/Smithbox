#nullable enable
namespace Andre.Formats.GameRead;

/// <summary>
/// The same facts as <see cref="HkxKnownTypes" /> for Havok 2019, taken from all of Armored Core VI's files. Its compendiums
/// can hold several IDs, and number their types in two ways: for skeletons, and for animations alone. In both, the last
/// types are only there when the animation has root motion.
/// </summary>
internal static class HkxKnownTypes2019
{
    /// <summary>The types behind each compendium ID of the game</summary>
    public static readonly Dictionary<ulong, HkxKnownTypes.Compendium> Compendiums = Build();

    private static Dictionary<ulong, HkxKnownTypes.Compendium> Build() => new()
    {
        [0x521CED5138185DC7] = new HkxKnownTypes.Compendium(NamesAnimation.Split('|'), SizesAnimation),
        [0x6304FDB21F27A571] = new HkxKnownTypes.Compendium(NamesAnimation.Split('|'), SizesAnimation),
        [0x506DBFA13745D0A1] = new HkxKnownTypes.Compendium(NamesSkeleton.Split('|'), SizesSkeleton),
        [0x70F1DAAFAEB49563] = new HkxKnownTypes.Compendium(NamesSkeleton.Split('|'), SizesSkeleton),
        [0xB2E03CDDE062294A] = new HkxKnownTypes.Compendium(NamesSkeleton.Split('|'), SizesSkeleton),
    };

    private const string NamesAnimation =
        "|hkRootLevelContainer|hkArray|hkRootLevelContainer::NamedVariant|hkContainerHeapAllocator|T*|void|int|" +
        "hkStringPtr|hkRefVariant|char*|hkReferencedObject|char|hkaAnimationContainer|hkArray|hkRefPtr|hkaSkeleton|" +
        "hkArray|hkRefPtr|hkaAnimation|hkArray|hkRefPtr|hkaAnimationBinding|hkArray|hkRefPtr|hkaBoneAttachment|" +
        "hkArray|hkRefPtr|hkaMeshBinding|hkBaseObject|hkUlong|unsigned long long|hkaSplineCompressedAnimation|hkReal|" +
        "hkArray|hkUint32|hkArray|hkUint8|hkEnum|hkaAnimation::AnimationType|hkInt32|hkRefPtr|" +
        "hkaAnimatedReferenceFrame|hkArray|hkaAnnotationTrack|float|hkArray|hkaAnnotationTrack::Annotation|" +
        "unsigned int|unsigned char|hkArray|hkInt16|hkEnum|hkaAnimationBinding::BlendHint|hkInt8|signed char|short|" +
        "hkaDefaultAnimatedReferenceFrame|hkVector4|hkArray|hkEnum|" +
        "hkaAnimatedReferenceFrame::hkaReferenceFrameTypeEnum|hkVector4f";

    /// <summary>Bytes of one object, 0 when not known</summary>
    private static int[] SizesAnimation =>
    [
        0, 16, 16, 24, 0, 8, 0, 4, 8, 8, 8, 24, 1, 104, 16, 0, 0, 16, 8, 64, 16, 8, 96, 16, 0, 0, 16, 0, 0, 8, 8, 8,
        184, 4, 16, 4, 16, 1, 4, 0, 4, 8, 32, 16, 24, 4, 16, 0, 4, 1, 16, 2, 1, 0, 1, 1, 2, 96, 16, 16, 1, 0, 16,
    ];

    private const string NamesSkeleton =
        "|hkRootLevelContainer|hkArray|hkRootLevelContainer::NamedVariant|hkContainerHeapAllocator|T*|void|int|" +
        "hkStringPtr|hkRefVariant|char*|hkReferencedObject|char|hkaAnimationContainer|hkArray|hkRefPtr|hkaSkeleton|" +
        "hkArray|hkRefPtr|hkaAnimation|hkArray|hkRefPtr|hkaAnimationBinding|hkArray|hkRefPtr|hkaBoneAttachment|" +
        "hkArray|hkRefPtr|hkaMeshBinding|hkBaseObject|hkUlong|unsigned long long|hkArray|hkInt16|hkArray|hkaBone|" +
        "hkArray|hkQsTransform|hkArray|hkReal|hkArray|hkArray|hkaSkeleton::LocalFrameOnBone|hkArray|" +
        "hkaSkeleton::Partition|short|hkBool|hkQsTransformf|hkVector4f|hkQuaternionf|float|" +
        "hkaSplineCompressedAnimation|hkArray|hkUint32|hkArray|hkUint8|hkEnum|hkaAnimation::AnimationType|hkInt32|" +
        "hkRefPtr|hkaAnimatedReferenceFrame|hkArray|hkaAnnotationTrack|hkArray|hkaAnnotationTrack::Annotation|" +
        "unsigned int|unsigned char|hkEnum|hkaAnimationBinding::BlendHint|hkInt8|signed char|" +
        "hkaDefaultAnimatedReferenceFrame|hkVector4|hkArray|hkEnum|" +
        "hkaAnimatedReferenceFrame::hkaReferenceFrameTypeEnum";

    /// <summary>Bytes of one object, 0 when not known</summary>
    private static int[] SizesSkeleton =>
    [
        0, 16, 16, 24, 0, 8, 0, 4, 8, 8, 8, 24, 1, 104, 16, 8, 144, 16, 8, 64, 16, 8, 96, 16, 0, 0, 16, 0, 0, 8, 8,
        8, 16, 2, 16, 16, 16, 48, 16, 4, 16, 16, 0, 16, 0, 2, 1, 48, 16, 16, 4, 184, 16, 4, 16, 1, 4, 0, 4, 8, 32,
        16, 24, 16, 0, 4, 1, 1, 0, 1, 1, 96, 16, 16, 1, 0,
    ];

    /// <summary>The type hashes the game's own files carry (THSH), for types without template parameters</summary>
    public static readonly Dictionary<string, uint> Hashes = new()
    {
        ["char"] = 0xF96FEE69,
        ["fsnpCustomMeshParameter"] = 0xB8CE6F28,
        ["fsnpCustomMeshParameter::PrimitiveData"] = 0xEFC332DD,
        ["fsnpCustomMeshParameter::TriangleData"] = 0x66FC8424,
        ["fsnpCustomParamCompressedMeshShape"] = 0x522B7B5F,
        ["hkFloat3"] = 0x58BFF339,
        ["hkInt16"] = 0x5CC5D8EA,
        ["hkInt32"] = 0x25D0CEC9,
        ["hkQsTransform"] = 0x3A0557D6,
        ["hkReal"] = 0xE5CD30F2,
        ["hkRefCountedProperties"] = 0xFBE53B91,
        ["hkRefCountedProperties::Entry"] = 0xE5423CCD,
        ["hkRefVariant"] = 0xC20BF585,
        ["hkRootLevelContainer"] = 0x03460805,
        ["hkRootLevelContainer::NamedVariant"] = 0x002AD5A1,
        ["hkStringPtr"] = 0xA1909EF9,
        ["hkUint16"] = 0xF9194383,
        ["hkUint32"] = 0x664BE534,
        ["hkUint8"] = 0xDDD4337B,
        ["hkVector4"] = 0x5C0DE3A9,
        ["hkaAnimationBinding"] = 0x70C9638F,
        ["hkaAnimationContainer"] = 0x8BAC4857,
        ["hkaAnnotationTrack"] = 0x4DA48C7C,
        ["hkaBone"] = 0x29FCA214,
        ["hkaDefaultAnimatedReferenceFrame"] = 0x8B5F2954,
        ["hkaInterleavedUncompressedAnimation"] = 0x7D01FCDF,
        ["hkaSkeleton"] = 0x9B6F5592,
        ["hkaSkeletonMapper"] = 0x6BFFBABF,
        ["hkaSkeletonMapperData::ChainMapping"] = 0xE5AE3D8F,
        ["hkaSkeletonMapperData::SimpleMapping"] = 0x4F926C44,
        ["hkaSplineCompressedAnimation"] = 0x252B187E,
        ["hkaiNavMesh"] = 0x318A3A02,
        ["hkaiNavMesh::Edge"] = 0x7D85CDA2,
        ["hkaiNavMesh::Face"] = 0x97AED99F,
        ["hkaiNavMeshClearanceCache"] = 0xDE0A82C3,
        ["hkaiNavMeshClearanceCache::McpDataInteger"] = 0x78170165,
        ["hkaiNavMeshClearanceCacheSeeding::CacheData"] = 0xFC420505,
        ["hkaiNavMeshClearanceCacheSeeding::CacheDataSet"] = 0x4C3C669F,
        ["hkaiNavMeshStaticTreeFaceIterator"] = 0xCE58ADD3,
        ["hkaiNavVolume"] = 0x01E7A843,
        ["hkaiNavVolume::Cell"] = 0x43D2CE7E,
        ["hkaiNavVolume::Edge"] = 0x91A88FA2,
        ["hkaiNavVolumeStaticTreeCellIterator"] = 0x41F62FAD,
        ["hkaiUserEdgeSetupArray"] = 0x5B32E153,
        ["hkaiUserEdgeUtils::UserEdgeSetup"] = 0x8E726B96,
        ["hkcdCompressedAabbCodecs::Aabb4BytesCodec"] = 0x5FD42BE9,
        ["hkcdCompressedAabbCodecs::Aabb5BytesCodec"] = 0xF8711A82,
        ["hkcdCompressedAabbCodecs::Aabb6BytesCodec"] = 0xE98F37E2,
        ["hkcdDefaultStaticMeshTree::PrimitiveDataRun"] = 0xC01F50E6,
        ["hkcdSimdTree::Node"] = 0xE4C7731E,
        ["hkcdStaticAabbTree"] = 0x774904BB,
        ["hkcdStaticAabbTree::Impl"] = 0x18BB3FEB,
        ["hkcdStaticMeshTree::Primitive"] = 0x384DD2C0,
        ["hkcdStaticMeshTree::Section"] = 0x36A6C417,
        ["hknpBoxShape"] = 0x0BAAA417,
        ["hknpCapsuleShape"] = 0x3133BB09,
        ["hknpCompressedMeshShape"] = 0x7C536949,
        ["hknpCompressedMeshShapeData"] = 0xC838AE83,
        ["hknpConstraintCinfo"] = 0xD51B2E76,
        ["hknpConvexHull::Edge"] = 0x2688F6C5,
        ["hknpConvexHull::Face"] = 0x33804F73,
        ["hknpConvexShape"] = 0x3B9A915E,
        ["hknpCylinderShape"] = 0x12B4D03E,
        ["hknpMaterial"] = 0x63ADC7BF,
        ["hknpMotionProperties"] = 0xF9A85C99,
        ["hknpPhysicsSceneData"] = 0x8D511CB0,
        ["hknpPhysicsSystemData"] = 0xA3617764,
        ["hknpPhysicsSystemData::bodyCinfoWithAttachment"] = 0x801E7619,
        ["hknpRagdollData"] = 0x974AFD73,
        ["hknpRefDragProperties"] = 0xC0E16457,
        ["hknpRefMassDistribution"] = 0x02CD09EF,
        ["hknpShapeInstance"] = 0xEE1F0C22,
        ["hknpShapeMassProperties"] = 0xFB5FA905,
        ["hknpSphereShape"] = 0x6553EF37,
        ["hknpTriangleShape"] = 0xB7774B5D,
        ["hkpHingeConstraintData"] = 0x24899F84,
        ["hkpLimitedHingeConstraintData"] = 0xD7B86827,
        ["hkpPositionConstraintMotor"] = 0xD89D3920,
        ["hkpRagdollConstraintData"] = 0x4F631F5B,
        ["hkpSpringDamperConstraintMotor"] = 0xB8615C40,
        ["hkpVelocityConstraintMotor"] = 0x42B3EC44,
        ["int"] = 0xF2226812,
        ["unsigned int"] = 0x94E0EB06,
        ["unsigned long long"] = 0x20760F81,
    };
}
