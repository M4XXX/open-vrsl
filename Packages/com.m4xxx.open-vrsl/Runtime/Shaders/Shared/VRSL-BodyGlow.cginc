#ifndef VRSL_BODY_GLOW
#define VRSL_BODY_GLOW
//Glow in the shape of the lamps of a fixture. It turns with the fixture, gets shorter when seen from the side and is hidden from behind.
//The quad is placed on the lamps: x and y scale = size of the lamp area, z scale = how far the glow reaches, -z = the direction of the light, x = from the first to the last lamp.
//Uses the normal depth test, so it needs no depth texture.

#include "UnityCG.cginc"

struct appdata
{
    float4 vertex : POSITION;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct v2f
{
    float4 vertex : SV_POSITION;
    float2 pos : TEXCOORD0; //Position on the glow, in glow radii
    nointerpolation float2 body : TEXCOORD1; //Half size of the lamp area, in glow radii
    nointerpolation half3 color : TEXCOORD2;
    #ifdef VRSL_BODY_GLOW_LAMPS
        nointerpolation half4 lampsA : TEXCOORD3; //Brightness of each of the 12 lamps
        nointerpolation half4 lampsB : TEXCOORD4;
        nointerpolation half4 lampsC : TEXCOORD5;
    #endif
    #ifdef _ALPHATEST_ON
        float4 screenPos : TEXCOORD6;
    #endif
    UNITY_VERTEX_OUTPUT_STEREO
};

half _RayStrength;
float _DitherStrength;

#include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-Defines.cginc"
#ifdef VRSL_AUDIOLINK
    #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/AudioLink/Shared/VRSL-AudioLink-Functions.cginc"
#else
    #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-DMXFunctions.cginc"
#endif

#ifdef VRSL_AUDIOLINK
    float BodyGlowLamp(int lamp)
    {
        return saturate(GetLampAmplitude(float2((lamp + 0.655) / 12.22, 0.5)));
    }
    half3 BodyGlowLight()
    {
        #ifdef VRSL_BODY_GLOW_LAMPS
            return 1;
        #else
            return BodyGlowLamp(0);
        #endif
    }
#else
    float BodyGlowLamp(int lamp)
    {
        float dimmer = getValueAtCoords(getDMXChannel() + 3 + lamp, _Udon_DMXGridRenderTexture);
        return isDMX() == 1 ? dimmer * dimmer : 1.0;
    }
    float3 BodyGlowRGB(uint channel)
    {
        return float3(getValueAtCoords(channel, _Udon_DMXGridRenderTexture), getValueAtCoords(channel + 1, _Udon_DMXGridRenderTexture), getValueAtCoords(channel + 2, _Udon_DMXGridRenderTexture));
    }
    half3 BodyGlowLight()
    {
        uint dmx = getDMXChannel();
        float3 light = 1.0;
        float intensity = 1.0;
        #if _CHANNELMODE_5CH
            intensity = getValueAtCoords(dmx, _Udon_DMXGridRenderTexture);
            light = BodyGlowRGB(dmx + 1) * (isStrobe() == 1 ? GetStrobeOutputFiveCH(dmx) : 1.0);
        #elif _CHANNELMODE_13CH
            intensity = getValueAtCoords(dmx + 5, _Udon_DMXGridRenderTexture);
            light = BodyGlowRGB(dmx + 7) * (isStrobe() == 1 ? GetStrobeOutput(dmx) : 1.0);
        #elif _CHANNELMODE_15CH
            light = BodyGlowRGB(dmx);
        #else
            intensity = getValueAtCoords(dmx, _Udon_DMXGridRenderTexture);
        #endif
        return isDMX() == 1 ? light * intensity * intensity : 1.0;
    }
#endif

v2f vert(appdata v)
{
    v2f o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(v2f, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

    float3 tint = getEmissionColor().rgb;
    tint /= max(1.0, max(tint.r, max(tint.g, tint.b))); //Keeps the hue of very bright colors
    float3 color = tint * BodyGlowLight() * _FixtureMaxIntensity * getGlobalIntensity() * getFinalIntensity() * _UniversalIntensity;

    float4x4 objectToView = mul(UNITY_MATRIX_V, UNITY_MATRIX_M);
    float3 pivot = objectToView._m03_m13_m23;
    float3 halfLength = objectToView._m00_m10_m20 * 0.5;
    float3 halfHeight = objectToView._m01_m11_m21 * 0.5;
    float3 back = objectToView._m02_m12_m22;
    float radius = max(length(back), 0.0001);
    float distanceToEye = max(length(pivot), 0.0001);
    float3 ray = unity_OrthoParams.w > 0.5 ? float3(0, 0, -1) : pivot / distanceToEye;

    float3 axisX = halfLength - ray * dot(halfLength, ray);
    float bodyX = length(axisX);
    axisX /= max(bodyX, 0.0001);
    float3 axisY = cross(axisX, ray);
    axisY *= dot(axisY, halfHeight) < 0.0 ? -1.0 : 1.0;
    float bodyY = abs(dot(halfHeight, axisY));

    color *= smoothstep(0.0, 0.4, dot(back / radius, ray)); //Only visible from the front of the lamps
    color *= smoothstep(0.05, 0.5, distanceToEye);

    float2 corner = v.vertex.xy > 0.0 ? 1.0 : -1.0;
    float2 offset = corner * (float2(bodyX, bodyY) + radius);
    float3 pos = pivot + axisX * offset.x + axisY * offset.y;
    //Moves the glow in front of the nearest end of the fixture without changing its size on the screen.
    float forward = radius * 0.5 + abs(dot(halfLength, ray)) + abs(dot(halfHeight, ray));
    if(unity_OrthoParams.w > 0.5) { pos.z += forward; }
    else { pos *= 1.0 - min(forward, distanceToEye * 0.7) / distanceToEye; }

    o.vertex = max(color.r, max(color.g, color.b)) < 0.004 ? float4(0, 0, 0, 0) : mul(UNITY_MATRIX_P, float4(pos, 1.0));
    o.pos = offset / radius;
    o.body = float2(bodyX, bodyY) / radius;
    o.color = color;
    #ifdef VRSL_BODY_GLOW_LAMPS
        o.lampsA = half4(BodyGlowLamp(0), BodyGlowLamp(1), BodyGlowLamp(2), BodyGlowLamp(3));
        o.lampsB = half4(BodyGlowLamp(4), BodyGlowLamp(5), BodyGlowLamp(6), BodyGlowLamp(7));
        o.lampsC = half4(BodyGlowLamp(8), BodyGlowLamp(9), BodyGlowLamp(10), BodyGlowLamp(11));
    #endif
    #ifdef _ALPHATEST_ON
        o.screenPos = ComputeScreenPos(o.vertex);
    #endif
    return o;
}

half4 frag(v2f i) : SV_Target
{
    float2 outside = sign(i.pos) * max(abs(i.pos) - i.body, 0.0); //Zero on the lamps
    half falloff = saturate(1.0 - length(outside));
    half glow = falloff * falloff;
    glow *= glow * falloff;
    glow += _RayStrength * tex2D(_MainTex, outside * 0.5 + 0.5).r * falloff * (1.0 - glow);
    #ifdef VRSL_BODY_GLOW_LAMPS
        float lamp = clamp((i.pos.x / max(i.body.x, 0.0001) * 0.5 + 0.5) * 12.0 - 0.5, 0.0, 11.0);
        half4 weightsA = saturate(1.0 - abs(lamp - float4(0, 1, 2, 3)));
        half4 weightsB = saturate(1.0 - abs(lamp - float4(4, 5, 6, 7)));
        half4 weightsC = saturate(1.0 - abs(lamp - float4(8, 9, 10, 11)));
        glow *= dot(i.lampsA, weightsA) + dot(i.lampsB, weightsB) + dot(i.lampsC, weightsC);
    #endif
    #ifdef _ALPHATEST_ON
        float2 pixel = i.screenPos.xy / i.screenPos.w * _ScreenParams.xy;
        float4x4 dither = float4x4(1, 9, 3, 11, 13, 5, 15, 7, 4, 12, 2, 10, 16, 8, 14, 6) / 17.0;
        clip(glow * _DitherStrength - dither[(uint)pixel.x % 4][(uint)pixel.y % 4]);
    #endif
    return half4(i.color * glow, 0.0);
}
#endif
