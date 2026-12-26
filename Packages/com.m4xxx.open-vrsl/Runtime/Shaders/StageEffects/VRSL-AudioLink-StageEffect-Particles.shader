Shader "VRSL/AudioLink/Stage Effects/Particles"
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
            #define VRSL_AUDIOLINK
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Particles.cginc"
            ENDCG
        }
    }
}
