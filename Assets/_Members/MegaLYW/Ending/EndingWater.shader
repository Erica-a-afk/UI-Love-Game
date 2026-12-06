Shader "LYW/Ending Water Reflection"
{
    Properties
    {
        _ReflectionTex("Reflection", 2D) = "black" {}
        _Water_Color("Water Color", Color) = (0,0,0,1)
        _Intensity("Intensity", Range(0,1)) = 0.3
        _JinPok("Ripple Amount", Float) = 0.0026
        _Jupasu("Ripple Frequency", Float) = 150.4
        _Speed("Ripple Speed", Float) = 2.1
        _Reflection_Intensity("Fade", Float) = 0.8
        [Toggle] _FlipY("Flip Reflection Y", Float) = 0
        _ViewRect("View Center And Size", Vector) = (0,0,17.77778,10)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_ReflectionTex);
            SAMPLER(sampler_ReflectionTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _Water_Color, _ViewRect;
                float _Intensity, _JinPok, _Jupasu, _Speed, _Reflection_Intensity, _FlipY;
            CBUFFER_END
            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float2 uv : TEXCOORD1; half4 color : COLOR; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                // 월드 좌표로 맞춰 에디터와 실제 게임의 화면 UV 차이를 피한다.
                float2 uv = (input.positionWS.xy - _ViewRect.xy) / _ViewRect.zw + 0.5;
                uv.y += sin(input.uv.y * _Jupasu + _Time.y * _Speed) * _JinPok;
                uv.y = lerp(uv.y, 1.0 - uv.y, _FlipY);
                half3 reflection = SAMPLE_TEXTURE2D(_ReflectionTex, sampler_ReflectionTex, uv).rgb;
                half fade = pow(saturate(input.uv.y), _Reflection_Intensity);
                return half4(lerp(_Water_Color.rgb, reflection, fade), saturate(_Intensity) * input.color.a);
            }
            ENDHLSL
        }
    }
}
