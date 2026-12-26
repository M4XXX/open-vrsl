Shader "VRSL/AudioLink/Stage Effects/Housing"
{
    Properties
    {
        [Header(Brightness)]
        [HDR] _Emission ("Light Color Tint", Color) = (1,1,1,1)
        _FixtureMaxIntensity ("Brightness", Range(0,5)) = 1
        _GlobalIntensity ("Global Intensity (set by the fixture script)", Range(0,1)) = 0
        _GlobalIntensityBlend ("Global Intensity Blend", Range(0,1)) = 1
        _FinalIntensity ("Final Intensity", Range(0,1)) = 1
        _UniversalIntensity ("Universal Intensity", Range(0,1)) = 1
        _LampBrightness ("Lamp Brightness", Range(0,20)) = 3
        [NoScaleOffset] _DetailTex ("Panels And Labels (smoothness in alpha)", 2D) = "white" {}
        [NoScaleOffset] [Normal] _DetailNormal ("Panels And Labels Normal Map", 2D) = "bump" {}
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
        [Header(Automatic Movement)]
        _SweepTilt ("Tilt Range", Range(0,120)) = 0
        _SweepPan ("Pan Range", Range(0,180)) = 0
        _SweepSpeed ("Speed", Range(0,5)) = 0.6
        _SweepSpread ("Difference Between Neighbors", Range(0,3)) = 0.5
        _TiltOffset ("Tilt Offset", Range(-180,180)) = 0
        _PanOffset ("Pan Offset", Range(-180,180)) = 0
        _HeightFromMusic ("Height Follows The Music (kinetic lights)", Range(0,1)) = 0
        [Header(Fixture. Use the same settings in all materials of a fixture.)]
        [KeywordEnum(Tube,Strobe,BeamBar,Head,Matrix,Kinetic)] _Fixture ("Fixture", Float) = 0
        [Enum(All Lamps,0,Chase Or Character,1,From The Center Or Rings,2,Level Meter,3,Bass To Treble Or Columns,4,Flash Or Checkerboard,5,Sparkle,6)] _Pattern ("Pattern", Float) = 0
        [Enum(All Lamps,0,Chase Or Character,1,From The Center Or Rings,2,Level Meter,3,Bass To Treble Or Columns,4,Flash Or Checkerboard,5,Sparkle,6)] _LinePattern ("Pattern Of The White Line (hybrid strobe)", Float) = 0
        _PatternSpeed ("Pattern Speed", Range(-4,4)) = 1
        _Character ("Character (matrix panel, 0 to 63)", Range(0,63)) = 33
        [NoScaleOffset] _FontTex ("Font (matrix panel)", 2D) = "black" {}
        _Pivot ("Center Of The Tilt Movement", Vector) = (0,0,0,0)
        _DropMin ("Shortest Cable (kinetic lights)", Float) = 0.3
        _DropMax ("Longest Cable (kinetic lights)", Float) = 3
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "DisableBatching" = "True" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma shader_feature_local _FIXTURE_TUBE _FIXTURE_STROBE _FIXTURE_BEAMBAR _FIXTURE_HEAD _FIXTURE_MATRIX _FIXTURE_KINETIC
            #pragma multi_compile_fog
            #define VRSL_AUDIOLINK
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Housing.cginc"
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma shader_feature_local _FIXTURE_TUBE _FIXTURE_STROBE _FIXTURE_BEAMBAR _FIXTURE_HEAD _FIXTURE_MATRIX _FIXTURE_KINETIC
            #define VRSL_AUDIOLINK
            #define STAGE_SHADOW
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Housing.cginc"
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "DepthOnly" }
            ColorMask 0
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma shader_feature_local _FIXTURE_TUBE _FIXTURE_STROBE _FIXTURE_BEAMBAR _FIXTURE_HEAD _FIXTURE_MATRIX _FIXTURE_KINETIC
            #define VRSL_AUDIOLINK
            #define STAGE_SHADOW
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Housing.cginc"
            ENDCG
        }
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "DisableBatching" = "True" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma shader_feature_local _FIXTURE_TUBE _FIXTURE_STROBE _FIXTURE_BEAMBAR _FIXTURE_HEAD _FIXTURE_MATRIX _FIXTURE_KINETIC
            #pragma multi_compile_fog
            #pragma multi_compile _ VERTEXLIGHT_ON
            #define VRSL_AUDIOLINK
            #define STAGE_BUILTIN
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Housing.cginc"
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask RGBA
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma shader_feature_local _FIXTURE_TUBE _FIXTURE_STROBE _FIXTURE_BEAMBAR _FIXTURE_HEAD _FIXTURE_MATRIX _FIXTURE_KINETIC
            #define VRSL_AUDIOLINK
            #define STAGE_SHADOW
            #define STAGE_BUILTIN
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Housing.cginc"
            ENDCG
        }
    }
}
