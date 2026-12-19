Shader "BahceMatch/HintGlow"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // Parlaklık, ışık geçişi, takas yönü (x,y).
            float4 _Hint;
            struct Varyings { float4 position : SV_POSITION; float2 offset : TEXCOORD0; };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.offset = position.xy * 1.6;
                return output;
            }

            half Spark(float2 p)
            {
                p = abs(p);
                float d = sqrt(p.x) + sqrt(p.y);
                return 1.0 - smoothstep(0.29, 0.37, d);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.offset;
                float r = length(p);
                float ring = 0.405 + 0.048 * _Hint.x;
                half halo = exp2(-42.0 * (r - ring) * (r - ring));
                half edge = 1.0 - smoothstep(0.005, 0.028, abs(r - ring));
                float drift = 0.13 * _Hint.y;
                half sparkle = Spark(p - float2(0.34, 0.22 + drift))
                    + Spark((p + float2(0.37, 0.26 - drift)) * 1.45);
                float2 dir = _Hint.zw;
                float across = abs(dot(p, float2(dir.y, -dir.x)));
                float along = dot(p, dir);
                float arrow = max(abs(along + 0.72 * across - 0.57) - 0.047, across - 0.15);
                half chevron = (1.0 - smoothstep(-0.008, 0.014, arrow)) * dot(dir, dir);
                half bright = saturate(sparkle + edge + chevron);
                half3 color = lerp(half3(1,0.58,0.055), half3(1,1,0.72), bright);
                half alpha = saturate(0.52 * halo + edge * 0.70 + sparkle + chevron);
                return half4(color, alpha * _Hint.x);
            }
            ENDHLSL
        }
    }
}
