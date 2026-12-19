Shader "BahceMatch/Garden"
{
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

            struct Attributes { float3 position : POSITION; half4 color : COLOR; };
            float4 _Hint;
            struct Varyings { float4 position : SV_POSITION; half3 color : COLOR; half shine : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.position);
                output.color = input.color.rgb;
                #if !defined(UNITY_COLORSPACE_GAMMA)
                    output.color = SRGBToLinear(output.color);
                #endif
                output.shine = input.position.x - input.position.y * 0.48;
                if (input.position.z > 0.34) output.shine = 2;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half stripe = 1 - smoothstep(0.01, 0.16, abs(input.shine - (_Hint.y - 0.5) * 1.36));
                half shine = _Hint.x * (0.055 + 0.48 * stripe) * step(input.shine, 1);
                return half4(lerp(input.color, half3(1,1,0.92), shine), 1);
            }
            ENDHLSL
        }
    }
}
