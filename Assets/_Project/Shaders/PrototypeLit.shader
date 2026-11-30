// Shader de prototipo: opaco, sin dependencia de luces (funciona con Renderer 2D y Universal Renderer).
// Sombreado falso con una dirección fija para dar volumen a la geometría placeholder.
Shader "AtramMag/PrototypeLit"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _LightDir ("Fake Light Dir", Vector) = (0.4, 1, 0.3, 0)
        _Ambient ("Ambient", Range(0,1)) = 0.45
        _GridScale ("Grid Scale", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            ZWrite On
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color; float4 _LightDir; float _Ambient; float _GridScale;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 n : TEXCOORD0; float3 wpos : TEXCOORD1; };
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.n = UnityObjectToWorldNormal(v.normal);
                o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float ndl = saturate(dot(normalize(i.n), normalize(_LightDir.xyz)));
                float shade = _Ambient + (1 - _Ambient) * ndl;
                fixed4 c = _Color * shade;
                if (_GridScale > 0)
                {
                    float2 g = abs(frac(i.wpos.xz / _GridScale) - 0.5);
                    float gridLine = step(0.47, max(g.x, g.y));
                    c.rgb *= lerp(1, 0.8, gridLine);
                }
                c.a = 1;
                return c;
            }
            ENDCG
        }
    }
}
