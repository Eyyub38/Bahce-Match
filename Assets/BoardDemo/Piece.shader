Shader "BahceMatch/Piece"
{
    // Taşlar: köşe rengi (alfa = parlaklık) × doku, sabit yönlü ışık ve parlama. Sahnede ışık gerekmez.
    // İpucu parıltısı Garden gölgelendiricisiyle aynı _Hint değerini kullanır.
    Properties
    {
        _BaseMap ("Doku", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            float4 _BaseMap_ST;
            float4 _Hint;

            struct Attributes { float3 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                half shine : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.position);
                output.normal = TransformObjectToWorldNormal(input.normal);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.color = input.color;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    output.color.rgb = SRGBToLinear(output.color.rgb);
                #endif
                output.shine = input.position.x - input.position.y * 0.48;
                return output;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                const float3 toLight = normalize(float3(-0.4, 0.5, -0.75));
                const float3 toCamera = float3(0, 0, -1);
                float3 normal = normalize(input.normal) * (front ? 1 : -1);
                half3 albedo = input.color.rgb * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb;
                half diffuse = 0.45 + 0.75 * saturate(dot(normal, toLight));
                half smoothness = input.color.a;
                half power = exp2(10 * smoothness + 1);
                half specular = pow(saturate(dot(normal, normalize(toLight + toCamera))), power) * smoothness * 0.6;
                half3 color = albedo * diffuse + specular;

                half stripe = 1 - smoothstep(0.01, 0.16, abs(input.shine - (_Hint.y - 0.5) * 1.36));
                half shine = _Hint.x * (0.055 + 0.48 * stripe);
                return half4(lerp(color, half3(1, 1, 0.92), shine), 1);
            }
            ENDHLSL
        }
    }
}
