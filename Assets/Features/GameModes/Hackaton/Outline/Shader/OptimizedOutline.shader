Shader "Custom/OptimizedOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (1,0,0,1)
        _OutlineAlpha ("Outline Alpha", Range(0.0, 1.0)) = 1.0
        _OutlineThickness ("Outline Thickness", Range(0.5, 5.0)) = 1.0
        _AlphaThreshold ("Alpha Threshold", Range(0.0, 1.0)) = 0.1
    }

    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _MainTex_ST;
            fixed4 _OutlineColor;
            float _OutlineAlpha;
            float _OutlineThickness;
            float _AlphaThreshold;

            // Предварительно вычисленные смещения для 8 соседей
            static const float2 OFFSETS[8] = {
                float2(-1, -1), float2(0, -1), float2(1, -1),
                float2(-1,  0),                float2(1,  0),
                float2(-1,  1), float2(0,  1), float2(1,  1)
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 original = tex2D(_MainTex, i.uv) * i.color;
                
                // Быстрая проверка на непрозрачность
                float isOpaque = step(_AlphaThreshold, original.a);
                if (isOpaque > 0)
                    return original;
                
                float2 pixelSize = _MainTex_TexelSize.xy * _OutlineThickness;
                float hasOutline = 0.0;
                
                // Проверяем 8 соседей без ветвлений
                UNITY_UNROLL
                for (int idx = 0; idx < 8; idx++)
                {
                    float2 neighborUV = i.uv + OFFSETS[idx] * pixelSize;
                    fixed4 neighbor = tex2D(_MainTex, neighborUV);
                    hasOutline = max(hasOutline, step(_AlphaThreshold, neighbor.a));
                }
                
                // Создаем цвет обводки с учетом отдельной альфы
                fixed4 outlineColorWithAlpha = _OutlineColor;
                outlineColorWithAlpha.a *= _OutlineAlpha;
                
                // Смешиваем оригинал с обводкой
                fixed4 result = lerp(original, outlineColorWithAlpha, hasOutline);
                result.a = max(original.a, hasOutline * outlineColorWithAlpha.a);
                return result;
            }
            ENDCG
        }
    }
    
    Fallback "Sprites/Default"
}