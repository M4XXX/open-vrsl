//A soft round glow for each lamp. The glows of neighboring lamps melt together, so the glow always has the shape of the fixture.
//Mesh: position = center of the lamp, normal = direction of its light (zero = all around), uv0 = corner, uv1 = lamp number and moving part, uv2.x = radius.
#include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture.cginc"

struct appdata
{
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    float2 corner : TEXCOORD0;
    float2 lamp : TEXCOORD1;
    float2 size : TEXCOORD2;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct v2f
{
    float4 vertex : SV_POSITION;
    float2 corner : TEXCOORD0;
    nointerpolation half3 color : TEXCOORD1;
    UNITY_VERTEX_OUTPUT_STEREO
};
float _GlowSize;

v2f vert(appdata v)
{
    v2f o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(v2f, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 position = v.vertex.xyz;
    float3 direction = v.normal;
    if(v.lamp.y > 0.5) { StageMove(position, direction, v.lamp.y); }
    float scale = length(unity_ObjectToWorld._m00_m10_m20);
    float radius = v.size.x * _GlowSize * scale;
    float3 center = mul(UNITY_MATRIX_V, mul(unity_ObjectToWorld, float4(position, 1.0))).xyz;
    float distanceToEye = max(length(center), 0.0001);
    float3 toEye = unity_OrthoParams.w > 0.5 ? float3(0, 0, 1) : -center / distanceToEye;
    float3 color = StageLamp(v.lamp.x) * _FixtureMaxIntensity;
    if(dot(direction, direction) > 0.25)
    {
        float3 forward = normalize(mul((float3x3)UNITY_MATRIX_V, mul((float3x3)unity_ObjectToWorld, direction)));
        color *= smoothstep(0.0, 0.6, dot(forward, toEye)); //Hidden from behind
    }
    color *= smoothstep(0.05, 0.5, distanceToEye);
    //In front of the fixture, without changing the size on the screen.
    float3 pos = center + float3(v.corner * radius, 0.0);
    if(unity_OrthoParams.w > 0.5) { pos.z += radius * 0.6; }
    else { pos *= 1.0 - min(radius * 0.6, distanceToEye * 0.7) / distanceToEye; }
    o.vertex = max(color.r, max(color.g, color.b)) < 0.004 ? float4(0, 0, 0, 0) : mul(UNITY_MATRIX_P, float4(pos, 1.0));
    o.corner = v.corner;
    o.color = color;
    return o;
}

half4 frag(v2f i) : SV_Target
{
    half falloff = saturate(1.0 - length(i.corner));
    return half4(i.color * falloff * falloff * falloff, 0.0);
}
