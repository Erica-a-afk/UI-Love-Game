Shader "LYG/Fullscreen/Death Outline"
{
    Properties
    {
        _EffectStrength ("Effect Strength (0 Normal - 1 Outline)", Range(0, 1)) = 0
        _LineColor ("Outline Color", Color) = (0.45, 0.95, 1, 1)
        _BackgroundColor ("Background Color", Color) = (0, 0, 0, 1)
        _Thickness ("Line Thickness (Pixels)", Range(0.5, 4)) = 1.5
        _Threshold ("Edge Threshold", Range(0.005, 0.5)) = 0.18
        _Softness ("Edge Softness", Range(0.001, 0.15)) = 0.025
        _OriginalColor ("Original Color Remaining", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "DeathOutline"
            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _EffectStrength;
                float4 _LineColor;
                float4 _BackgroundColor;
                float _Thickness;
                float _Threshold;
                float _Softness;
                float _OriginalColor;
            CBUFFER_END

            float ReadLuminance(float2 uv)
            {
                float3 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
                return dot(color, float3(0.2126, 0.7152, 0.0722));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 original = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                if (_EffectStrength <= 0.0001)
                    return original;

                float2 pixel = abs(_BlitTexture_TexelSize.xy) * _Thickness;
                float tl = ReadLuminance(uv + pixel * float2(-1, 1));
                float tc = ReadLuminance(uv + pixel * float2(0, 1));
                float tr = ReadLuminance(uv + pixel * float2(1, 1));
                float ml = ReadLuminance(uv + pixel * float2(-1, 0));
                float mr = ReadLuminance(uv + pixel * float2(1, 0));
                float bl = ReadLuminance(uv + pixel * float2(-1, -1));
                float bc = ReadLuminance(uv + pixel * float2(0, -1));
                float br = ReadLuminance(uv + pixel * float2(1, -1));
                float gx = (tr + 2 * mr + br - tl - 2 * ml - bl) * 0.25;
                float gy = (tl + 2 * tc + tr - bl - 2 * bc - br) * 0.25;
                float magnitude = length(float2(gx, gy));
                float edge = smoothstep(max(0, _Threshold - _Softness),
                    _Threshold + max(0.0001, _Softness), magnitude);
                float3 background = lerp(_BackgroundColor.rgb, original.rgb, saturate(_OriginalColor));
                float3 filtered = lerp(background, _LineColor.rgb, edge);
                return half4(lerp(original.rgb, filtered, saturate(_EffectStrength)), original.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

