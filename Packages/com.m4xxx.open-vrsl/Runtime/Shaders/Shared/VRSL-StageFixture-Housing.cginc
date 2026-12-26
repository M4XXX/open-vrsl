//Housing of a stage effect fixture. Vertex color = color of the housing, alpha = smoothness.
#include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-StageFixture.cginc"

struct appdata
{
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    half4 color : COLOR;
    float2 lamp : TEXCOORD0;
    float2 part : TEXCOORD1;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

#ifdef STAGE_SHADOW
    struct v2f
    {
        float4 pos : SV_POSITION;
        UNITY_VERTEX_OUTPUT_STEREO
    };
    float3 _LightDirection; //Set by URP
    v2f vert(appdata v)
    {
        v2f o;
        UNITY_SETUP_INSTANCE_ID(v);
        UNITY_INITIALIZE_OUTPUT(v2f, o);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        float3 position = v.vertex.xyz;
        float3 normal = v.normal;
        if(v.part.x > 0.5) { StageMove(position, normal, v.part.x); }
        #ifdef STAGE_BUILTIN
            o.pos = UnityApplyLinearShadowBias(UnityClipSpaceShadowCasterPos(position, normal));
        #else
            o.pos = UnityObjectToClipPos(position);
        #endif
        return o;
    }
    half4 frag(v2f i) : SV_Target
    {
        return 0;
    }
#else
    struct v2f
    {
        float4 pos : SV_POSITION;
        float3 normal : TEXCOORD0;
        float3 worldPos : TEXCOORD1;
        half4 color : TEXCOORD2;
        half3 emission : TEXCOORD3;
        half3 ambient : TEXCOORD4;
        UNITY_FOG_COORDS(5)
        UNITY_VERTEX_OUTPUT_STEREO
    };
    half _LampBrightness;
    #ifdef STAGE_BUILTIN
        fixed4 _LightColor0;
        #define STAGE_LIGHT_DIRECTION _WorldSpaceLightPos0
        #define STAGE_LIGHT_COLOR _LightColor0.rgb
    #else
        float4 _MainLightPosition;
        half4 _MainLightColor;
        #define STAGE_LIGHT_DIRECTION _MainLightPosition
        #define STAGE_LIGHT_COLOR _MainLightColor.rgb
    #endif

    v2f vert(appdata v)
    {
        v2f o;
        UNITY_SETUP_INSTANCE_ID(v);
        UNITY_INITIALIZE_OUTPUT(v2f, o);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        float3 position = v.vertex.xyz;
        float3 normal = v.normal;
        if(v.part.x > 0.5) { StageMove(position, normal, v.part.x); }
        if(v.lamp.y > 0.5) { o.emission = StageLamp(v.lamp.x) * _LampBrightness * _FixtureMaxIntensity; }
        o.pos = UnityObjectToClipPos(position);
        o.worldPos = mul(unity_ObjectToWorld, float4(position, 1.0)).xyz;
        o.normal = UnityObjectToWorldNormal(normal);
        o.color = v.color;
        UNITY_TRANSFER_FOG(o, o.pos);
        o.ambient = max(0.0, ShadeSH9(float4(o.normal, 1.0)));
        #if defined(STAGE_BUILTIN) && defined(VERTEXLIGHT_ON)
            o.ambient += Shade4PointLights(unity_4LightPosX0, unity_4LightPosY0, unity_4LightPosZ0, unity_LightColor[0].rgb, unity_LightColor[1].rgb, unity_LightColor[2].rgb, unity_LightColor[3].rgb, unity_4LightAtten0, o.worldPos, o.normal);
        #endif
        return o;
    }

    half4 frag(v2f i) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
        half3 normal = normalize(i.normal);
        half3 view = normalize(_WorldSpaceCameraPos - i.worldPos);
        half3 light = normalize(STAGE_LIGHT_DIRECTION.xyz + float3(0, 0.0001, 0));
        half smoothness = i.color.a;
        half3 lit = i.ambient + STAGE_LIGHT_COLOR * saturate(dot(normal, light));
        half highlight = pow(saturate(dot(normal, normalize(light + view))), 4.0 + smoothness * 120.0) * smoothness;
        half4 sky = UNITY_SAMPLE_TEXCUBE_LOD(unity_SpecCube0, reflect(-view, normal), (1.0 - smoothness) * 7.0);
        half fresnel = 0.04 + 0.3 * smoothness * pow(1.0 - saturate(dot(normal, view)), 4.0);
        half3 color = i.color.rgb * lit + STAGE_LIGHT_COLOR * highlight * 0.3 + DecodeHDR(sky, unity_SpecCube0_HDR) * fresnel;
        color += i.emission;
        UNITY_APPLY_FOG(i.fogCoord, color);
        return half4(color, 1.0);
    }
#endif
