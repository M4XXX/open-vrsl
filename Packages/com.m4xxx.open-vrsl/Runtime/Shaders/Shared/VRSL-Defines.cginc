//MOVER LIGHT SYSTEM DEFINES
float _BlindingAngleMod;
sampler2D _MainTex; 

#ifndef VRSL_SURFACE
    float4 _MainTex_ST;
// #else
//     float _MaxMinPanAngle;
//     float _MaxMinTiltAngle;
#endif

#ifdef VRSL_DMX
    uint _UseRawGrid, _EnableExtraChannels;
    uniform float4 _Udon_DMXGridRenderTexture_TexelSize;
    sampler2D _Udon_DMXGridRenderTexture, _Udon_DMXGridRenderTextureMovement, _Udon_DMXGridStrobeOutput, _Udon_DMXGridSpinTimer;
    float _SpinSpeed;

    #ifdef FIXTURE_EMIT
        Texture2D   _Udon_VRSL_GI_LightTexture;
        uniform float4  _Udon_VRSL_GI_LightTexture_TexelSize;
        SamplerState    VRSL_PointClampSampler;
        int     _Udon_VRSL_GI_LightCount;
        float _VRSLSpecularStrength;
        float _VRSLGlossiness;
    #endif

#endif
#ifdef VRSL_AUDIOLINK
    uniform float4 _AudioSpectrum_TexelSize; 
    uniform sampler2D _AudioSpectrum;
    sampler2D _SamplingTexture;
#endif

//SamplerState sampler_point_repeat;
int _IsEven;
#if !defined(VOLUMETRIC_YES) && !defined(PROJECTION_YES)
    sampler2D _MetallicGlossMap;
    sampler2D _BumpMap, _InsideConeNormalMap, _SceneAlbedo;
#endif

#ifdef FIXTURE_EMIT
    sampler2D _DecorativeEmissiveMap;
    float _DecorativeEmissiveMapStrength;
    float4 _DecorativeEmissiveMap_ST;
#endif


float4 _Color;
float _Metallic;
float _Glossiness;
float _BumpScale;
float _XOffset, _YOffset, _Fade, _FeatherOffset;
uint _PureEmissiveToggle;
float _RealtimeGIStrength;

float _StripeSplit, _StripeSplit2, _StripeSplit3, _StripeSplit4, _StripeSplit5, _StripeSplit6, _StripeSplit7;
float _StripeSplitScroll;
float _StripeSplitStrength, _StripeSplitStrength2, _StripeSplitStrength3, _StripeSplitStrength4, _StripeSplitStrength5, _StripeSplitStrength6, _StripeSplitStrength7;
float4 _FixtureLensOrigin;
//float _ProjectionNormalBlur;

float4x4 _viewToWorld;
float _MinimumBeamRadius;


#if defined(VOLUMETRIC_YES)

    #ifdef _HQ_MODE
        sampler2D _NoiseTexHigh;
    #else
        sampler2D _NoiseTex;
    #endif

    float _Noise2StretchInside;
    float _Noise2Stretch;
    float _Noise2X;
    float _Noise2Y;
    float _Noise2Z;
    float _Noise2Power;

    float _Noise2StretchInsideDefault;
    float _Noise2StretchDefault;
    float _Noise2XDefault;
    float _Noise2YDefault;
    float _Noise2ZDefault;
    float _Noise2PowerDefault;

    float _Noise2StretchInsidePotato;
    float _Noise2StretchPotato;
    float _Noise2XPotato;
    float _Noise2YPotato;
    float _Noise2ZPotato;
    float _Noise2PowerPotato;
    
    
#endif

    #ifdef _HQ_MODE
        float4 _NoiseTexHigh_ST;
    #else
        float4 _NoiseTex_ST;
    #endif

float _NoisePower, _NoiseSeed;
uint _ToggleMagicNoise;


float _SpecularLMOcclusion;
float _SpecLMOcclusionAdjust;
float _TriplanarFalloff;
float _LMStrength;
float _RTLMStrength;
int _TextureSampleMode;
int _LightProbeMethod;
float _Saturation, _SaturationLength, _LensMaxBrightness, _UniversalIntensity;
uint _EnableCompatibilityMode, _EnableVerticalMode;
uint _GoboBeamSplitEnable;


uniform const float compatSampleYAxis = 0.019231;
uniform const float standardSampleYAxis = 0.00762;
//float _FixtureRotationX;
//float _FixtureBaseRotationY;
float4 _FixtureRotationOrigin;
float _FixtureMaxIntensity;
//float _MaxMinPanAngle;
//float _MaxMinTiltAngle;
float _ProjectionIntensity;
float _ProjectionRange;
float4 _ProjectionRangeOrigin;
float _ProjectionFade, _ProjectionFadeCurve, _ProjectionDistanceFallOff;
float _AlphaProjectionIntensity;

//float _FinalStrobeFreq, _NewTimer;

// int _EnableDMX;
// int _EnableStrobe;
UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
uniform float4 _CameraDepthTexture_TexelSize;

//Mobile GPUs only have a depth texture when the control panel requests it, and never in mirrors.
float _Udon_VRSLNoDepth, _Udon_VRSLNoMirrorDepth, _VRChatMirrorMode;
#if defined(SHADER_API_MOBILE)
    #define VRSL_DEPTH_AVAILABLE (_Udon_VRSLNoDepth < 0.5 && _VRChatMirrorMode < 0.5)
#else
    //On PC, mirrors only have their own depth texture when there is a depth light in the scene.
    #define VRSL_DEPTH_AVAILABLE (_Udon_VRSLNoMirrorDepth < 0.5 || _VRChatMirrorMode < 0.5)
#endif
//Moves projection geometry just in front of the far plane. Otherwise the end of a projection is cut off when it is
//farther away than the camera can see, which leaves a dark hole. Use VRSL_BEHIND_PROJECTION in the fragment shader.
inline float4 VRSLProjectionPosition(float4 clipPos)
{
    float nearOffset = 0.01 * _ProjectionParams.y;
    #if UNITY_REVERSED_Z
        clipPos.z = nearOffset;
    #else
        clipPos.z = clipPos.w - nearOffset;
    #endif
    return clipPos;
}
//True if the scene is farther away than the projection geometry, so it is outside of the projection.
#define VRSL_BEHIND_PROJECTION(sceneEyeDepth, clipPos) ((sceneEyeDepth) > (clipPos).w)
//Collapses depth based geometry when there is no depth to project onto.
#define VRSL_REQUIRE_DEPTH(clipPos) clipPos = VRSL_DEPTH_AVAILABLE ? VRSLProjectionPosition(clipPos) : float4(0,0,0,0);
//Projections multiply the surface they hit, which needs HDR to get bright. Without HDR (Android and iOS) the control
//panel sets the blend source to One. The light is then added as if it hit a dark gray surface, and keeps its color.
float _ProjectionBlendSrc;
#define VRSL_ASSUMED_SURFACE_BRIGHTNESS 0.03
inline float4 VRSLProjectionOutput(float4 col)
{
    if(_ProjectionBlendSrc == 1)
    {
        col.rgb *= VRSL_ASSUMED_SURFACE_BRIGHTNESS;
        col.rgb /= max(1.0, max(col.r, max(col.g, col.b)));
    }
    return col;
}
sampler2D _LightMainTex, _ProjectionMainTex;
float4 _LightMainTex_ST;
float _ProjectionUVMod, _UseWorldNorm, _ProjectionRotation, _ProjectionUVMod2, _ProjectionUVMod3, _ProjectionUVMod4, _ProjectionUVMod5, _ProjectionUVMod6, _ProjectionUVMod7, _ProjectionUVMod8;
//float _ProjectionSelection;
float4 _ProjectionMainTex_ST;
float _ModX;
float _ModY;
float  _ConeSync, _ProjectionShadowHarshness, _BlindingStrength;
//float _StrobeFreq;

float _PulseSpeed, _BlendSrc, _BlendDst, _BlendOp;
float _FadeStrength, _FadeAmt, _DistFade, _ProjectionMaxIntensity, _IntensityCutoff;
float _InnerFadeStrength, _InnerIntensityCurve, _FixutreIntensityMultiplier;
float _RedMultiplier, _GreenMultiplier, _BlueMultiplier;

int _EnableStaticEmissionColor;
float4 _StaticEmission;
float _ProjectionCutoff, _ProjectionOriginCutoff, _GradientMod, _GradientModGOBO;
float _ClippingThreshold, _RenderTextureMultiplier;
//Instanced Properties

UNITY_INSTANCING_BUFFER_START(Props)
    #ifdef VRSL_DMX
        UNITY_DEFINE_INSTANCED_PROP(uint, _DMXChannel)
        UNITY_DEFINE_INSTANCED_PROP(uint, _NineUniverseMode)
        UNITY_DEFINE_INSTANCED_PROP(uint, _EnableDMX)
        UNITY_DEFINE_INSTANCED_PROP(uint, _EnableFineChannels)
        UNITY_DEFINE_INSTANCED_PROP(uint, _LegacyGoboRange)
    #endif
    #ifdef VRSL_AUDIOLINK
        UNITY_DEFINE_INSTANCED_PROP(float, _EnableAudioLink)
        UNITY_DEFINE_INSTANCED_PROP(float, _EnableColorChord)
        UNITY_DEFINE_INSTANCED_PROP(float, _NumBands)
        UNITY_DEFINE_INSTANCED_PROP(float, _Band)
        UNITY_DEFINE_INSTANCED_PROP(float, _BandMultiplier)
        UNITY_DEFINE_INSTANCED_PROP(float, _Delay)
        UNITY_DEFINE_INSTANCED_PROP(uint, _EnableColorTextureSample)
        UNITY_DEFINE_INSTANCED_PROP(float, _TextureColorSampleX)
        UNITY_DEFINE_INSTANCED_PROP(float, _TextureColorSampleY)
        UNITY_DEFINE_INSTANCED_PROP(float, _SpinSpeed)
        UNITY_DEFINE_INSTANCED_PROP(float, _ThemeColorTarget)
        UNITY_DEFINE_INSTANCED_PROP(uint, _EnableThemeColorSampling)
        UNITY_DEFINE_INSTANCED_PROP(uint, _UseTraditionalSampling)
    #endif
    UNITY_DEFINE_INSTANCED_PROP(uint, _PanInvert)
    UNITY_DEFINE_INSTANCED_PROP(uint, _TiltInvert)
    UNITY_DEFINE_INSTANCED_PROP(uint, _EnableStrobe)
    UNITY_DEFINE_INSTANCED_PROP(uint, _EnableSpin)
    UNITY_DEFINE_INSTANCED_PROP(float, _StrobeFreq)
    UNITY_DEFINE_INSTANCED_PROP(float, _FixtureRotationX)
    UNITY_DEFINE_INSTANCED_PROP(float, _FixtureBaseRotationY)
    UNITY_DEFINE_INSTANCED_PROP(uint, _ProjectionSelection)
    UNITY_DEFINE_INSTANCED_PROP(float4, _Emission)
    UNITY_DEFINE_INSTANCED_PROP(float, _ConeWidth)
    UNITY_DEFINE_INSTANCED_PROP(float, _ConeLength)
    UNITY_DEFINE_INSTANCED_PROP(float, _GlobalIntensity)
    UNITY_DEFINE_INSTANCED_PROP(float, _GlobalIntensityBlend)
    UNITY_DEFINE_INSTANCED_PROP(float, _FinalIntensity)
    UNITY_DEFINE_INSTANCED_PROP(float, _MaxConeLength)
    UNITY_DEFINE_INSTANCED_PROP(float, _MaxMinPanAngle)
    UNITY_DEFINE_INSTANCED_PROP(float, _MaxMinTiltAngle)
UNITY_INSTANCING_BUFFER_END(Props)

