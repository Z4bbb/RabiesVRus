Shader "FX/ Hologram Shader"
{
    Properties
    {
        _Color("Color", Color) = (0, 1, 1, 1)
        _MainTex("Base Texture", 2D) = "white" {}
        _AlphaTexture("Alpha Mask (Optional)", 2D) = "white" {}
        _Scale("Alpha Tiling", Float) = 3
        _ScrollSpeedV("Alpha Scroll Speed", Range(0, 5.0)) = 1.0
        _GlowIntensity("Glow Intensity", Range(0, 1)) = 0.5
        _GlitchSpeed("Glitch Speed", Range(0, 50)) = 10.0
        _GlitchIntensity("Glitch Intensity", Range(0, 0.1)) = 0.01
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : NORMAL;
                float3 viewDir : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            sampler2D _MainTex;
            sampler2D _AlphaTexture;
            fixed4 _Color;
            half _Scale;
            half _ScrollSpeedV;
            half _GlowIntensity;
            half _GlitchSpeed;
            half _GlitchIntensity;

            v2f vert(appdata IN)
            {
                v2f OUT;
                float3 pos = IN.vertex.xyz;

                // small vertex glitch/wobble
                pos.z += sin(_Time.y * _GlitchSpeed + pos.y) * _GlitchIntensity;

                OUT.pos = UnityObjectToClipPos(float4(pos, 1));
                OUT.uv = IN.uv;
                OUT.worldNormal = UnityObjectToWorldNormal(IN.normal);
                float3 worldPos = mul(unity_ObjectToWorld, float4(pos,1)).xyz;
                OUT.worldPos = worldPos;
                OUT.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                // Base color
                fixed4 col = tex2D(_MainTex, IN.uv) * _Color;

                // Alpha mask (optional)
                fixed alpha = tex2D(_AlphaTexture, IN.uv * _Scale + float2(0, _Time.y * _ScrollSpeedV)).r;
                col.a = alpha * _Color.a;

                // Rim glow
                float rim = 1.0 - saturate(dot(IN.viewDir, IN.worldNormal));
                col.rgb *= (1 + rim * _GlowIntensity);

                return col;
            }

            ENDCG
        }
    }
}
