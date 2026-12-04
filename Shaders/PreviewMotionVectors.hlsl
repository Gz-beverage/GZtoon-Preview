#ifndef GZ_PREVIEW_MOTION_VECTORS_INCLUDED
#define GZ_PREVIEW_MOTION_VECTORS_INCLUDED

#include "PreviewInput.hlsl"

// Connect the URP motion-vector pass to the same alpha clip used by the forward pass.
#define _ALPHATEST_ON 1
#define _BaseMap_ST _BaseTex_ST
#define SampleAlbedoAlpha(uv, textureAndSampler) PreviewBase(uv)
#define Alpha(alpha, color, cutoff) PreviewClip(alpha)
#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ObjectMotionVectors.hlsl"
#undef Alpha
#undef SampleAlbedoAlpha
#undef _BaseMap_ST
#undef _ALPHATEST_ON

#endif
