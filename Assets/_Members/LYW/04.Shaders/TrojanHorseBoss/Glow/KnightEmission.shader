Shader "LYW/Knight Emission"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}
        [PerRendererData] _EmissionMask("Sword and Outline Mask", 2D) = "black" {}
        _GlowIntensity("Glow Strength", Range(0, 10)) = 2.5
        [HDR] _GlowTint("Glow Tint", Color) = (1,1,1,1)
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor("Renderer Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
        TEXTURE2D(_EmissionMask); SAMPLER(sampler_EmissionMask);
        CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            half4 _GlowTint;
            half _GlowIntensity;
        CBUFFER_END
        struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
        struct Varyings { COMMON_2D_OUTPUTS half4 color : COLOR; };
        Varyings GlowVertex(Attributes input)
        {
            Varyings output=(Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            SetUpSpriteInstanceProperties();
            input.positionOS=UnityFlipSprite(input.positionOS,unity_SpriteProps.xy);
            output.positionCS=TransformObjectToHClip(input.positionOS);
            output.uv=input.uv;
            output.color=input.color*_Color*unity_SpriteColor;
            return output;
        }
        half4 GlowFragment(Varyings input):SV_Target
        {
            half4 color=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv)*input.color;
            half mask=SAMPLE_TEXTURE2D(_EmissionMask,sampler_EmissionMask,input.uv).r;
            color.rgb+=color.rgb*mask*_GlowIntensity*_GlowTint.rgb;
            return color;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex GlowVertex
            #pragma fragment GlowFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex GlowVertex
            #pragma fragment GlowFragment
            #pragma multi_compile_instancing
            ENDHLSL
        }
    }
}
