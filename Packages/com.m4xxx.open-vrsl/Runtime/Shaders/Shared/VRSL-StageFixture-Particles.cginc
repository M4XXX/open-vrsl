//CO2 jet, sparks, flame and confetti. All particles are calculated from the time, so no script or particle system is needed.
//Mesh: uv0 = corner, uv1.x = number of the particle. The effect leaves the machine along the green axis (up), starting at _Pivot.
#include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture.cginc"

struct appdata
{
    float4 vertex : POSITION;
    float2 corner : TEXCOORD0;
    float2 number : TEXCOORD1;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct v2f
{
    float4 vertex : SV_POSITION;
    float2 corner : TEXCOORD0;
    nointerpolation half4 color : TEXCOORD1;
    nointerpolation half2 noise : TEXCOORD2;
    UNITY_VERTEX_OUTPUT_STEREO
};
float _Lifetime, _ParticleSize, _Rainbow;

//Amount of particles that left the machine some time ago. The music has a history, so every beat becomes a separate puff.
float StageAmount(float secondsAgo)
{
    #ifdef VRSL_AUDIOLINK
        float amount = 1.0;
        if(checkIfAudioLink() > 0)
        {
            float level = StageMusic(getBand(), secondsAgo * 60.0) * getBandMultiplier();
            #if defined(_EFFECT_CONFETTI)
                level = 1.0; //Falls much longer than the history of the music
            #endif
            amount = smoothstep(0.45, 0.75, level);
        }
    #else
        float amount = StageChannel(0, 1.0);
    #endif
    return amount * StageMaster();
}

v2f vert(appdata v)
{
    v2f o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(v2f, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

    float number = v.number.x;
    float clock = _Time.y / _Lifetime + frac(number * 0.61803399); //Evenly spread over time
    float age = frac(clock);
    float seed = number + fmod(floor(clock), 64.0) * 311.0;
    float r1 = StageHash(seed + 0.31), r2 = StageHash(seed + 1.73), r3 = StageHash(seed + 2.91);
    float seconds = age * _Lifetime;
    float amount = StageAmount(seconds);
    float around = r1 * 6.28318531;
    float2 outward = float2(cos(around), sin(around)) * sqrt(r2);
    float reach = _Height * (0.35 + 0.65 * StageChannel(4, 1.0));
    float3 tint = StageRGB(1) * StageTint();

    float3 position = 0.0, stretch = 0.0;
    float size = _ParticleSize, alpha = 1.0;
    float3 color = tint;
    #if defined(_EFFECT_SPARKS)
        float speed = sqrt(2.0 * 9.81 * reach) * (0.75 + 0.25 * r3);
        float3 velocity = float3(outward.x * 0.09, 1.0, outward.y * 0.09) * speed;
        position = velocity * seconds + float3(0, -4.905, 0) * seconds * seconds;
        stretch = (velocity + float3(0, -9.81, 0) * seconds) * 0.018;
        color *= lerp(float3(1.0, 0.86, 0.55), float3(1.0, 0.35, 0.06), age);
        alpha = saturate((1.0 - age) * 2.0) * step(r2, amount) * (position.y > -0.02 ? 1.0 : 0.0);
    #elif defined(_EFFECT_FLAME)
        float rise = 1.0 - (1.0 - age) * (1.0 - age);
        position = float3(outward.x * (0.05 + 0.12 * age), rise * (0.7 + 0.3 * r3), outward.y * (0.05 + 0.12 * age)) * reach;
        position.xz += sin(_Time.y * 7.0 + position.y * 4.0 + float2(0.0, 1.7)) * 0.04 * age * reach;
        size *= (0.5 + 1.3 * age * (1.0 - age * 0.6)) * reach;
        color *= age < 0.35 ? lerp(float3(1.0, 0.8, 0.45), float3(1.0, 0.42, 0.08), age / 0.35) : lerp(float3(1.0, 0.42, 0.08), float3(0.45, 0.05, 0.0), (age - 0.35) / 0.65);
        alpha = saturate(age * 12.0) * (1.0 - age) * amount;
    #elif defined(_EFFECT_CONFETTI)
        float up = 1.0 - exp(-3.5 * seconds);
        position = float3(outward.x * 0.45 * up, up * (0.55 + 0.45 * r3), outward.y * 0.45 * up) * reach;
        position.y -= seconds * (0.45 + 0.3 * r2) * up;
        position.xz += sin(seconds * (1.5 + r1 * 2.0) + float2(r2, r3) * 6.28) * 0.18 * up;
        size *= smoothstep(r2 - 0.05, r2 + 0.02, amount * 1.05) * step(0.01, amount) * saturate((1.0 - age) * 12.0);
        float hue = StageHash(number + 7.7);
        color = lerp(tint, saturate(abs(frac(hue + float3(0.0, 0.667, 0.333)) * 6.0 - 3.0) - 1.0) * 0.9 + 0.05, _Rainbow);
    #else
        //CO2 jet
        float rise = 1.0 - pow(1.0 - age, 1.8);
        position = float3(outward.x * (0.015 + 0.16 * age * age + 0.05 * age), rise * (0.85 + 0.15 * r3), outward.y * (0.015 + 0.16 * age * age + 0.05 * age)) * reach;
        size *= (0.2 + 0.85 * age) * reach;
        alpha = saturate(age * 40.0) * pow(1.0 - age, 1.3) * 0.5 * amount;
    #endif

    float scale = length(unity_ObjectToWorld._m00_m10_m20);
    float3 worldPos = mul(unity_ObjectToWorld, float4(position + _Pivot.xyz, 1.0)).xyz;
    float3 viewPos = mul(UNITY_MATRIX_V, float4(worldPos, 1.0)).xyz;
    #if defined(_EFFECT_CONFETTI)
        float spin = seconds * (4.0 + r1 * 6.0) + r2 * 6.28;
        float3 axisX = normalize(float3(cos(spin * 0.7), sin(spin) * 0.6, sin(spin * 0.7) + 0.01));
        float3 axisY = normalize(cross(axisX, float3(sin(spin), 0.4, cos(spin))));
        viewPos += mul((float3x3)UNITY_MATRIX_V, axisX * v.corner.x + axisY * v.corner.y * 1.6) * size * scale;
        float3 facing = cross(axisX, axisY);
        half light = 0.45 + 0.55 * abs(facing.y);
        color *= light * max(0.15, saturate(ShadeSH9(float4(0, 1, 0, 1)) + 0.25));
    #elif defined(_EFFECT_SPARKS)
        float3 along = mul((float3x3)UNITY_MATRIX_V, mul((float3x3)unity_ObjectToWorld, stretch));
        float2 screen = along.xy / max(length(along.xy), 0.0001);
        viewPos += along * v.corner.y + float3(float2(-screen.y, screen.x) * v.corner.x * size * scale, 0.0);
    #else
        float turn = r3 * 6.28318531 + seconds * (r1 - 0.5) * 2.0;
        float s, c;
        sincos(turn, s, c);
        viewPos.xy += float2(v.corner.x * c - v.corner.y * s, v.corner.x * s + v.corner.y * c) * size * scale;
        alpha *= smoothstep(0.1, 0.8, -viewPos.z); //No large areas right in front of the eyes
    #endif
    #if !defined(_EFFECT_CONFETTI) && !defined(_EFFECT_SPARKS) && !defined(_EFFECT_FLAME)
        color *= max(0.5, saturate(ShadeSH9(float4(0, 1, 0, 1)) + 0.45)); //Fog is lit by the world
    #endif
    o.vertex = alpha < 0.004 || size < 0.0001 ? float4(0, 0, 0, 0) : mul(UNITY_MATRIX_P, float4(viewPos, 1.0));
    o.corner = v.corner;
    o.color = half4(color * _FixtureMaxIntensity, alpha);
    o.noise = half2(r1 * 6.28, 2.0 + r2 * 2.0);
    return o;
}

half4 frag(v2f i) : SV_Target
{
    #if defined(_EFFECT_CONFETTI)
        return half4(i.color.rgb, 1.0);
    #elif defined(_EFFECT_SPARKS)
        half shape = saturate(1.0 - abs(i.corner.x)) * saturate(1.0 - abs(i.corner.y));
        return half4(i.color.rgb * i.color.a * shape * 2.0, 0.0);
    #else
        //Uneven edges, so the particles don't look like balls
        half edge = 0.82 + 0.18 * sin(atan2(i.corner.y, i.corner.x + 0.0001) * floor(i.noise.y + 1.0) + i.noise.x);
        half shape = saturate(1.0 - length(i.corner) / edge);
        shape = shape * shape * (3.0 - 2.0 * shape) * i.color.a;
        #if defined(_EFFECT_FLAME)
            return half4(i.color.rgb * shape, 0.0);
        #else
            return half4(i.color.rgb * shape, shape);
        #endif
    #endif
}
