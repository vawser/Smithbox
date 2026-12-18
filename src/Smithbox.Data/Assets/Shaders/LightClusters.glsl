// The view split into clusters, each listing the map's lights and the irradiance volumes that may reach it, so a
// pixel only loops over those instead of over all of them. Built each frame by LightClusters.comp, see
// LightClusterPass.cs, whose constants match these. Shared by that shader and FlverShader.frag, which each bind the
// grid themselves (the material buffer, as uvec4 rows).
//
// The grid is LIGHT_CLUSTERS_X x LIGHT_CLUSTERS_Y tiles across the screen, in LIGHT_CLUSTERS_Z slices of view depth
// that grow by the same ratio from the near depth on: the first slice also takes everything nearer, the last
// everything farther. A cluster is LIGHT_CLUSTER_STRIDE rows: a header (x: light count, y: volume count, either
// LIGHT_CLUSTER_OVERFLOW when the cluster had more than it holds), then the lights' and the volumes' indices, eight
// 16 bit indices to a row, in table order (so volumes keep their drawing order, coarse first). The indices count from
// the tables' starts, mapLightStart and irradianceVolumeStart.
#ifndef LIGHT_CLUSTERS_GLSL
#define LIGHT_CLUSTERS_GLSL

#define LIGHT_CLUSTERS_X 16u
#define LIGHT_CLUSTERS_Y 9u
#define LIGHT_CLUSTERS_Z 24u
#define LIGHT_CLUSTER_COUNT (LIGHT_CLUSTERS_X * LIGHT_CLUSTERS_Y * LIGHT_CLUSTERS_Z)

#define LIGHT_CLUSTER_MAX_LIGHTS 128u
#define LIGHT_CLUSTER_MAX_VOLUMES 32u
#define LIGHT_CLUSTER_LIGHT_ROWS (LIGHT_CLUSTER_MAX_LIGHTS / 8u)
#define LIGHT_CLUSTER_VOLUME_ROWS (LIGHT_CLUSTER_MAX_VOLUMES / 8u)
#define LIGHT_CLUSTER_STRIDE (1u + LIGHT_CLUSTER_LIGHT_ROWS + LIGHT_CLUSTER_VOLUME_ROWS)

// A header count for a cluster that had more than it holds: its pixels loop over the whole table instead
#define LIGHT_CLUSTER_OVERFLOW 0xFFFFFFFFu

// No cluster: the point is outside the view, or the grid isn't built this frame
#define LIGHT_CLUSTER_NONE 0xFFFFFFFFu

// The slice of a view depth. depthParams x: the near depth, y: slices per doubling of the depth.
uint LightClusterSlice(float viewDepth, vec4 depthParams)
{
	float slice = floor(log2(max(viewDepth, depthParams.x) / depthParams.x) * depthParams.y);
	return uint(clamp(slice, 0.0, float(LIGHT_CLUSTERS_Z - 1u)));
}

// The view depth where a slice starts, the near depth's multiple
float LightClusterSliceDepth(uint slice, vec4 depthParams)
{
	return depthParams.x * exp2(float(slice) / depthParams.y);
}

// The cluster a world point lies in, or LIGHT_CLUSTER_NONE outside the view. The view depth is the clip w, which a
// perspective projection makes the distance along the view axis whichever way the view faces.
uint LightClusterAt(mat4 projection, mat4 view, vec4 depthParams, vec3 P)
{
	vec4 clip = projection * (view * vec4(P, 1.0));
	if (clip.w <= 0.0)
		return LIGHT_CLUSTER_NONE;

	vec2 ndc = clip.xy / clip.w;
	if (any(greaterThan(abs(ndc), vec2(1.0))))
		return LIGHT_CLUSTER_NONE;

	vec2 grid = vec2(float(LIGHT_CLUSTERS_X), float(LIGHT_CLUSTERS_Y));
	uvec2 tile = uvec2(clamp(floor((ndc * 0.5 + 0.5) * grid), vec2(0.0), grid - 1.0));
	uint slice = LightClusterSlice(clip.w, depthParams);

	return (slice * LIGHT_CLUSTERS_Y + tile.y) * LIGHT_CLUSTERS_X + tile.x;
}

// The 16 bit index at a position of a cluster's packed list
uint LightClusterUnpack(uvec4 row, uint i)
{
	uint word = row[(i >> 1u) & 3u];
	return (i & 1u) == 0u ? (word & 0xFFFFu) : (word >> 16u);
}

#endif
