Shader "VRSL/Stage Effects/Particles"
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
        [Header(Effect)]
        [KeywordEnum(CO2,Sparks,Flame,Confetti)] _Effect ("Effect", Float) = 0
        _Height ("Height", Range(0.2,20)) = 4
        _Lifetime ("Lifetime", Range(0.2,12)) = 1
        _ParticleSize ("Particle Size", Range(0.001,1)) = 0.2
        _Rainbow ("Colorful Confetti", Range(0,1)) = 1
        _Pivot ("Nozzle Position", Vector) = (0,0,0,0)
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination Blend", Float) = 10
        [Enum(Off,0,On,1)] _ZWrite ("Write Depth", Float) = 0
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
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+50" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            //This pass has no light mode, so it is drawn by the built-in pipeline and by URP.
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            ZTest LEqual
            Cull Off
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
            #pragma shader_feature_local _EFFECT_CO2 _EFFECT_SPARKS _EFFECT_FLAME _EFFECT_CONFETTI
            #define VRSL_DMX
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Particles.cginc"
            ENDCG
        }
    }
}
