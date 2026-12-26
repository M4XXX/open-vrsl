Shader "VRSL/Stage Effects/Beam"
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
            #define VRSL_DMX
            #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture-Beam.cginc"
            ENDCG
        }
    }
}
