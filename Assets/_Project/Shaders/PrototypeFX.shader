// Efectos mágicos placeholder: transparente, sin escritura de profundidad.
Shader "AtramMag/PrototypeFX"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,0.6)
        _RimPower ("Rim Power", Range(0.1,8)) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            ZWrite Off
            Blend SrcAlpha One
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color; float _RimPower;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float rim : TEXCOORD0; };
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float3 viewDir = normalize(ObjSpaceViewDir(v.vertex));
                float len = length(v.normal);
                o.rim = len > 0.01 ? 1 - saturate(dot(viewDir, v.normal / len)) : 1;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = _Color;
                c.a *= saturate(0.35 + pow(i.rim, _RimPower));
                return c;
            }
            ENDCG
        }
    }
}
