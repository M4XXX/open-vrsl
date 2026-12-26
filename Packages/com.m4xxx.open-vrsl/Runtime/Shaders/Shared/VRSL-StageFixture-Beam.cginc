//Narrow light beams. Each beam is one strip that always turns toward the camera, which is much cheaper than a cone.
//Mesh: position = center of the lens, normal = direction of the beam, uv0.x = side (-1 or 1), uv0.y = 0 at the lens and 1 at the end, uv1 = lamp number and moving part, uv2.x = number of the prism beam.
#include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture.cginc"

struct appdata
{
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    float2 corner : TEXCOORD0;
    float2 lamp : TEXCOORD1;
    float2 facet : TEXCOORD2;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct v2f
{
    float4 vertex : SV_POSITION;
    float4 beam : TEXCOORD0; //x = distance from the middle, y = position along the beam, z = radius
    float3 worldPos : TEXCOORD1;
    nointerpolation half3 color : TEXCOORD2;
    UNITY_VERTEX_OUTPUT_STEREO
};
float _BeamLength, _BeamRadius, _BeamAngleMin, _BeamAngleMax, _PrismAngle;

v2f vert(appdata v)
{
    v2f o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(v2f, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 position = v.vertex.xyz;
    float3 direction = v.normal;
    float3 color = StageLamp(v.lamp.x) * _FixtureMaxIntensity;

    #if defined(_FIXTURE_HEAD)
        //The prism splits the beam into 3 to 8 beams around the middle.
        float facets = StageStep(11, 8.0, _Prism);
        facets = facets > 0.5 ? max(facets + 1.0, 3.0) : 0.0;
        float turn = StagePhase(10) * 6.28318531;
        #ifdef VRSL_AUDIOLINK
            turn = fmod(_Time.y * _PrismSpeed, 6.28318531);
        #endif
        if(facets > 0.5)
        {
            float around = turn + v.facet.x / facets * 6.28318531;
            direction = normalize(direction + float3(cos(around), 0.0, sin(around)) * tan(radians(_PrismAngle)));
            color *= v.facet.x < facets - 0.5 ? 1.6 / sqrt(facets) : 0.0;
        }
        else { color *= v.facet.x < 0.5 ? 1.0 : 0.0; }
        float zoom = StageChannel(4, saturate(UNITY_ACCESS_INSTANCED_PROP(Props, _ConeWidth) / 5.5));
    #elif defined(_FIXTURE_BEAMBAR)
        float zoom = StageChannel(1, saturate(UNITY_ACCESS_INSTANCED_PROP(Props, _ConeWidth) / 5.5));
    #else
        float zoom = 0.0;
    #endif
    StageMove(position, direction, v.lamp.y);

    float scale = length(unity_ObjectToWorld._m00_m10_m20);
    float3 start = mul(unity_ObjectToWorld, float4(position, 1.0)).xyz;
    float3 forward = normalize(mul((float3x3)unity_ObjectToWorld, direction));
    float beamLength = _BeamLength * scale;
    float spread = tan(radians(lerp(_BeamAngleMin, _BeamAngleMax, zoom) * 0.5));
    float radius = _BeamRadius * scale + v.corner.y * beamLength * spread;
    float3 toEye = _WorldSpaceCameraPos - start;
    float3 side = cross(forward, toEye);
    float sideLength = length(side);
    side /= max(sideLength, 0.0001);
    color *= smoothstep(0.02, 0.2, sideLength / max(length(toEye), 0.0001)); //A strip has no width when seen from the front
    color *= 1.0 / (1.0 + spread * 12.0); //A wide beam is less bright

    float3 worldPos = start + forward * beamLength * v.corner.y + side * v.corner.x * radius;
    o.vertex = max(color.r, max(color.g, color.b)) < 0.002 ? float4(0, 0, 0, 0) : mul(UNITY_MATRIX_VP, float4(worldPos, 1.0));
    o.beam = float4(v.corner.x * radius, v.corner.y, radius, 0);
    o.worldPos = worldPos;
    o.color = color;
    return o;
}

half4 frag(v2f i) : SV_Target
{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half across = saturate(1.0 - abs(i.beam.x / max(i.beam.z, 0.0001)));
    half along = saturate(1.0 - i.beam.y);
    half brightness = across * across * (3.0 - 2.0 * across) * along * along;
    brightness *= smoothstep(0.1, 0.8, distance(_WorldSpaceCameraPos, i.worldPos)); //Not blinding inside of the beam
    return half4(i.color * brightness, 0.0);
}
