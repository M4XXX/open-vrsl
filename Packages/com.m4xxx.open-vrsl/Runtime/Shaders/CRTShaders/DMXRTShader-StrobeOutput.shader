Shader "VRSL/DMX CRTs/Strobe Output"
{
    //THIS IS A TIMER, TO KEEP TRACK OF HOW MUCH TIME HAS PASSED FOR THE STROBE
    Properties
    {
        [NoScaleOffset]_DMXTexture("DMX Grid Render Texture (To Control Lights)", 2D) = "white" {}
        _MaxStrobeFreq("Maximum Strobe Frequency", Range(1,100)) = 25
        [Toggle]_EnableCompatibilityMode("Compatibility Mode", Float) = 0
        [Toggle]_NineUniverseMode("Nine Universe Mode", Float) = 0
        [Toggle]_DisableStrobe("Disable All Strobe", Float) = 0
     }

     SubShader
     {
        Lighting Off
        Blend One Zero
        Pass
        {
            Name "Strobe Pass"
            CGPROGRAM
            #include "UnityCustomRenderTexture.cginc"
            #include "UnityCG.cginc"
            #pragma vertex CustomRenderTextureVertexShader
            #pragma fragment frag
            #pragma target 4.5

            #define VRSL_DMX

       // #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/VRSLDMX.cginc"
            Texture2D _Udon_DMXGridRenderTexture;
            Texture2D _Udon_DMXGridStrobeTimer;
            SamplerState VRSL_PointClampSampler;
            float _NineUniverseMode, _EnableCompatibilityMode;
            uint _DisableStrobe;

            #define IF(a, b, c) lerp(b, c, step((fixed) (a), 0));

            float3 getValue(float3 c)
            {
                    float3 value = float3(0,0,0);
                        
                    if(_NineUniverseMode == 1 && _EnableCompatibilityMode != 1)
                    {
                        value.r = c.r;
                        value.g = c.g;
                        value.b = c.b;
                    }
                    else
                    {
                        float3 cRGB = float3(c.r, c.g, c.b);
                        float v = LinearRgbToLuminance(cRGB);
                        value = float3(v,v,v);
                    }
                        return value;
            }

            float4 frag(v2f_customrendertexture IN) : COLOR


            {
                    if(_DisableStrobe > 0){return float4(1,1,1,1);}
                //CHILL FOR 1 SECOND TO ALLOW DATA TO COME IN
                // if (_Time.y > 1.0)
                // {
                    float4 p = _Udon_DMXGridStrobeTimer.SampleLevel(VRSL_PointClampSampler, IN.localTexcoord.xy, 0);
                    float4 s = _Udon_DMXGridRenderTexture.SampleLevel(VRSL_PointClampSampler, IN.localTexcoord.xy, 0);
                    //In nine universe mode every color channel is a universe of its own.
                    float3 phase = _NineUniverseMode == 1 && _EnableCompatibilityMode != 1 ? p.rgb : p.rrr;
                    float3 status = getValue(s.rgb);
                    float3 strobe = step(sin(phase), 0.0);
                    strobe = 1.0 - strobe * step(0.2, status); //Square wave, always on below the minimum channel threshold.
                    return float4(strobe, strobe.r);
                // }

                // else
                // {
                //     return float4(0,0,0,0);
                // }
            }
            ENDCG
         }
    }
    //CustomEditor "VRSLInspector"
}
