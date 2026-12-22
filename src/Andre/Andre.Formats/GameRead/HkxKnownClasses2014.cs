#nullable enable
namespace Andre.Formats.GameRead;

/// <summary>
/// The Havok classes in Dark Souls III: every one of HavokTypeRegistry20140100.xml whose name is also in the executable
/// </summary>
internal static class HkxKnownClasses2014
{
    public static readonly HashSet<string> Names = [.. (
        "CustomBoneFixModifier CustomClipGenerator CustomLookAtTwistModifier CustomLookAtTwistModifierTwistParam " +
        "CustomManualSelectorGenerator CustomManualSelectorGeneratorInternalState CustomMeshParameter " +
        "CustomMeshTriangleParameter CustomParamStorageExtendedMeshShape CustomParamStorageMeshShape CustomSprjGenerator " +
        "CustomTimeActGenerator CustomTransitionEffect fsnpCustomMeshParameter fsnpCustomMeshParameterPrimitiveData " +
        "fsnpCustomMeshParameterTriangleData fsnpCustomParamCompressedMeshShape hclAntiPinchConstraintSet " +
        "hclAntiPinchConstraintSetPerParticle hclBendLinkConstraintSet hclBendLinkConstraintSetLink hclBendLinkConstraintSetMx " +
        "hclBendLinkConstraintSetMxBatch hclBendLinkConstraintSetMxSingle hclBendLinkSetupObject hclBendStiffnessConstraintSet " +
        "hclBendStiffnessConstraintSetLink hclBendStiffnessConstraintSetMx hclBendStiffnessConstraintSetMxBatch " +
        "hclBendStiffnessConstraintSetMxSingle hclBendStiffnessSetupObject hclBlendSetupObject hclBlendSomeVerticesOperator " +
        "hclBlendSomeVerticesOperatorBlendEntry hclBonePlanesConstraintSet hclBonePlanesConstraintSetBonePlane " +
        "hclBonePlanesSetupObject hclBonePlanesSetupObjectGlobalPlane hclBonePlanesSetupObjectPerParticleAngle " +
        "hclBonePlanesSetupObjectPerParticlePlane hclBoneSpaceDeformer hclBoneSpaceDeformerFourBlendEntryBlock " +
        "hclBoneSpaceDeformerLocalBlockP hclBoneSpaceDeformerLocalBlockPN hclBoneSpaceDeformerLocalBlockPNT " +
        "hclBoneSpaceDeformerLocalBlockPNTB hclBoneSpaceDeformerLocalBlockUnpackedP hclBoneSpaceDeformerLocalBlockUnpackedPN " +
        "hclBoneSpaceDeformerLocalBlockUnpackedPNT hclBoneSpaceDeformerLocalBlockUnpackedPNTB " +
        "hclBoneSpaceDeformerOneBlendEntryBlock hclBoneSpaceDeformerThreeBlendEntryBlock " +
        "hclBoneSpaceDeformerTwoBlendEntryBlock hclBoneSpaceMeshMeshDeformOperator hclBoneSpaceMeshMeshDeformPNOperator " +
        "hclBoneSpaceMeshMeshDeformPNTBOperator hclBoneSpaceMeshMeshDeformPNTOperator hclBoneSpaceMeshMeshDeformPOperator " +
        "hclBoneSpaceSkinOperator hclBoneSpaceSkinPNOperator hclBoneSpaceSkinPNTBOperator hclBoneSpaceSkinPNTOperator " +
        "hclBoneSpaceSkinPOperator hclBufferDefinition hclBufferLayout hclBufferLayoutBufferElement hclBufferLayoutSlot " +
        "hclBufferSetupObject hclBufferUsage hclCapsuleShape hclClothContainer hclClothData hclClothSetupContainer " +
        "hclClothSetupObject hclClothState hclClothStateBufferAccess hclClothStateSetupObject hclClothStateTransformSetAccess " +
        "hclCollidable hclCompressibleLinkConstraintSet hclCompressibleLinkConstraintSetLink " +
        "hclCompressibleLinkConstraintSetMx hclCompressibleLinkConstraintSetMxBatch hclCompressibleLinkConstraintSetMxSingle " +
        "hclConstraintSet hclConstraintSetSetupObject hclConvexGeometryShape hclConvexHeightFieldShape hclConvexPlanesShape " +
        "hclCopyVerticesOperator hclDisplayBufferSetupObject hclEdgeSelectionInput hclGatherAllVerticesOperator " +
        "hclGatherSomeVerticesOperator hclGatherSomeVerticesOperatorVertexPair hclInputConvertOperator " +
        "hclLocalRangeConstraintSet hclLocalRangeConstraintSetLocalConstraint hclLocalRangeSetupObject " +
        "hclMeshBoneDeformOperator hclMeshBoneDeformOperatorTriangleBonePair hclMeshBoneDeformSetupObject " +
        "hclMeshMeshDeformOperator hclMeshMeshDeformOperatorTriangleVertexPair hclMeshMeshDeformSetupObject " +
        "hclMoveFixedParticlesSetupObject hclMoveParticlesOperator hclMoveParticlesOperatorVertexParticlePair " +
        "hclNamedSetupMesh hclNamedTransformSetSetupObject hclObjectSpaceDeformer hclObjectSpaceDeformerFourBlendEntryBlock " +
        "hclObjectSpaceDeformerLocalBlockP hclObjectSpaceDeformerLocalBlockPN hclObjectSpaceDeformerLocalBlockPNT " +
        "hclObjectSpaceDeformerLocalBlockPNTB hclObjectSpaceDeformerLocalBlockUnpackedP " +
        "hclObjectSpaceDeformerLocalBlockUnpackedPN hclObjectSpaceDeformerLocalBlockUnpackedPNT " +
        "hclObjectSpaceDeformerLocalBlockUnpackedPNTB hclObjectSpaceDeformerOneBlendEntryBlock " +
        "hclObjectSpaceDeformerThreeBlendEntryBlock hclObjectSpaceDeformerTwoBlendEntryBlock " +
        "hclObjectSpaceMeshMeshDeformOperator hclObjectSpaceMeshMeshDeformPNOperator hclObjectSpaceMeshMeshDeformPNTBOperator " +
        "hclObjectSpaceMeshMeshDeformPNTOperator hclObjectSpaceMeshMeshDeformPOperator hclObjectSpaceSkinOperator " +
        "hclObjectSpaceSkinPNOperator hclObjectSpaceSkinPNTBOperator hclObjectSpaceSkinPNTOperator hclObjectSpaceSkinPOperator " +
        "hclOperator hclOperatorSetupObject hclOutputConvertOperator hclPlaneShape hclRuntimeConversionInfo " +
        "hclRuntimeConversionInfoElementConversion hclRuntimeConversionInfoSlotConversion hclSceneDataSetupMesh " +
        "hclSceneDataSetupMeshSection hclScratchBufferDefinition hclScratchBufferSetupObject hclSetupMesh hclSetupMeshSection " +
        "hclShadowBufferDefinition hclShape hclSimClothBufferSetupObject hclSimClothData hclSimClothDataCollidablePinchingData " +
        "hclSimClothDataCollidableTransformMap hclSimClothDataLandscapeCollisionData hclSimClothDataOverridableSimulationInfo " +
        "hclSimClothDataParticleData hclSimClothDataTransferMotionData hclSimClothPose hclSimClothSetupObject " +
        "hclSimClothSetupObjectPerInstanceCollidable hclSimClothSetupObjectTransferMotionSetupData " +
        "hclSimpleMeshBoneDeformOperator hclSimpleMeshBoneDeformOperatorTriangleBonePair hclSimpleWindAction " +
        "hclSimulateOperator hclSimulateSetupObject hclSimulationSetupMesh hclSimulationSetupMeshMapOptions " +
        "hclSkeletonTransformSetSetupObject hclSkinOperator hclSkinOperatorBoneInfluence hclSkinSetupObject hclSphereShape " +
        "hclStandardLinkConstraintSet hclStandardLinkConstraintSetLink hclStandardLinkConstraintSetMx " +
        "hclStandardLinkConstraintSetMxBatch hclStandardLinkConstraintSetMxSingle hclStandardLinkSetupObject " +
        "hclStaticDisplayBufferSetupObject hclStaticShadowBufferDefinition hclStorageSetupMesh hclStorageSetupMeshBone " +
        "hclStorageSetupMeshEdgeChannel hclStorageSetupMeshSection hclStorageSetupMeshSectionBoneInfluences " +
        "hclStorageSetupMeshSectionSectionEdgeSelectionChannel hclStorageSetupMeshSectionSectionTriangleSelectionChannel " +
        "hclStorageSetupMeshSectionSectionVertexChannel hclStorageSetupMeshSectionSectionVertexFloatChannel " +
        "hclStorageSetupMeshSectionSectionVertexSelectionChannel hclStorageSetupMeshTriangleChannel " +
        "hclStorageSetupMeshVertexChannel hclStretchLinkConstraintSet hclStretchLinkConstraintSetLink " +
        "hclStretchLinkConstraintSetMx hclStretchLinkConstraintSetMxBatch hclStretchLinkConstraintSetMxSingle " +
        "hclStretchLinkSetupObject hclTaperedCapsuleShape hclToolNamedObjectReference hclTransformSetDefinition " +
        "hclTransformSetSetupObject hclTransformSetUsage hclTransformSetUsageTransformTracker hclTransitionConstraintSet " +
        "hclTransitionConstraintSetPerParticle hclTransitionSetupObject hclTriangleSelectionInput " +
        "hclUpdateAllVertexFramesOperator hclUpdateSomeVertexFramesOperator hclUpdateSomeVertexFramesOperatorTriangle " +
        "hclUpdateVertexFramesSetupObject hclVertexCopySetupObject hclVertexFloatInput hclVertexGatherSetupObject " +
        "hclVertexSelectionInput hclVolumeConstraint hclVolumeConstraintApplyData hclVolumeConstraintFrameData " +
        "hclVolumeConstraintMx hclVolumeConstraintMxApplyBatchData hclVolumeConstraintMxApplySingleData " +
        "hclVolumeConstraintMxFrameBatchData hclVolumeConstraintMxFrameSingleData hclVolumeConstraintSetupObject hkAabb " +
        "hkAabb16 hkAabbHalf hkAabbUint32 hkAlignSceneToNodeOptions hkArrayTypeAttribute hkBaseObject hkBitField " +
        "hkBitFieldBasehkBitFieldStoragehkArrayunsignedinthkContainerHeapAllocator " +
        "hkBitFieldBasehkOffsetBitFieldStoragehkArrayunsignedinthkContainerHeapAllocator " +
        "hkBitFieldStoragehkArrayunsignedinthkContainerHeapAllocator hkClass hkClassEnum hkClassEnumItem hkClassMember hkColor " +
        "hkCompressedMassProperties hkContactPoint hkContactPointMaterial hkCustomAttributes hkCustomAttributesAttribute " +
        "hkDataObjectTypeAttribute hkDescriptionAttribute hkDocumentationAttribute hkFloat16 hkFloat16Transform " +
        "hkFourTransposedPointsf hkFreeListArrayhknpMaterialhknpMaterialId8hknpMaterialFreeListArrayOperations " +
        "hkFreeListArrayhknpMotionPropertieshknpMotionPropertiesId8hknpMotionPropertiesFreeListArrayOperations " +
        "hkFreeListArrayhknpShapeInstancehkHandleshort32767hknpShapeInstanceIdDiscriminant8hknpShapeInstance hkGeometry " +
        "hkGeometryTriangle hkGizmoAttribute hkIndexedTransformSet hkIntRealPair hkLinkAttribute hkLocalFrame " +
        "hkLocalFrameGroup hkMassProperties hkMemoryMeshBody hkMemoryMeshMaterial hkMemoryMeshShape hkMemoryMeshShapeSection " +
        "hkMemoryMeshTexture hkMemoryMeshVertexBuffer hkMemoryResourceContainer hkMemoryResourceHandle " +
        "hkMemoryResourceHandleExternalLink hkMeshBody hkMeshBoneIndexMapping hkMeshMaterial hkMeshSection hkMeshSectionCinfo " +
        "hkMeshShape hkMeshTexture hkMeshTextureRawBufferDescriptor hkMeshVertexBuffer hkModelerNodeTypeAttribute " +
        "hkMonitorStreamColorTable hkMonitorStreamColorTableColorPair hkMonitorStreamFrameInfo hkMonitorStreamStringMap " +
        "hkMonitorStreamStringMapStringMap hkMoppBvTreeShapeBase hkMotionState hkMultiThreadCheck hkMultipleVertexBuffer " +
        "hkMultipleVertexBufferElementInfo hkMultipleVertexBufferLockedElement hkMultipleVertexBufferVertexBufferInfo " +
        "hkOffsetBitField hkOffsetBitFieldStoragehkArrayunsignedinthkContainerHeapAllocator hkPackedVector3 hkPackedVector8_3 " +
        "hkPackfileHeader hkPackfileSectionHeader hkPostFinishAttribute hkQTransform hkQTransformf hkRangeInt32Attribute " +
        "hkRangeRealAttribute hkRefCountedProperties hkRefCountedPropertiesEntry hkReferencedObject hkResourceBase " +
        "hkResourceContainer hkResourceHandle hkRootLevelContainer hkRootLevelContainerNamedVariant hkScriptableAttribute " +
        "hkSemanticsAttribute hkSetIntFloatPair hkSetUint32 hkSetUint64 " +
        "hkSethkIntRealPairhkContainerHeapAllocatorhkMapOperationshkIntRealPair " +
        "hkSetunsignedinthkContainerHeapAllocatorhkMapOperationsunsignedint " +
        "hkSetunsignedlonglonghkContainerHeapAllocatorhkMapOperationsunsignedlonglong hkSimpleLocalFrame hkSimpleProperty " +
        "hkSimplePropertyValue hkSkinBinding hkSkinnedMeshShape hkSkinnedMeshShapeBoneSection hkSkinnedMeshShapeBoneSet " +
        "hkSkinnedMeshShapePart hkSkinnedRefMeshShape hkSphere hkStorageSkinnedMeshShape hkStringObject hkSweptTransformf " +
        "hkUFloat8 hkUiAttribute hkUuid hkVariableTweakingHelper hkVariableTweakingHelperBoolVariableInfo " +
        "hkVariableTweakingHelperIntVariableInfo hkVariableTweakingHelperRealVariableInfo " +
        "hkVariableTweakingHelperVector4VariableInfo hkVertexFormat hkVertexFormatElement hkWorldMemoryAvailableWatchDog " +
        "hkaAngularReferenceFrame hkaAnimatedReferenceFrame hkaAnimation hkaAnimationBinding hkaAnimationContainer " +
        "hkaAnimationPreviewColorContainer hkaAnnotationTrack hkaAnnotationTrackAnnotation hkaBone hkaBoneAttachment " +
        "hkaDefaultAnimatedReferenceFrame hkaDirectionalReferenceFrame hkaFootstepAnalysisInfo " +
        "hkaFootstepAnalysisInfoContainer hkaInterleavedUncompressedAnimation hkaKeyFrameHierarchyUtility " +
        "hkaKeyFrameHierarchyUtilityControlData hkaMeshBinding hkaMeshBindingMapping hkaParameterizedAnimationReferenceFrame " +
        "hkaParameterizedReferenceFrame hkaPredictiveCompressedAnimation " +
        "hkaPredictiveCompressedAnimationTrackCompressionParams hkaQuantizedAnimation " +
        "hkaQuantizedAnimationTrackCompressionParams hkaRagdollInstance hkaReferencePoseAnimation hkaSkeleton " +
        "hkaSkeletonLocalFrameOnBone hkaSkeletonMapper hkaSkeletonMapperData hkaSkeletonMapperDataChainMapping " +
        "hkaSkeletonMapperDataPartitionMappingRange hkaSkeletonMapperDataSimpleMapping hkaSkeletonPartition " +
        "hkaSplineCompressedAnimation hkaSplineCompressedAnimationAnimationCompressionParams " +
        "hkaSplineCompressedAnimationTrackCompressionParams hkaiAabbTreeNavVolumeMediator hkaiAdaptiveRanger " +
        "hkaiAgentTraversalInfo hkaiAstarCostModifier hkaiAstarEdgeFilter hkaiAstarOutputParameters " +
        "hkaiAvoidancePairProperties hkaiAvoidancePairPropertiesPairData hkaiAvoidanceProperties " +
        "hkaiAvoidanceSolverBoundaryObstacle hkaiAvoidanceSolverSphereObstacle hkaiCarver hkaiCharacter hkaiClimbUpAnalyzer " +
        "hkaiConvexHullSilhouetteMerger hkaiConvexSilhouetteSet hkaiCuttingGeometryInfo hkaiDefaultAstarCostModifier " +
        "hkaiDefaultAstarEdgeFilter hkaiDirectedGraphExplicitCost hkaiDirectedGraphExplicitCostEdge " +
        "hkaiDirectedGraphExplicitCostNode hkaiDirectedGraphInstance hkaiDirectedGraphInstanceFreeBlockList " +
        "hkaiDropDownAnalyzer hkaiDuckUnderAnalyzer hkaiDynamicNavMeshQueryMediator hkaiDynamicNavVolumeMediator " +
        "hkaiEdgeGeometry hkaiEdgeGeometryEdge hkaiEdgeGeometryFace hkaiEdgePath hkaiEdgePathEdge " +
        "hkaiEdgePathFollowingCornerInfo hkaiGraphPathSearchParameters hkaiHierarchyUtils hkaiHierarchyUtilsClusterSettings " +
        "hkaiIntervalPartitionLibrary hkaiIntervalPartitionLibraryPartitionRecord hkaiInvertedAabbVolume hkaiJumpAnalyzer " +
        "hkaiLineOfSightUtilDirectPathInput hkaiLineOfSightUtilInputBase hkaiLineOfSightUtilLineOfSightInput " +
        "hkaiLineOfSightUtilLineOfSightOutput hkaiLocalSteeringInput hkaiMaterialPainter hkaiMovementProperties hkaiNavMesh " +
        "hkaiNavMeshCutter hkaiNavMeshCutterMeshInfo hkaiNavMeshCutterSavedConnectivity hkaiNavMeshEdge " +
        "hkaiNavMeshEdgeMatchingParameters hkaiNavMeshFace hkaiNavMeshGenerationSettings " +
        "hkaiNavMeshGenerationSettingsMaterialConstructionPair hkaiNavMeshGenerationSettingsOverrideSettings " +
        "hkaiNavMeshGenerationSettingsRegionPruningSettings hkaiNavMeshGenerationSettingsWallClimbingSettings " +
        "hkaiNavMeshGenerationSnapshot hkaiNavMeshInstance hkaiNavMeshPathRequestInfo hkaiNavMeshPathSearchParameters " +
        "hkaiNavMeshSimplificationSnapshot hkaiNavMeshSimplificationUtilsExtraVertexSettings " +
        "hkaiNavMeshSimplificationUtilsSettings hkaiNavVolume hkaiNavVolumeCell hkaiNavVolumeEdge " +
        "hkaiNavVolumeGenerationSettings hkaiNavVolumeGenerationSettingsChunkSettings " +
        "hkaiNavVolumeGenerationSettingsMaterialConstructionInfo hkaiNavVolumeGenerationSettingsMergingSettings " +
        "hkaiNavVolumeGenerationSnapshot hkaiNavVolumeInstance hkaiNavVolumeInstanceCellInstance hkaiNavVolumePathRequestInfo " +
        "hkaiObstacleGenerator hkaiOverlapManager hkaiOverlapManagerSection hkaiOverlapManagerSectionGeneratorData " +
        "hkaiOverlappingTriangles hkaiOverlappingTrianglesSettings hkaiPath hkaiPathFollowingProperties hkaiPathPathPoint " +
        "hkaiPathfindingUtil hkaiPathfindingUtilFindGraphPathInput hkaiPathfindingUtilFindPathInput " +
        "hkaiPathfindingUtilFindPathOutput hkaiPersistentEdgeKey hkaiPersistentFaceKey hkaiPhysics2012BodyObstacleGenerator " +
        "hkaiPhysics2012BodySilhouetteGenerator hkaiPhysics2012ShapeVolume hkaiPhysicsBodyObstacleGenerator " +
        "hkaiPhysicsBodySilhouetteGenerator hkaiPhysicsBodySilhouetteGeneratorBase hkaiPhysicsShapeVolume hkaiPlaneVolume " +
        "hkaiPointCloudSilhouetteGenerator hkaiReferenceFrame hkaiReferenceFrameAndExtrusion hkaiSearchParameters " +
        "hkaiSearchParametersBufferSizes hkaiSearchParametersSearchBuffers hkaiSilhouetteGenerationParameters " +
        "hkaiSilhouetteGenerator hkaiSilhouetteGeneratorSectionContext hkaiSilhouetteMerger " +
        "hkaiSilhouetteRecorderGraphLoadedEvent hkaiSilhouetteRecorderGraphUnloadedEvent " +
        "hkaiSilhouetteRecorderInstanceLoadedEvent hkaiSilhouetteRecorderInstanceUnloadedEvent " +
        "hkaiSilhouetteRecorderReplayEvent hkaiSilhouetteRecorderSilhouettesSteppedEvent " +
        "hkaiSilhouetteRecorderVolumeLoadedEvent hkaiSilhouetteRecorderVolumeUnloadedEvent " +
        "hkaiSilhouetteRecorderWorldConnectedEvent hkaiSilhouetteReferenceFrame hkaiSimpleObstacleGenerator " +
        "hkaiSimpleSilhouetteMerger hkaiSplitGenerationSnapshot hkaiSplitGenerationUtils hkaiSplitGenerationUtilsSettings " +
        "hkaiStaticTreeNavMeshQueryMediator hkaiStreamingCollection hkaiStreamingCollectionInstanceInfo hkaiStreamingSet " +
        "hkaiStreamingSetGraphConnection hkaiStreamingSetNavMeshConnection hkaiStreamingSetVolumeConnection " +
        "hkaiTraversalAnalysis hkaiTraversalAnalysisInput hkaiTraversalAnalysisInputSection hkaiTraversalAnalysisOutput " +
        "hkaiTraversalAnalysisOutputSection hkaiTraversalAnalysisSettings hkaiTraversalAnalyzer hkaiTraversalAnnotationLibrary " +
        "hkaiTraversalAnnotationLibraryAnnotation hkaiUserEdgePairArray hkaiUserEdgeSetupArray hkaiUserEdgeUtils " +
        "hkaiUserEdgeUtilsObb hkaiUserEdgeUtilsUserEdgePair hkaiUserEdgeUtilsUserEdgeSetup hkaiVaultAnalyzer hkaiVolume " +
        "hkaiVolumePathfindingUtil hkaiVolumePathfindingUtilFindPathInput hkaiVolumePathfindingUtilFindPathOutput hkaiWorld " +
        "hkaiWorldCharacterStepSerializableContext hkbAiControlCancelPathCommand hkbAiControlControlData " +
        "hkbAiControlControlDataBlendable hkbAiControlControlDataNonBlendable hkbAiControlPathToCommand hkbAlignBoneModifier " +
        "hkbAnimatedSkeletonGenerator hkbAssetBundle hkbAssetBundleStringData hkbAttachmentModifier hkbAttachmentSetup " +
        "hkbAttributeModifier hkbAttributeModifierAssignment hkbAuxiliaryNodeInfo hkbBehaviorEventsInfo hkbBehaviorGraph " +
        "hkbBehaviorGraphData hkbBehaviorGraphInternalState hkbBehaviorGraphInternalStateInfo hkbBehaviorGraphStringData " +
        "hkbBehaviorInfo hkbBehaviorInfoIdToNamePair hkbBehaviorReferenceGenerator hkbBindable hkbBlendCurveUtils " +
        "hkbBlenderGenerator hkbBlenderGeneratorChild hkbBlenderGeneratorChildInternalState hkbBlenderGeneratorInternalState " +
        "hkbBlendingTransitionEffect hkbBlendingTransitionEffectInternalState hkbBoneIndexArray hkbBoneWeightArray " +
        "hkbBoolVariableSequencedData hkbBoolVariableSequencedDataSample hkbCameraShakeEventPayload " +
        "hkbCameraVariablesChangedCommand hkbCharacter hkbCharacterAddedInfo hkbCharacterControlCommand " +
        "hkbCharacterControllerModifier hkbCharacterControllerModifierControlData hkbCharacterControllerModifierInternalState " +
        "hkbCharacterControllerSetup hkbCharacterData hkbCharacterInfo hkbCharacterSelectedInfo hkbCharacterSetup " +
        "hkbCharacterSkinInfo hkbCharacterSteppedInfo hkbCharacterStringData hkbCharacterStringDataFileNameMeshNamePair " +
        "hkbClientCharacterState hkbClipGenerator hkbClipGeneratorEcho hkbClipGeneratorInternalState hkbClipTrigger " +
        "hkbClipTriggerArray hkbCombineTransformsModifier hkbCombineTransformsModifierInternalState hkbCompiledExpressionSet " +
        "hkbCompiledExpressionSetToken hkbComputeDirectionModifier hkbComputeDirectionModifierInternalState " +
        "hkbComputeRotationFromAxisAngleModifier hkbComputeRotationFromAxisAngleModifierInternalState " +
        "hkbComputeRotationToTargetModifier hkbComputeRotationToTargetModifierInternalState hkbComputeWorldFromModelModifier " +
        "hkbConstraintSetup hkbContext hkbCustomIdSelector hkbCustomTestGenerator hkbCustomTestGeneratorAnnotatedTypes " +
        "hkbCustomTestGeneratorBoneTypes hkbCustomTestGeneratorComplexTypes hkbCustomTestGeneratorHiddenTypes " +
        "hkbCustomTestGeneratorNestedTypes hkbCustomTestGeneratorNestedTypesBase hkbCustomTestGeneratorSimpleTypes " +
        "hkbDampingModifier hkbDampingModifierInternalState hkbDefaultMessageLog hkbDelayedModifier " +
        "hkbDelayedModifierInternalState hkbDetectCloseToGroundModifier hkbDetectCloseToGroundModifierInternalState " +
        "hkbDockingGenerator hkbDockingGeneratorInternalState hkbEvaluateExpressionModifier " +
        "hkbEvaluateExpressionModifierInternalExpressionData hkbEvaluateExpressionModifierInternalState " +
        "hkbEvaluateHandleModifier hkbEvent hkbEventBase hkbEventDrivenModifier hkbEventDrivenModifierInternalState " +
        "hkbEventInfo hkbEventPayload hkbEventPayloadList hkbEventProperty hkbEventRaisedInfo hkbEventRangeData " +
        "hkbEventRangeDataArray hkbEventSequencedData hkbEventSequencedDataSequencedEvent hkbEventsFromRangeModifier " +
        "hkbEventsFromRangeModifierInternalState hkbExpressionCondition hkbExpressionData hkbExpressionDataArray " +
        "hkbExtractRagdollPoseModifier hkbExtrapolatingTransitionEffect hkbExtrapolatingTransitionEffectInternalState " +
        "hkbFootIkControlData hkbFootIkControlsModifier hkbFootIkControlsModifierLeg hkbFootIkDriverInfo " +
        "hkbFootIkDriverInfoLeg hkbFootIkGains hkbFootIkModifier hkbFootIkModifierInternalLegData hkbFootIkModifierLeg " +
        "hkbGenerator hkbGeneratorOutputListener hkbGeneratorPartitionInfo hkbGeneratorSyncInfo " +
        "hkbGeneratorSyncInfoActiveInterval hkbGeneratorSyncInfoSyncPoint hkbGeneratorTransitionEffect " +
        "hkbGeneratorTransitionEffectInternalState hkbGetHandleOnBoneModifier hkbGetUpModifier hkbGetUpModifierInternalState " +
        "hkbGetWorldFromModelModifier hkbGetWorldFromModelModifierInternalState hkbGravityModifier hkbHandIkControlData " +
        "hkbHandIkControlsModifier hkbHandIkControlsModifierHand hkbHandIkDriverInfo hkbHandIkDriverInfoHand hkbHandIkModifier " +
        "hkbHandIkModifierHand hkbHandle hkbHoldFromBlendingTransitionEffect hkbIntEventPayload hkbIntVariableSequencedData " +
        "hkbIntVariableSequencedDataSample hkbJigglerGroup hkbJigglerModifier hkbJigglerModifierInternalState " +
        "hkbKeyFrameControlData hkbKeyframeBonesModifier hkbKeyframeBonesModifierKeyframeInfo hkbLayer hkbLayerGenerator " +
        "hkbLayerGeneratorInternalState hkbLayerGeneratorLayerInternalState hkbLeanRocketboxCharacterController " +
        "hkbLeanRocketboxCharacterControllerInternalState hkbLinkedSymbolInfo hkbLookAtModifier hkbLookAtModifierInternalState " +
        "hkbManualSelectorGenerator hkbManualSelectorGeneratorInternalState hkbManualSelectorTransitionEffect " +
        "hkbManualSelectorTransitionEffectInternalState hkbMessageLog hkbMirrorModifier hkbMirroredSkeletonInfo hkbModifier " +
        "hkbModifierGenerator hkbModifierList hkbModifierWrapper hkbMoveBoneAttachmentModifier hkbMoveCharacterModifier " +
        "hkbMoveCharacterModifierInternalState hkbNamedEventPayload hkbNamedIntEventPayload hkbNamedRealEventPayload " +
        "hkbNamedStringEventPayload hkbNode hkbNodeInternalStateInfo hkbParametricMotionGenerator " +
        "hkbParticleSystemEventPayload hkbPinBonesGenerator hkbPoseMatchingGenerator hkbPoseMatchingGeneratorInternalState " +
        "hkbPoseStoringGeneratorOutputListener hkbPoseStoringGeneratorOutputListenerStoredPose hkbPoweredRagdollControlData " +
        "hkbPoweredRagdollControlsModifier hkbProceduralBlenderGenerator hkbProjectData hkbProjectStringData " +
        "hkbRadialSelectorGenerator hkbRadialSelectorGeneratorGeneratorInfo hkbRadialSelectorGeneratorGeneratorPair " +
        "hkbRagdollControllerSetup hkbRagdollInterface hkbRaiseEventCommand hkbRealEventPayload hkbRealVariableSequencedData " +
        "hkbRealVariableSequencedDataSample hkbRebuildScriptsCommand hkbReferencePoseGenerator hkbReferencedGeneratorSyncInfo " +
        "hkbRigidBodyRagdollControlData hkbRigidBodyRagdollControlsModifier hkbRigidBodySetup hkbRocketboxCharacterController " +
        "hkbRocketboxCharacterControllerInternalState hkbRoleAttribute hkbRotateCharacterModifier " +
        "hkbRotateCharacterModifierInternalState hkbScriptCondition hkbScriptGenerator hkbSenseHandleModifier " +
        "hkbSenseHandleModifierRange hkbSequence hkbSequenceInternalState hkbSequenceStringData hkbSequencedData " +
        "hkbSetBehaviorCommand hkbSetLocalTimeOfClipGeneratorCommand hkbSetNodePropertyCommand hkbSetSelectedCharacterCommand " +
        "hkbSetWordVariableCommand hkbSetWorldFromModelModifier hkbShapeSetup hkbSimulationControlCommand " +
        "hkbSimulationStateInfo hkbStateChooser hkbStateChooserWrapper hkbStateDependentModifier hkbStateListener " +
        "hkbStateMachine hkbStateMachineActiveTransitionInfo hkbStateMachineDelayedTransitionInfo " +
        "hkbStateMachineEventPropertyArray hkbStateMachineInternalState hkbStateMachineNestedStateMachineData " +
        "hkbStateMachineProspectiveTransitionInfo hkbStateMachineStateInfo hkbStateMachineTimeInterval " +
        "hkbStateMachineTransitionInfo hkbStateMachineTransitionInfoArray hkbStateMachineTransitionInfoReference " +
        "hkbStringCondition hkbStringEventPayload hkbTestIdSelector hkbTimerModifier hkbTimerModifierInternalState " +
        "hkbToolNodeType hkbTransformVectorModifier hkbTransformVectorModifierInternalState hkbTransitionEffect " +
        "hkbTwistModifier hkbVariableBindingSet hkbVariableBindingSetBinding hkbVariableBounds hkbVariableInfo " +
        "hkbVariableValue hkbVariableValueSet hkbWorldEnums hkbWorldFromModelModeData hkbnpPhysicsInterface " +
        "hkbnpRagdollInterface hkbpBalanceModifier hkbpBalanceModifierStepInfo hkbpBalanceRadialSelectorGenerator " +
        "hkbpCatchFallModifier hkbpCatchFallModifierHand hkbpCheckBalanceModifier hkbpCheckRagdollSpeedModifier " +
        "hkbpConstrainRigidBodyModifier hkbpControlledReachModifier hkbpFaceTargetModifier hkbpMoveBoneTowardTargetModifier " +
        "hkbpReachModifier hkbpReachModifierHand hkbpReachTowardTargetModifier hkbpReachTowardTargetModifierHand hkbpTarget " +
        "hkbpTargetRigidBodyModifier hkcdAdf hkcdDynamicAabbTree hkcdDynamicTreeBalanceMetric hkcdDynamicTreeCentroidMetric " +
        "hkcdDynamicTreeCodec18 hkcdDynamicTreeCodec32 hkcdDynamicTreeCodecInt16 hkcdDynamicTreeCodecInt16IntAabb " +
        "hkcdDynamicTreeCodecRawUint hkcdDynamicTreeCodecRawUlong hkcdDynamicTreeCodecRawunsignedint " +
        "hkcdDynamicTreeCodecRawunsignedlong hkcdDynamicTreeDefaultDynamicStoragehkcdDynamicTreeCodec32 " +
        "hkcdDynamicTreeDefaultDynamicStoragehkcdDynamicTreeCodecInt16 " +
        "hkcdDynamicTreeDefaultDynamicStoragehkcdDynamicTreeCodecRawUint " +
        "hkcdDynamicTreeDefaultDynamicStoragehkcdDynamicTreeCodecRawUlong hkcdDynamicTreeDefaultTree32Storage " +
        "hkcdDynamicTreeDefaultTree48Storage hkcdDynamicTreeDefaultTreeInt16Storage hkcdDynamicTreeDefaultTreePtrStorage " +
        "hkcdDynamicTreeDynamicStorage0hkcdDynamicTreeAnisotropicMetrichkcdDynamicTreeCodec32 " +
        "hkcdDynamicTreeDynamicStorage0hkcdDynamicTreeAnisotropicMetrichkcdDynamicTreeCodecInt16 " +
        "hkcdDynamicTreeDynamicStorage0hkcdDynamicTreeAnisotropicMetrichkcdDynamicTreeCodecRawUint " +
        "hkcdDynamicTreeDynamicStorage0hkcdDynamicTreeAnisotropicMetrichkcdDynamicTreeCodecRawUlong " +
        "hkcdDynamicTreeDynamicStorage16 hkcdDynamicTreeDynamicStorage32 hkcdDynamicTreeDynamicStorageInt16 " +
        "hkcdDynamicTreeDynamicStoragePtr hkcdDynamicTreeTreehkcdDynamicTreeDynamicStorage16 " +
        "hkcdDynamicTreeTreehkcdDynamicTreeDynamicStorage32 hkcdDynamicTreeTreehkcdDynamicTreeDynamicStorageInt16 " +
        "hkcdDynamicTreeTreehkcdDynamicTreeDynamicStoragePtr hkcdFourAabb hkcdPlanarCsgOperand hkcdPlanarCsgOperandGeomSource " +
        "hkcdPlanarEntity hkcdPlanarGeometry hkcdPlanarGeometryPlanesCollection hkcdPlanarGeometryPrimitivesCollection28 " +
        "hkcdPlanarGeometryPrimitivesPlane hkcdPlanarSolid hkcdPlanarSolidNode hkcdPlanarSolidNodeStorage hkcdShape " +
        "hkcdShapeDispatchType hkcdShapeInfoCodecType hkcdShapeType hkcdSimdTree hkcdSimdTreeNode hkcdStaticAabbTree " +
        "hkcdStaticMeshTreeBase hkcdStaticMeshTreeBasePrimitive " +
        "hkcdStaticMeshTreeBasePrimitiveDataRunBasehknpCompressedMeshShapeTreeDataRunData " +
        "hkcdStaticMeshTreeBasePrimitiveDataRunBaseunsignedint hkcdStaticMeshTreeBasePrimitiveDataRunBaseunsignedshort " +
        "hkcdStaticMeshTreeBaseSection hkcdStaticMeshTreeBaseSectionDataRuns hkcdStaticMeshTreeBaseSectionPrimitives " +
        "hkcdStaticMeshTreeBaseSectionSharedVertices hkcdStaticMeshTreeDefaultDataRun " +
        "hkcdStaticMeshTreehkcdStaticMeshTreeCommonConfigunsignedintunsignedlonglong1121hknpCompressedMeshShapeTreeDataRun " +
        "hkcdStaticMeshTreehkcdStaticMeshTreeCommonConfigunsignedintunsignedlonglong1121hkpBvCompressedMeshShapeTreeDataRun " +
        "hkcdStaticPvs hkcdStaticPvsBlockHeader hkcdStaticTreeCodec3Axis hkcdStaticTreeCodec3Axis4 hkcdStaticTreeCodec3Axis5 " +
        "hkcdStaticTreeCodec3Axis6 hkcdStaticTreeCodecRaw hkcdStaticTreeDefaultTreeStorage32 hkcdStaticTreeDefaultTreeStorage4 " +
        "hkcdStaticTreeDefaultTreeStorage5 hkcdStaticTreeDefaultTreeStorage6 hkcdStaticTreeDynamicStorage32 " +
        "hkcdStaticTreeDynamicStorage4 hkcdStaticTreeDynamicStorage5 hkcdStaticTreeDynamicStorage6 " +
        "hkcdStaticTreeDynamicStoragehkcdStaticTreeCodec3Axis4 hkcdStaticTreeDynamicStoragehkcdStaticTreeCodec3Axis5 " +
        "hkcdStaticTreeDynamicStoragehkcdStaticTreeCodec3Axis6 hkcdStaticTreeDynamicStoragehkcdStaticTreeCodecRaw " +
        "hkcdStaticTreeTreehkcdStaticTreeDynamicStorage32 hkcdStaticTreeTreehkcdStaticTreeDynamicStorage4 " +
        "hkcdStaticTreeTreehkcdStaticTreeDynamicStorage5 hkcdStaticTreeTreehkcdStaticTreeDynamicStorage6 hknpAction " +
        "hknpArrayAction hknpBallGun hknpBinaryAction hknpBody hknpBodyCinfo hknpBodyQuality hknpBodyQualityLibrary " +
        "hknpBodyReference hknpBreakableConstraintData hknpBridgeConstraintAtom hknpBroadPhaseConfig hknpBroadPhaseConfigLayer " +
        "hknpCapsuleShape hknpCharacterProxyCinfo hknpCharacterRigidBodyCinfo hknpCircularSurfaceVelocity " +
        "hknpCollisionDispatchType hknpCollisionFilter hknpCompositeShape hknpCompoundShape hknpCompoundShapeInternalsKeyMask " +
        "hknpCompoundShapeKeyMask hknpCompressedHeightFieldShape hknpCompressedMeshShape hknpCompressedMeshShapeData " +
        "hknpCompressedMeshShapeInternalsKeyMask hknpCompressedMeshShapeTree hknpCompressedMeshShapeTreeDataRun " +
        "hknpCompressedMeshShapeTreeDataRunData hknpConstraint hknpConstraintCinfo hknpConstraintCollisionFilter " +
        "hknpConvexPolytopeShape hknpConvexPolytopeShapeFace hknpConvexShape hknpDecoratorShape hknpDefaultBroadPhaseConfig " +
        "hknpDefaultExternMeshShapeGeometry hknpDestructionShapeProperties hknpDisableCollisionFilter hknpDummyShape " +
        "hknpDynamicCompoundShape hknpDynamicCompoundShapeData hknpDynamicCompoundShapeTree hknpExternMeshShape " +
        "hknpExternMeshShapeData hknpExternMeshShapeGeometry hknpFirstPersonGun hknpGroupCollisionFilter " +
        "hknpGroupCollisionFilterBasehknpGroupCollisionFilterTypesConfig55516 hknpHeightFieldShape hknpLinearSurfaceVelocity " +
        "hknpLodShape hknpLodShapeLevelOfDetailInfo hknpMalleableConstraintData hknpMaskedShape hknpMaskedShapeMaskWrapper " +
        "hknpMaterial hknpMaterialDescriptor hknpMaterialLibrary hknpMaterialPalette hknpMinMaxQuadTree " +
        "hknpMinMaxQuadTreeMinMaxLevel hknpMotion hknpMotionCinfo hknpMotionProperties hknpMotionPropertiesLibrary " +
        "hknpPairCollisionFilter hknpPairCollisionFilterMapPairFilterKeyOverrideType hknpPhysicsSceneData " +
        "hknpPhysicsSystemData hknpProjectileGun hknpRagdollData hknpRagdollKeyFrameHierarchyUtilityControlData " +
        "hknpRefMaterial hknpRefWorldCinfo hknpScaledConvexShape hknpScaledConvexShapeBase hknpShape hknpShapeInstance " +
        "hknpShapeKeyMask hknpShapeMassProperties hknpShapeSignals hknpShapeTagCodec hknpShapeType " +
        "hknpSparseCompactMapunsignedshort hknpSphereShape hknpStaticCompoundShape hknpStaticCompoundShapeData " +
        "hknpStaticCompoundShapeInternals hknpStaticCompoundShapeKeyMask hknpStaticCompoundShapeTree hknpSurfaceVelocity " +
        "hknpTriangleShape hknpTyremarkPoint hknpTyremarksInfo hknpTyremarksWheel hknpUnaryAction hknpVehicleAerodynamics " +
        "hknpVehicleBrake hknpVehicleData hknpVehicleDataWheelComponentParams hknpVehicleDefaultAerodynamics " +
        "hknpVehicleDefaultAnalogDriverInput hknpVehicleDefaultBrake hknpVehicleDefaultBrakeWheelBrakingProperties " +
        "hknpVehicleDefaultEngine hknpVehicleDefaultSteering hknpVehicleDefaultSuspension " +
        "hknpVehicleDefaultSuspensionWheelSpringSuspensionParameters hknpVehicleDefaultTransmission " +
        "hknpVehicleDefaultVelocityDamper hknpVehicleDriverInput hknpVehicleDriverInputAnalogStatus " +
        "hknpVehicleDriverInputStatus hknpVehicleEngine hknpVehicleInstance hknpVehicleInstanceWheelInfo " +
        "hknpVehicleLinearCastWheelCollide hknpVehicleLinearCastWheelCollideWheelState hknpVehicleRayCastWheelCollide " +
        "hknpVehicleSteering hknpVehicleSuspension hknpVehicleSuspensionSuspensionWheelParameters hknpVehicleTransmission " +
        "hknpVehicleVelocityDamper hknpVehicleWheelCollide hknpWorldCinfo hknpWorldSnapshot hkp2dAngConstraintAtom " +
        "hkp3dAngConstraintAtom hkpAabbPhantom hkpAction hkpAgent1nSector hkpAngConstraintAtom hkpAngFrictionConstraintAtom " +
        "hkpAngLimitConstraintAtom hkpAngMotorConstraintAtom hkpAngularDashpotAction hkpArrayAction " +
        "hkpBallAndSocketConstraintData hkpBallAndSocketConstraintDataAtoms hkpBallGun hkpBallSocketChainData " +
        "hkpBallSocketChainDataConstraintInfo hkpBallSocketConstraintAtom hkpBinaryAction hkpBoxMotion hkpBoxShape " +
        "hkpBreakableBody hkpBreakableBodyController hkpBreakableConstraintData hkpBreakableMaterial hkpBreakableMultiMaterial " +
        "hkpBreakableMultiMaterialInverseMapping hkpBreakableMultiMaterialInverseMappingDescriptor hkpBreakableShape " +
        "hkpBridgeAtoms hkpBridgeConstraintAtom hkpBroadPhaseHandle hkpBvCompressedMeshShape hkpBvCompressedMeshShapeTree " +
        "hkpBvCompressedMeshShapeTreeDataRun hkpBvShape hkpBvTreeShape hkpCachingShapePhantom hkpCallbackConstraintMotor " +
        "hkpCapsuleShape hkpCdBody hkpCenterOfMassChangerModifierConstraintAtom hkpCharacterControllerCinfo hkpCharacterMotion " +
        "hkpCharacterProxyCinfo hkpCharacterRigidBodyCinfo hkpCogWheelConstraintAtom hkpCogWheelConstraintData " +
        "hkpCogWheelConstraintDataAtoms hkpCollidable hkpCollidableBoundingVolumeData hkpCollidableCollidableFilter " +
        "hkpCollisionFilter hkpCollisionFilterList hkpCompressedMeshShape hkpCompressedMeshShapeBigTriangle " +
        "hkpCompressedMeshShapeChunk hkpCompressedMeshShapeConvexPiece hkpConeLimitConstraintAtom hkpConstrainedSystemFilter " +
        "hkpConstraintAtom hkpConstraintChainData hkpConstraintChainInstance hkpConstraintChainInstanceAction " +
        "hkpConstraintCollisionFilter hkpConstraintData hkpConstraintInstance " +
        "hkpConstraintInstanceSmallArraySerializeOverrideType hkpConstraintMotor hkpConvexListFilter hkpConvexListShape " +
        "hkpConvexPieceMeshShape hkpConvexPieceStreamData hkpConvexShape hkpConvexTransformShape hkpConvexTransformShapeBase " +
        "hkpConvexTranslateShape hkpConvexVerticesConnectivity hkpConvexVerticesShape hkpCylinderShape hkpDashpotAction " +
        "hkpDefaultConvexListFilter hkpDefaultWorldMemoryWatchDog hkpDeformableAngConstraintAtom " +
        "hkpDeformableFixedConstraintData hkpDeformableFixedConstraintDataAtoms hkpDeformableLinConstraintAtom " +
        "hkpDisableEntityCollisionFilter hkpDisplayBindingData hkpDisplayBindingDataPhysicsSystem " +
        "hkpDisplayBindingDataRigidBody hkpEntity hkpEntityExtendedListeners hkpEntitySmallArraySerializeOverrideType " +
        "hkpEntitySpuCollisionCallback hkpExtendedMeshShape hkpExtendedMeshShapeBreakableMaterial " +
        "hkpExtendedMeshShapeShapesSubpart hkpExtendedMeshShapeSubpart hkpExtendedMeshShapeTrianglesSubpart hkpFastMeshShape " +
        "hkpFirstPersonGun hkpFixedConstraintData hkpFixedConstraintDataAtoms hkpFixedRigidMotion hkpGenericConstraintData " +
        "hkpGenericConstraintDataScheme hkpGenericConstraintDataSchemeConstraintInfo hkpGravityGun hkpGroupCollisionFilter " +
        "hkpGroupFilter hkpHingeConstraintData hkpHingeConstraintDataAtoms hkpHingeLimitsData hkpHingeLimitsDataAtoms " +
        "hkpIgnoreModifierConstraintAtom hkpKeyframedRigidMotion hkpLimitedForceConstraintMotor hkpLimitedHingeConstraintData " +
        "hkpLimitedHingeConstraintDataAtoms hkpLinConstraintAtom hkpLinFrictionConstraintAtom hkpLinLimitConstraintAtom " +
        "hkpLinMotorConstraintAtom hkpLinSoftConstraintAtom hkpLinearClearanceConstraintData " +
        "hkpLinearClearanceConstraintDataAtoms hkpLinearParametricCurve hkpLinkedCollidable hkpListShape " +
        "hkpListShapeBreakableMaterial hkpListShapeChildInfo hkpMalleableConstraintData hkpMassChangerModifierConstraintAtom " +
        "hkpMaterial hkpMaxSizeMotion hkpMeshMaterial hkpMeshShape hkpMeshShapeSubpart hkpModifierConstraintAtom " +
        "hkpMoppBvTreeShape hkpMoppCode hkpMoppCodeCodeInfo hkpMoppCodeReindexedTerminal hkpMotion hkpMotorAction " +
        "hkpMountedBallGun hkpMouseSpringAction hkpMovingSurfaceModifierConstraintAtom hkpMultiRayShape hkpMultiRayShapeRay " +
        "hkpMultiSphereShape hkpNamedMeshMaterial hkpNullCollisionFilter hkpOverwritePivotConstraintAtom " +
        "hkpPairCollisionFilter hkpPairCollisionFilterMapPairFilterKeyOverrideType hkpPhantom hkpPhantomCallbackShape " +
        "hkpPhysicsData hkpPhysicsSystem hkpPhysicsSystemWithContacts hkpPointToPathConstraintData " +
        "hkpPointToPlaneConstraintData hkpPointToPlaneConstraintDataAtoms hkpPositionConstraintMotor hkpPoweredChainData " +
        "hkpPoweredChainDataConstraintInfo hkpPoweredChainMapper hkpPoweredChainMapperLinkInfo hkpPoweredChainMapperTarget " +
        "hkpPrismaticConstraintData hkpPrismaticConstraintDataAtoms hkpProjectileGun hkpPulleyConstraintAtom " +
        "hkpPulleyConstraintData hkpPulleyConstraintDataAtoms hkpRackAndPinionConstraintAtom hkpRackAndPinionConstraintData " +
        "hkpRackAndPinionConstraintDataAtoms hkpRagdollConstraintData hkpRagdollConstraintDataAtoms hkpRagdollLimitsData " +
        "hkpRagdollLimitsDataAtoms hkpRagdollMotorConstraintAtom hkpRayCollidableFilter hkpRayShapeCollectionFilter " +
        "hkpRemoveTerminalsMoppModifier hkpReorientAction hkpRigidBody hkpRotationalConstraintData " +
        "hkpRotationalConstraintDataAtoms hkpSerializedAgentNnEntry hkpSerializedDisplayMarker hkpSerializedDisplayMarkerList " +
        "hkpSerializedDisplayRbTransforms hkpSerializedDisplayRbTransformsDisplayTransformPair hkpSerializedSubTrack1nInfo " +
        "hkpSerializedTrack1nInfo hkpSetLocalRotationsConstraintAtom hkpSetLocalTransformsConstraintAtom " +
        "hkpSetLocalTranslationsConstraintAtom hkpSetupStabilizationAtom hkpShape hkpShapeBase hkpShapeCollection " +
        "hkpShapeCollectionFilter hkpShapeContainer hkpShapeInfo hkpShapeKeyTable hkpShapeKeyTableBlock hkpShapePhantom " +
        "hkpSimpleBreakableMaterial hkpSimpleContactConstraintAtom hkpSimpleContactConstraintDataInfo hkpSimpleMeshShape " +
        "hkpSimpleMeshShapeTriangle hkpSimpleShapePhantom hkpSingleShapeContainer hkpSoftContactModifierConstraintAtom " +
        "hkpSphereMotion hkpSphereRepShape hkpSphereShape hkpSpringAction hkpSpringDamperConstraintMotor " +
        "hkpStaticCompoundShape hkpStaticCompoundShapeBreakableMaterial hkpStaticCompoundShapeInstance hkpStiffSpringChainData " +
        "hkpStiffSpringChainDataConstraintInfo hkpStiffSpringConstraintAtom hkpStiffSpringConstraintData " +
        "hkpStiffSpringConstraintDataAtoms hkpStorageExtendedMeshShape hkpStorageExtendedMeshShapeMaterial " +
        "hkpStorageExtendedMeshShapeMeshSubpartStorage hkpStorageExtendedMeshShapeShapeSubpartStorage hkpStorageMeshShape " +
        "hkpStorageMeshShapeSubpartStorage hkpThinBoxMotion hkpTransformShape hkpTriangleShape hkpTriggerVolume " +
        "hkpTriggerVolumeEventInfo hkpTwistLimitConstraintAtom hkpTypedBroadPhaseHandle hkpUnaryAction " +
        "hkpVehicleFrictionDescription hkpVehicleFrictionDescriptionAxisDescription hkpVehicleFrictionStatus " +
        "hkpVehicleFrictionStatusAxisStatus hkpVelocityConstraintMotor hkpViscousSurfaceModifierConstraintAtom " +
        "hkpWeldingUtility hkpWheelConstraintData hkpWheelConstraintDataAtoms hkpWheelFrictionConstraintAtom " +
        "hkpWheelFrictionConstraintAtomAxle hkpWheelFrictionConstraintData hkpWheelFrictionConstraintDataAtoms " +
        "hkpWheelFrictionConstraintDataRuntime hkpWorldCinfo hkpWorldObject hkpWrappedConstraintData hkxAnimatedFloat " +
        "hkxAnimatedMatrix hkxAnimatedQuaternion hkxAnimatedVector hkxAttribute hkxAttributeGroup hkxAttributeHolder hkxBlob " +
        "hkxBlobMeshShape hkxCamera hkxEdgeSelectionChannel hkxEnum hkxEnumItem hkxEnvironment hkxEnvironmentVariable " +
        "hkxIndexBuffer hkxLight hkxMaterial hkxMaterialEffect hkxMaterialProperty hkxMaterialShader hkxMaterialShaderSet " +
        "hkxMaterialTextureStage hkxMesh hkxMeshSection hkxMeshUserChannelInfo hkxNode hkxNodeAnnotationData " +
        "hkxNodeSelectionSet hkxScene hkxSkinBinding hkxSparselyAnimatedBool hkxSparselyAnimatedEnum hkxSparselyAnimatedInt " +
        "hkxSparselyAnimatedString hkxSpline hkxSplineControlPoint hkxTextureFile hkxTextureInplace " +
        "hkxTriangleSelectionChannel hkxVertexAnimation hkxVertexAnimationUsageMap hkxVertexBuffer hkxVertexBufferVertexData " +
        "hkxVertexDescription hkxVertexDescriptionElementDecl hkxVertexFloatDataChannel hkxVertexIntDataChannel " +
        "hkxVertexSelectionChannel hkxVertexVectorDataChannel"        ).Split(' ')];
}
