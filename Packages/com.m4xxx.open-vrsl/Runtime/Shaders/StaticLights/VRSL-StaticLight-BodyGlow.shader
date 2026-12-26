Shader "VRSL/Standard Static/Body Glow"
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
        [Header(DMX)]
        [Toggle] _EnableDMX ("Enable DMX (set by the fixture script)", Int) = 0
        _DMXChannel ("DMX Channel (set by the fixture script)", Int) = 0
        [KeywordEnum(1CH,5CH,13CH,15CH)] _ChannelMode ("Channel Mode", Float) = 2
        [Toggle] _EnableStrobe ("Enable Strobe", Int) = 0
        [Toggle] _NineUniverseMode ("Extended Universe Mode", Int) = 0
        [Toggle] _EnableCompatibilityMode ("Legacy Grid", Int) = 0
        [Toggle] _EnableVerticalMode ("Vertical Grid", Int) = 0
        [HideInInspector] _UseRawGrid ("Use Raw Grid", Int) = 1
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
            #pragma shader_feature_local _CHANNELMODE_1CH _CHANNELMODE_5CH _CHANNELMODE_13CH _CHANNELMODE_15CH
            #define VRSL_DMX
            #define VRSL_FLARE
            #if _CHANNELMODE_15CH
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
            #pragma shader_feature_local _CHANNELMODE_1CH _CHANNELMODE_5CH _CHANNELMODE_13CH _CHANNELMODE_15CH
            #define VRSL_DMX
            #define VRSL_FLARE
            #if _CHANNELMODE_15CH
                #define VRSL_BODY_GLOW_LAMPS
            #endif
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-BodyGlow.cginc"
            ENDCG
        }
    }
}
