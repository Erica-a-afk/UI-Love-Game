Shader "UI Love Game/Effects/Sprite Vertex Afterimage"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _TrailColor ("Trail Color", Color) = (0.05, 0.85, 1, 0.65)
        _FadePower ("Tail Fade", Range(0.2, 4)) = 0.8
        _BandPixels ("Streak Height (Pixels)", Range(1, 8)) = 2
        _Raggedness ("Uneven Streak Length", Range(0, 0.85)) = 0.45
        _Samples ("Silhouette Samples", Range(8, 48)) = 32
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "SpriteAfterimage"
            Tags { "LightMode"="SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _TrailColor;
                float4 _SpriteRect;
                float4 _SpritePixels;
                float4 _UVOrigin;
                float4 _UVAxisX;
                float4 _UVAxisY;
                float4 _TrailUV;
                float4 _SpriteFlip;
                float _Opacity;
                float _FadePower;
                float _BandPixels;
                float _Raggedness;
                float _Samples;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 spriteUV : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                // Stretch the subdivided grid towards the trailing edge, keeping the front fixed.
                float2 direction = _TrailUV.xy / max(length(_TrailUV.xy), 0.00001);
                float span = max(abs(direction.x) + abs(direction.y), 0.00001);
                float weight = saturate(dot(input.uv - 0.5, direction) / span + 0.5);
                output.spriteUV = input.uv + _TrailUV.xy * weight;
                float2 position = (_SpriteRect.xy + output.spriteUV * _SpriteRect.zw) * _SpriteFlip.xy;
                output.positionCS = TransformObjectToHClip(float3(position, 0));
                return output;
            }

            float ReadAlpha(float2 uv)
            {
                float inside = step(0, uv.x) * step(uv.x, 1) * step(0, uv.y) * step(uv.y, 1);
                // Clamp within this frame before sampling so adjacent sheet frames never bleed in.
                float2 inset = 0.5 / _SpritePixels.xy;
                float2 safeUV = clamp(uv, inset, 1 - inset);
                float2 atlasUV = _UVOrigin.xy + _UVAxisX.xy * safeUV.x + _UVAxisY.xy * safeUV.y;
                return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, atlasUV, 0).a * inside;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 pixelUV = (floor(input.spriteUV * _SpritePixels.xy) + 0.5) / _SpritePixels.xy;
                float2 direction = normalize(_TrailUV.xy + float2(0.000001, 0));
                float2 perpendicular = float2(-direction.y, direction.x);
                float row = floor(dot(pixelUV * _SpritePixels.xy, perpendicular) / max(_BandPixels, 1));
                float randomLength = frac(sin(row * 127.1 + 17.7) * 43758.5453);
                float2 sweep = _TrailUV.xy * lerp(1, lerp(0.25, 1, randomLength), _Raggedness);
                int count = clamp((int)_Samples, 8, 48);
                float alpha = 0;

                // A swept alpha silhouette joins the stretched pixels without detached ghost copies.
                [loop]
                for (int i = 0; i < count; i++)
                {
                    float age = (float)i / (count - 1);
                    float sampleAlpha = ReadAlpha(pixelUV - sweep * age);
                    alpha = max(alpha, sampleAlpha * pow(saturate(1 - age), _FadePower));
                }

                alpha *= _TrailColor.a * _Opacity;
                clip(alpha - 0.001);
                return half4(_TrailColor.rgb * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
