#nullable enable
namespace Andre.Formats.GameRead;

/// <summary>
/// Facts about the game's own Havok types which a single file doesn't carry. Taken from all of the vanilla files:
/// an animation holds type numbers only, and the types are in the compendium of its binder.
/// </summary>
internal static class HkxKnownTypes
{
    public sealed record Compendium(string[] Names, int[] Sizes);

    /// <summary>
    /// The types behind each compendium ID of the game. Every compendium numbers its types alike (the ones without root
    /// motion just end at 216), except the one of c4751, whose animation is an interleaved one.
    /// </summary>
    public static readonly Dictionary<ulong, Compendium> Compendiums = Build();

    private static Dictionary<ulong, Compendium> Build()
    {
        Compendium spline = new(Names.Split('|'), Sizes);
        var names = (string[])spline.Names.Clone();
        var sizes = (int[])spline.Sizes.Clone();
        names[216] = "hkaInterleavedUncompressedAnimation";
        sizes[216] = 0x60;
        return new Dictionary<ulong, Compendium>
        {
            [0x45DC5F39AF7EF4FB] = spline, // skeletons
            [0x9262D92EFD1C5A7B] = spline, // animations without root motion
            [0xFB655A0AC683C8BB] = spline, // animations with root motion
            [0x3C48583554EF7E0B] = new Compendium(names[..217], sizes[..217]),
        };
    }

    private const string Names =
        "-1|hkRootLevelContainer|hkArray|hkRootLevelContainer::NamedVariant|hkContainerHeapAllocator|T*|int|" +
        "hkStringPtr|hkRefVariant|char*|hkReferencedObject|T*|hkBaseObject|hkPropertyBag|hkUint16|" +
        "hkDefaultPropertyBag|T*|unsigned short|hkHashMap|bool|hkHashBase|hkPropertyId|hkReflect::Any|" +
        "hkHashMapDetail::MapTuple|hkArray|hkHashMapDetail::Index|hkPtrAndInt|hkReflect::QualifiedType|" +
        "unsigned char|T[N]|hkTuple|T*|T*|hkPropertyDesc|unsigned int|T*|hkReflect::Type|T*|hkUintReal|void|" +
        "const char*|hkFlags|hkPropertyFlags::Enum|hkUint32|char|hkaAnimationContainer|hkArray|hkArray|hkArray|" +
        "hkArray|hkArray|hkRefPtr|T*|hkRefPtr|T*|hkRefPtr|T*|hkRefPtr|T*|hkRefPtr|T*|hkaSkeleton|T*|hkaAnimation|" +
        "T*|hkaAnimationBinding|T*|hkaBoneAttachment|T*|hkaMeshBinding|T*|hkArray|hkArray|hkArray|hkArray|" +
        "hkArray|hkArray|hkArray|hkEnum|hkReal|hkRefPtr|hkArray|hkEnum|hkMatrix4|hkInt16|hkRefPtr|hkArray|" +
        "hkArray|T*|hkaBone|T*|hkQsTransform|T*|T*|T*|hkaSkeleton::LocalFrameOnBone|T*|hkaSkeleton::Partition|T*|" +
        "hkaAnimation::AnimationType|hkInt32|float|hkaAnimatedReferenceFrame|T*|hkaAnnotationTrack|T*|" +
        "hkaAnimationBinding::BlendHint|hkInt8|hkMatrix4f|short|hkxMesh|T*|hkaMeshBinding::Mapping|T*|" +
        "hkTransform|T*|hkBool|hkQsTransformf|hkRefPtr|hkEnum|hkArray|signed char|hkMatrix4Impl|hkArray|hkArray|" +
        "hkTransformf|hkVector4f|hkQuaternionf|hkLocalFrame|T*|" +
        "hkaAnimatedReferenceFrame::hkaReferenceFrameTypeEnum|hkaAnnotationTrack::Annotation|T*|hkRefPtr|T*|" +
        "hkRefPtr|T*|hkRotationf|hkxMeshSection|T*|hkxMesh::UserChannelInfo|T*|hkRotationImpl|hkRefPtr|hkArray|" +
        "hkRefPtr|hkArray|hkArray|hkArray|hkArray|hkxAttributeHolder|hkxVertexBuffer|T*|hkRefPtr|T*|hkxMaterial|" +
        "T*|T*|hkRefPtr|T*|T*|hkMeshBoneIndexMapping|T*|hkArray|hkxVertexBuffer::VertexData|hkxVertexDescription|" +
        "hkxIndexBuffer|T*|hkArray|hkVector4|hkArray|T[N]|hkEnum|hkEnum|hkUlong|hkArray|hkxVertexAnimation|T*|" +
        "hkxAttributeGroup|T*|hkArray|hkArray|hkArray|hkArray|hkArray|hkEnum|hkxMaterial::TextureStage|T*|T*|" +
        "hkxMaterial::UVMappingAlgorithm|hkxMaterial::Transparency|hkUint8|unsigned long long|" +
        "hkxMaterial::Property|T*|hkArray|hkArray|hkArray|T*|T*|T*|T*|hkxVertexDescription::ElementDecl|T*|" +
        "hkxIndexBuffer::IndexType|hkEnum|T*|hkxVertexAnimation::UsageMap|T*|hkxAttribute|T*|hkEnum|hkEnum|" +
        "hkxMaterial::TextureType|hkxVertexDescription::DataType|hkxVertexDescription::DataUsage|" +
        "hkaSplineCompressedAnimation|hkaDefaultAnimatedReferenceFrame|hkArray|T*";

    /// <summary>Bytes of one object, 0 when not known</summary>
    private static int[] Sizes =>
    [
        0, 16, 16, 24, 1, 8, 4, 8, 8, 8, 24, 8, 8, 8, 2, 72, 8, 2, 32, 1, 32, 8, 32, 48, 16, 16, 8, 8, 1, 16, 48,
        8, 8, 24, 4, 8, 0, 8, 4, 0, 8, 4, 4, 4, 1, 104, 16, 16, 16, 16, 16, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 144, 8,
        64, 8, 96, 8, 128, 8, 88, 8, 16, 16, 16, 16, 16, 16, 16, 4, 4, 8, 16, 1, 64, 2, 8, 16, 16, 8, 16, 8, 48, 8,
        8, 8, 16, 8, 16, 8, 4, 4, 4, 32, 8, 24, 8, 4, 1, 64, 2, 56, 8, 16, 8, 64, 8, 1, 48, 8, 1, 16, 1, 64, 16,
        16, 64, 16, 16, 24, 8, 4, 16, 8, 8, 8, 8, 8, 48, 120, 8, 56, 8, 48, 8, 16, 8, 16, 16, 16, 16, 40, 144, 8,
        8, 8, 224, 8, 8, 8, 8, 8, 16, 8, 16, 104, 16, 72, 8, 16, 16, 16, 8, 4, 1, 8, 16, 208, 8, 24, 8, 16, 16, 16,
        16, 16, 1, 16, 8, 8, 4, 4, 1, 8, 8, 8, 16, 16, 16, 8, 8, 8, 8, 24, 8, 4, 4, 8, 4, 8, 16, 8, 2, 2, 4, 4, 4,
        184, 96, 16, 8,
    ];

    /// <summary>The type hashes the game's own files carry (THSH), for types without template parameters</summary>
    public static readonly Dictionary<string, uint> Hashes = new()
    {
        ["char"] = 0xF96FEE69,
        ["float"] = 0xBBFF8FBC,
        ["fsnpCustomMeshParameter"] = 0x06DA91AD,
        ["fsnpCustomMeshParameter::PrimitiveData"] = 0x11C315F5,
        ["fsnpCustomMeshParameter::TriangleData"] = 0x66FC8424,
        ["fsnpCustomParamCompressedMeshShape"] = 0xA1BA49A4,
        ["hclBendLinkConstraintSet"] = 0x0B71726D,
        ["hclBendLinkConstraintSet::Link"] = 0x7A709E4C,
        ["hclBendStiffnessConstraintSet"] = 0x682FB685,
        ["hclBendStiffnessConstraintSet::Link"] = 0x10652053,
        ["hclBoneSpaceDeformer::FourBlendEntryBlock"] = 0x60C3715E,
        ["hclBoneSpaceDeformer::LocalBlockPN"] = 0x4D6B6942,
        ["hclBoneSpaceDeformer::LocalBlockPNT"] = 0x47486614,
        ["hclBoneSpaceDeformer::OneBlendEntryBlock"] = 0x86098F81,
        ["hclBoneSpaceDeformer::TwoBlendEntryBlock"] = 0x9D64AC28,
        ["hclBoneSpaceMeshMeshDeformPNOperator"] = 0xD34A10AF,
        ["hclBoneSpaceSkinPNOperator"] = 0xDC303068,
        ["hclBoneSpaceSkinPNTOperator"] = 0xD1702D09,
        ["hclBufferDefinition"] = 0x953FC788,
        ["hclCapsuleShape"] = 0x16B69064,
        ["hclClothContainer"] = 0x316F5AFF,
        ["hclClothData"] = 0xEC372022,
        ["hclClothState"] = 0xC0419C38,
        ["hclClothState::BufferAccess"] = 0x2C7F082F,
        ["hclClothState::TransformSetAccess"] = 0x38B145C8,
        ["hclCollidable"] = 0xFF96AD80,
        ["hclCompressibleLinkConstraintSet"] = 0x2AF6B19F,
        ["hclCompressibleLinkConstraintSet::Link"] = 0x53B4DA97,
        ["hclCopyVerticesOperator"] = 0x785ECCAF,
        ["hclGatherAllVerticesOperator"] = 0x4AB4B03A,
        ["hclGatherSomeVerticesOperator"] = 0xF8EE0535,
        ["hclGatherSomeVerticesOperator::VertexPair"] = 0x24BF2D9E,
        ["hclInputConvertOperator"] = 0xF1590053,
        ["hclLocalRangeConstraintSet"] = 0xD070B333,
        ["hclLocalRangeConstraintSet::LocalConstraint"] = 0x8DED09EB,
        ["hclMoveParticlesOperator"] = 0xC1B631C2,
        ["hclMoveParticlesOperator::VertexParticlePair"] = 0xE8D03049,
        ["hclObjectSpaceDeformer::FiveBlendEntryBlock"] = 0xA8A6348F,
        ["hclObjectSpaceDeformer::FourBlendEntryBlock"] = 0x059D6741,
        ["hclObjectSpaceDeformer::LocalBlockP"] = 0x664B27AD,
        ["hclObjectSpaceDeformer::LocalBlockPN"] = 0x37B6017B,
        ["hclObjectSpaceDeformer::LocalBlockPNT"] = 0x328FA36F,
        ["hclObjectSpaceDeformer::OneBlendEntryBlock"] = 0xD1AB89C4,
        ["hclObjectSpaceDeformer::ThreeBlendEntryBlock"] = 0xE4E09BBC,
        ["hclObjectSpaceDeformer::TwoBlendEntryBlock"] = 0xAAC6C333,
        ["hclObjectSpaceMeshMeshDeformPNOperator"] = 0x8424E684,
        ["hclObjectSpaceMeshMeshDeformPNTOperator"] = 0x4848B8D6,
        ["hclObjectSpaceMeshMeshDeformPOperator"] = 0x02DF305B,
        ["hclObjectSpaceSkinPNOperator"] = 0xD9594550,
        ["hclObjectSpaceSkinPNTOperator"] = 0xC16C80A2,
        ["hclOutputConvertOperator"] = 0xE04FB511,
        ["hclScratchBufferDefinition"] = 0xAF80663A,
        ["hclShadowBufferDefinition"] = 0x3204A167,
        ["hclSimClothData"] = 0x532D1B3A,
        ["hclSimClothData::CollidablePinchingData"] = 0xC0BA62D9,
        ["hclSimClothData::ParticleData"] = 0x930E7C34,
        ["hclSimClothPose"] = 0xCF493A44,
        ["hclSimpleMeshBoneDeformOperator"] = 0x9B494745,
        ["hclSimpleMeshBoneDeformOperator::TriangleBonePair"] = 0xAB9965EC,
        ["hclSimulateOperator"] = 0x73231060,
        ["hclSimulateOperator::Config"] = 0xD4CE7D24,
        ["hclStandardLinkConstraintSet"] = 0xF319C1A6,
        ["hclStandardLinkConstraintSet::Link"] = 0x8B25949E,
        ["hclStateDependencyGraph"] = 0x8909E21D,
        ["hclStateDependencyGraph::Branch"] = 0x8C67C5F5,
        ["hclStretchLinkConstraintSet"] = 0x9EDB3AF0,
        ["hclStretchLinkConstraintSet::Link"] = 0xA1FC19F4,
        ["hclTaperedCapsuleShape"] = 0x3C6CBC67,
        ["hclTransformSetDefinition"] = 0x1B31A162,
        ["hclTransformSetUsage::TransformTracker"] = 0xB422B3ED,
        ["hclTransitionConstraintSet"] = 0x028569FF,
        ["hclTransitionConstraintSet::PerParticle"] = 0x4ED78F19,
        ["hclUpdateAllVertexFramesOperator"] = 0xE0747865,
        ["hclUpdateSomeVertexFramesOperator"] = 0xA2C52002,
        ["hclUpdateSomeVertexFramesOperator::Triangle"] = 0xE3504AA4,
        ["hclVolumeConstraintMx"] = 0xFACC9943,
        ["hclVolumeConstraintMx::ApplyBatchData"] = 0xCE2EF7A1,
        ["hclVolumeConstraintMx::ApplySingleData"] = 0x4DF9C414,
        ["hclVolumeConstraintMx::FrameBatchData"] = 0xE7622ACE,
        ["hclVolumeConstraintMx::FrameSingleData"] = 0x72566B4E,
        ["hkBool"] = 0x817CF306,
        ["hkInt16"] = 0x5CC5D8EA,
        ["hkInt32"] = 0x25D0CEC9,
        ["hkMatrix4"] = 0x450DA43C,
        ["hkQsTransform"] = 0xE086948F,
        ["hkReal"] = 0xE5CD30F2,
        ["hkRefCountedProperties"] = 0x9D3E5900,
        ["hkRefCountedProperties::Entry"] = 0xF31715CA,
        ["hkRefVariant"] = 0x144CB56C,
        ["hkRootLevelContainer"] = 0xA0F984BC,
        ["hkRootLevelContainer::NamedVariant"] = 0x0B4FF8F0,
        ["hkStringPtr"] = 0xA1909EF9,
        ["hkUint16"] = 0xF9194383,
        ["hkUint32"] = 0x664BE534,
        ["hkUint8"] = 0xDDD4337B,
        ["hkVector4"] = 0xC2B7E409,
        ["hkVector4f"] = 0xB54AA116,
        ["hkaAnimationBinding"] = 0x1E09F23C,
        ["hkaAnimationContainer"] = 0x8BAC0E54,
        ["hkaAnnotationTrack"] = 0x2D78E852,
        ["hkaBone"] = 0x29FCA214,
        ["hkaDefaultAnimatedReferenceFrame"] = 0xAAD341EF,
        ["hkaInterleavedUncompressedAnimation"] = 0x6F985EAD,
        ["hkaSkeleton"] = 0x6328EC6A,
        ["hkaSplineCompressedAnimation"] = 0xD1E9BBE6,
        ["hkaiNavMesh"] = 0xFB23ADA9,
        ["hkaiNavMesh::Edge"] = 0x4FF371B3,
        ["hkaiNavMesh::Face"] = 0x97AED99F,
        ["hkaiNavMeshClearanceCache"] = 0x35F5D6A6,
        ["hkaiNavMeshClearanceCache::McpDataInteger"] = 0x78170165,
        ["hkaiNavMeshClearanceCacheSeeding::CacheData"] = 0x3F9F673F,
        ["hkaiNavMeshClearanceCacheSeeding::CacheDataSet"] = 0x19911582,
        ["hkaiStaticTreeNavMeshQueryMediator"] = 0xCC26B520,
        ["hkaiUserEdgeSetupArray"] = 0x9EDEC25F,
        ["hkaiUserEdgeUtils::UserEdgeSetup"] = 0x6176A7E7,
        ["hkcdCompressedAabbCodecs::Aabb4BytesCodec"] = 0xAF5DC778,
        ["hkcdCompressedAabbCodecs::Aabb5BytesCodec"] = 0x624BA1E8,
        ["hkcdCompressedAabbCodecs::Aabb6BytesCodec"] = 0x1FACEC57,
        ["hkcdDefaultStaticMeshTree::PrimitiveDataRun"] = 0xC01F50E6,
        ["hkcdSimdTree::Node"] = 0x8C79E5CE,
        ["hkcdStaticAabbTree"] = 0xC4F59168,
        ["hkcdStaticAabbTree::Impl"] = 0x71A6B790,
        ["hkcdStaticMeshTree::Primitive"] = 0x384DD2C0,
        ["hkcdStaticMeshTree::Section"] = 0x0FC0F973,
        ["hknpBoxShape"] = 0xE70F3817,
        ["hknpCompressedMeshShape"] = 0x87986DEE,
        ["hknpCompressedMeshShapeData"] = 0x3578A812,
        ["hknpConstraintCinfo"] = 0x809B36BB,
        ["hknpConvexPolytopeShape"] = 0xF1BD170D,
        ["hknpConvexPolytopeShape::Connectivity"] = 0xA12DDCE7,
        ["hknpConvexPolytopeShape::Connectivity::Edge"] = 0xA816B6F7,
        ["hknpConvexPolytopeShape::Face"] = 0xEAAD8C84,
        ["hknpCylinderShape"] = 0xFE6E4714,
        ["hknpMaterial"] = 0xDCE1B222,
        ["hknpMotionProperties"] = 0x7928832C,
        ["hknpPhysicsSceneData"] = 0xCBAD926B,
        ["hknpPhysicsSystemData"] = 0x9D844619,
        ["hknpPhysicsSystemData::bodyCinfoWithAttachment"] = 0xB5DE5B8D,
        ["hknpRefDragProperties"] = 0x57292AC5,
        ["hknpRefMassDistribution"] = 0xDDD014B7,
        ["hknpShapeInstance"] = 0x6F07CD1F,
        ["hknpShapeMassProperties"] = 0xB770AB38,
        ["hknpTriangleShape"] = 0x7F9F4E95,
        ["hkpFixedConstraintData"] = 0xD46D873D,
        ["hkpRagdollConstraintData"] = 0xCC851329,
        ["hkpWheelConstraintData"] = 0x19423C08,
        ["hkxAnimatedFloat"] = 0xA7D6DB11,
        ["hkxAttribute"] = 0x8FCA8C49,
        ["hkxAttributeGroup"] = 0x23D4170C,
        ["hkxCamera"] = 0xA04EA54C,
        ["hkxNode"] = 0xDB87E568,
        ["hkxScene"] = 0x4EA54684,
        ["hkxSparselyAnimatedBool"] = 0xF6DFF90D,
        ["hkxSparselyAnimatedString"] = 0xAF87C302,
        ["int"] = 0xF2226812,
        ["unsigned int"] = 0x94E0EB06,
        ["unsigned long long"] = 0x20760F81,
    };
}
