Shader "Ageia/ImageEffect/Glitch"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}

        _GlitchAmount("GlitchAmount", Range(0, 1)) = 1
        [NoScaleOffset] _GlitchTex("GlitchTex", 2D) = "white" {}

        _GlitchColor1("GlitchColor1", Color) = (1, 1, 1, 1)
        _GlitchColor2("GlitchColor2", Color) = (1, 1, 1, 1)
        _GlitchColor3("GlitchColor3", Color) = (1, 1, 1, 1)

        _GlitchCutAmountX("GlitchCutAmountX", Range(0.1, 10)) = 1
        _GlitchCutAmountY("GlitchCutAmountY", Range(0.1, 10)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "Glitch2D"

            Tags
            {
                "LightMode" = "Universal2D"
            }

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_GlitchTex);
            SAMPLER(sampler_GlitchTex);

            // 2D Renderer가 지정된 Sorting Layer까지 그린 화면.
            TEXTURE2D_X(_CameraSortingLayerTexture);
            SAMPLER(sampler_CameraSortingLayerTexture);

            CBUFFER_START(UnityPerMaterial)
                half4 _GlitchColor1;
                half4 _GlitchColor2;
                half4 _GlitchColor3;

                float _GlitchAmount;
                float _GlitchCutAmountX;
                float _GlitchCutAmountY;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;

                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;

                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            half3 SampleBackground(float2 uv)
            {
                // 화면 가장자리에서 반대편 화면이 반복되는 것을 방지.
                uv = saturate(uv);
                uv = UnityStereoTransformScreenSpaceTex(uv);

                return SAMPLE_TEXTURE2D_X(
                    _CameraSortingLayerTexture,
                    sampler_CameraSortingLayerTexture,
                    uv
                ).rgb;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half spriteAlpha = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    input.uv
                ).a * input.color.a;

                float2 screenUV =
                    GetNormalizedScreenSpaceUV(input.positionCS);

                float time = _Time.y * 100.0;

                float2 glitchUV =
                    input.uv *
                    float2(_GlitchCutAmountX, _GlitchCutAmountY);

                glitchUV += float2(time, sin(time));

                half noise = SAMPLE_TEXTURE2D(
                    _GlitchTex,
                    sampler_GlitchTex,
                    glitchUV
                ).r;

                float offset = noise * _GlitchAmount;
                half colorBlend = saturate(_GlitchAmount * 10.0);

                half red = SampleBackground(
                    screenUV + float2(offset, 0.0)
                ).r;

                half green = SampleBackground(
                    screenUV + float2(-offset, 0.0)
                ).g;

                half blue = SampleBackground(
                    screenUV + float2(0.0, offset)
                ).b;

                half3 redColor = lerp(
                    half3(1.0, 0.0, 0.0),
                    _GlitchColor1.rgb,
                    colorBlend
                );

                half3 greenColor = lerp(
                    half3(0.0, 1.0, 0.0),
                    _GlitchColor2.rgb,
                    colorBlend
                );

                half3 blueColor = lerp(
                    half3(0.0, 0.0, 1.0),
                    _GlitchColor3.rgb,
                    colorBlend
                );

                half3 result =
                    red * redColor +
                    green * greenColor +
                    blue * blueColor;

                return half4(result, spriteAlpha);
            }

            ENDHLSL
        }
    }

    FallBack Off
}