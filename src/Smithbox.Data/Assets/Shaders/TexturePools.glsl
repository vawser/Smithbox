// The bindless texture pools' sizes, and the clamps every index into them goes through. An index past the end of a
// descriptor array is undefined: robust buffer and image access don't cover it, and on AMD it reads another object's
// descriptor memory, which loses the device. Freed material and lighting data can hold any value, so every index from
// data is clamped. Slot 0 of each pool is its default texture.
// Must match SceneRenderer (TexturePoolSize, CubeTexturePoolSize, VolumeTexturePoolSize), checked by a unit test.
#ifndef TEXTURE_POOLS_GLSL
#define TEXTURE_POOLS_GLSL

#define TEXTURE_POOL_SIZE 32768u
#define CUBE_TEXTURE_POOL_SIZE 500u
#define VOLUME_TEXTURE_POOL_SIZE 2048u

int TextureIndex(uint tex)
{
	return tex < TEXTURE_POOL_SIZE ? int(tex) : 0;
}

int CubeTextureIndex(uint tex)
{
	return tex < CUBE_TEXTURE_POOL_SIZE ? int(tex) : 0;
}

int VolumeTextureIndex(uint tex)
{
	return tex < VOLUME_TEXTURE_POOL_SIZE ? int(tex) : 0;
}

#endif
