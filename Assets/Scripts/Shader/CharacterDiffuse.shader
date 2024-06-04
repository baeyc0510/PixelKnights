/*
 * Class: CharacterDiffuse
 * Author: Yuchan Bae
 * Created: 2024년 5월 15일 수요일
 * Description: 스프라이트 밝기 조정을 위한 커스텀 쉐이더
 */

Shader "Custom/SpriteHDR"
{
    Properties
    {
        _MainTex("Sprite Texture", 2D) = "white" {}
        _Brightness("Brightness", float) = 1.0
        _OutlineColor ("Outline Color", Color) = (0,0,0,0)
        _OutlineThickness ("Outline Thickness", Range(0.0, 0.05)) = 0.005
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off
        Fog { Mode Off }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            
            float _Brightness;
            float4 _OutlineColor;
            float _OutlineThickness;
            
            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 dx = float2(_OutlineThickness, 0);
                float2 dy = float2(0, _OutlineThickness);

                fixed4 col = tex2D(_MainTex, i.uv);
                fixed4 c1 = tex2D(_MainTex, i.uv + dx);
                fixed4 c2 = tex2D(_MainTex, i.uv - dx);
                fixed4 c3 = tex2D(_MainTex, i.uv + dy);
                fixed4 c4 = tex2D(_MainTex, i.uv - dy);

                fixed4 outline = _OutlineColor * step(0.5, dot(c1.rgb + c2.rgb + c3.rgb + c4.rgb, float3(0.333, 0.333, 0.333)));

                col.rgb *= _Brightness;
                return max(col, outline);
            }
            ENDCG
        }
    }
}
