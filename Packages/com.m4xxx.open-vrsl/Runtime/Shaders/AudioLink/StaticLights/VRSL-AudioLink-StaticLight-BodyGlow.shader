Shader "VRSL/AudioLink/Standard Static/Body Glow"
{
    Properties
    {
        [Header(Brightness)]
        [HDR] _Emission ("Light Color Tint", Color) = (1,1,1,1)
        _FixtureMaxIntensity ("Glow Brightness", Range(0,5)) = 1
        _RayStrength ("Star Ray Strength", Range(0,3)) = 0
        [NoScaleOffset] _MainTex ("Star Texture", 2D) = "black" {}
        _GlobalIntensity ("Global Intensity (set by the fixture script)", Range(0,1)) = 0
        _GlobalIntensityBlend ("Global Intensity Blend", Range(0,1)) = 1
        _FinalIntensity ("Final Intensity", Range(0,1)) = 1
        _UniversalIntensity ("Universal Intensity", Range(0,1)) = 1
        [Header(AudioLink)]
        [Toggle] _EnableAudioLink ("Enable AudioLink (set by the fixture script)", Float) = 0
        _Band ("Band", Float) = 0
        _BandMultiplier ("Band Multiplier", Range(1,15)) = 1
        _Delay ("Delay", Float) = 0
        _NumBands ("Num Bands", Float) = 4
        [Toggle] _EnableColorChord ("Enable Color Chord Tinting", Int) = 0
        [Toggle] _UseTraditionalSampling ("Use Traditional Texture Sampling", Int) = 0
        [Toggle] _EnableColorTextureSample ("Enable Color Texture Sampling", Int) = 0
        _SamplingTexture ("Texture To Sample From for Color", 2D) = "white" {}
        _RenderTextureMultiplier ("Render Texture Multiplier", Range(1,10)) = 1
        _TextureColorSampleX ("X coordinate to sample the texture from", Range(0,1)) = 0.5
        _TextureColorSampleY ("Y coordinate to sample the texture from", Range(0,1)) = 0.5
        [Toggle] _EnableThemeColorSampling ("Enable Theme Color Sampling", Int) = 0
        _ThemeColorTarget ("Choose Theme Color", Int) = 0
        [Header(Lamps. Use the same settings as in the fixture material.)]
        [Toggle(_TWELVE_LAMPS)] _TwelveLamps ("12 Separate Lamps", Float) = 0
        [Enum(Off,0,Chase,1,From The Center,2,Level Meter,3,Bass To Treble,4,Flash,5)] _LampPattern ("Lamp Pattern", Float) = 0
        _LampDelay ("Lamp Delay", Range(0,11)) = 4
        [Header(Low Quality Mode)]
        [Toggle(_ALPHATEST_ON)] _UseDither ("Dithering", Float) = 0
        _DitherStrength ("Dither Strength", Range(0,10)) = 2
        [Enum(Off,0,On,1)] _AlphaToCoverage ("Alpha To Coverage", Int) = 0
        [Enum(Off,0,One,1)] _BlendDst ("Destination Blend Mode", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+200" "IgnoreProjector" = "True" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            AlphaToMask [_AlphaToCoverage]
            ZWrite Off
            ZTest LEqual
            Blend One [_BlendDst]
            Cull Off
            Lighting Off
            Tags { "LightMode" = "UniversalForward" }
            Stencil
            {
                Ref 142
                Comp NotEqual
                Pass Keep
            }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _ALPHATEST_ON
            #pragma shader_feature_local _ _TWELVE_LAMPS
            #define VRSL_AUDIOLINK
            #define VRSL_FLARE
            #if _TWELVE_LAMPS
                #define VRSL_BODY_GLOW_LAMPS
            #endif
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-BodyGlow.cginc"
            ENDCG
        }
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+200" "IgnoreProjector" = "True" }
        Pass
        {
            AlphaToMask [_AlphaToCoverage]
            ZWrite Off
            ZTest LEqual
            Blend One [_BlendDst]
            Cull Off
            Lighting Off
            Tags { "LightMode" = "Always" }
            Stencil
            {
                Ref 142
                Comp NotEqual
                Pass Keep
            }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _ALPHATEST_ON
            #pragma shader_feature_local _ _TWELVE_LAMPS
            #define VRSL_AUDIOLINK
            #define VRSL_FLARE
            #if _TWELVE_LAMPS
                #define VRSL_BODY_GLOW_LAMPS
            #endif
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-BodyGlow.cginc"
            ENDCG
        }
    }
}
