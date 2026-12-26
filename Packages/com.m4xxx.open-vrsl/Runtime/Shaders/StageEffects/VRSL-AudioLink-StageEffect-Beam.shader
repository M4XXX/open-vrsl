Shader "VRSL/AudioLink/Stage Effects/Beam"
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
        [Header(Beam)]
        _ConeWidth ("Zoom (set by the fixture script)", Range(0,5.5)) = 0
        _BeamLength ("Length", Range(1,60)) = 15
        _BeamRadius ("Radius At The Lens", Range(0.001,0.5)) = 0.04
        _BeamAngleMin ("Narrowest Angle", Range(0,60)) = 1
        _BeamAngleMax ("Widest Angle", Range(0,60)) = 12
        [Enum(Off,0,3 Beams,2,4 Beams,3,5 Beams,4,6 Beams,5,7 Beams,6,8 Beams,7)] _Prism ("Prism (beam mover)", Float) = 0
        _PrismAngle ("Prism Angle", Range(0,30)) = 6
        _PrismSpeed ("Prism Speed (AudioLink)", Range(-5,5)) = 0.5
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
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+100" "IgnoreProjector" = "True" "DisableBatching" = "True" }
        Pass
        {
            //This pass has no light mode, so it is drawn by the built-in pipeline and by URP.
            Blend One One
            ZWrite Off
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
            #pragma shader_feature_local _FIXTURE_TUBE _FIXTURE_STROBE _FIXTURE_BEAMBAR _FIXTURE_HEAD _FIXTURE_MATRIX _FIXTURE_KINETIC
            #define VRSL_AUDIOLINK
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Beam.cginc"
            ENDCG
        }
    }
}
