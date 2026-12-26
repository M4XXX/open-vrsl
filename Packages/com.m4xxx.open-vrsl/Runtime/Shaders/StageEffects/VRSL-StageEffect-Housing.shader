Shader "VRSL/Stage Effects/Housing"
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
        [Header(DMX)]
        [Toggle] _EnableDMX ("Enable DMX (set by the fixture script)", Int) = 0
        _DMXChannel ("DMX Channel (set by the fixture script)", Int) = 0
        [Toggle] _EnableStrobe ("Enable Strobe", Int) = 0
        [Toggle] _NineUniverseMode ("Extended Universe Mode", Int) = 0
        [Toggle] _EnableCompatibilityMode ("Legacy Grid", Int) = 0
        [Toggle] _EnableVerticalMode ("Vertical Grid", Int) = 0
        [HideInInspector] _UseRawGrid ("Use Raw Grid", Int) = 1
        [HideInInspector] _EnableFineChannels ("Fine Channels", Int) = 0
        [HideInInspector] _FixtureRotationX ("Tilt Offset", Float) = 0
        [HideInInspector] _FixtureBaseRotationY ("Pan Offset", Float) = 0
        [HideInInspector] _MaxMinPanAngle ("Pan Range", Float) = 90
        [HideInInspector] _MaxMinTiltAngle ("Tilt Range", Float) = 90
        [HideInInspector] _PanInvert ("Invert Pan", Int) = 0
        [HideInInspector] _TiltInvert ("Invert Tilt", Int) = 0
        [Header(Fixture. Use the same settings in all materials of a fixture.)]
        [KeywordEnum(Tube,Strobe,BeamBar,Head,Matrix,Kinetic)] _Fixture ("Fixture", Float) = 0
        [Enum(All Lamps,0,Chase Or Character,1,From The Center Or Rings,2,Back And Forth Or Rows,3,Alternate Or Columns,4,Random Or Checkerboard,5,Wave Or Sparkle,6)] _Pattern ("Pattern", Float) = 0
        [Enum(All Lamps,0,Chase Or Character,1,From The Center Or Rings,2,Back And Forth Or Rows,3,Alternate Or Columns,4,Random Or Checkerboard,5,Wave Or Sparkle,6)] _LinePattern ("Pattern Of The White Line (hybrid strobe)", Float) = 0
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
            #define VRSL_DMX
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
            #define VRSL_DMX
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
            #define VRSL_DMX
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
            #define VRSL_DMX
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
            #define VRSL_DMX
            #define STAGE_SHADOW
            #define STAGE_BUILTIN
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Housing.cginc"
            ENDCG
        }
    }
}
