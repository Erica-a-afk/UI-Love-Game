Shader "LYW/Particles/Wavy Red Outline"
{
    Properties
    {
        _MainTex("Shape (Alpha)", 2D) = "white" {}
        [HDR] _Color("Outline Color", Color) = (3,0.015,0.04,1)
        _OutlineWidth("Outline Width (Texture Pixels)", Range(0.5,6)) = 2
        _WaveStrength("Wave Amount", Range(0,0.1)) = 0.025
        _WaveScale("Wave Detail", Range(1,30)) = 9
        _WaveSpeed("Wave Speed", Range(0,10)) = 1.7
    }

    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    TEXTURE2D(_MainTex);
    SAMPLER(sampler_MainTex);
    CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_ST, _MainTex_TexelSize, _Color;
        float _OutlineWidth, _WaveStrength, _WaveScale, _WaveSpeed;
    CBUFFER_END

    struct Attributes
    {
        float4 positionOS : POSITION;
        float2 uv : TEXCOORD0;
        float4 color : COLOR;
    };
    struct Varyings
    {
        float4 positionCS : SV_POSITION;
        float2 uv : TEXCOORD0;
        float4 color : COLOR;
    };
    Varyings Vert(Attributes input)
    {
        Varyings output;
        output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
        output.uv = TRANSFORM_TEX(input.uv, _MainTex);
        output.color = input.color;
        return output;
    }
    float Hash(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
    float Noise(float2 p)
    {
        float2 i=floor(p), f=frac(p);
        f=f*f*(3-2*f);
        return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);
    }
    float Mask(float2 uv)
    {
        float inside=step(0,uv.x)*step(uv.x,1)*step(0,uv.y)*step(uv.y,1);
        return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,saturate(uv)).a*inside;
    }
    float4 Frag(Varyings input) : SV_Target
    {
        float padding=_OutlineWidth*max(_MainTex_TexelSize.x,_MainTex_TexelSize.y)+_WaveStrength+0.01;
        // Keep the displaced outline inside the particle quad.
        float2 uv=(input.uv-0.5)*(1+padding*2)+0.5;
        float t=_Time.y*_WaveSpeed;
        float2 p=uv*_WaveScale;
        uv += (float2(Noise(p+float2(t,-t*0.7)),Noise(p+float2(-t*0.6,t)+17))-0.5)*_WaveStrength*2;
        float2 offset=_MainTex_TexelSize.xy*_OutlineWidth;
        float center=Mask(uv);
        float outer=max(max(Mask(uv+float2(offset.x,0)),Mask(uv-float2(offset.x,0))),
                        max(Mask(uv+float2(0,offset.y)),Mask(uv-float2(0,offset.y))));
        float2 diagonal=offset*0.7071;
        outer=max(outer,max(max(Mask(uv+diagonal),Mask(uv-diagonal)),
                            max(Mask(uv+float2(diagonal.x,-diagonal.y)),Mask(uv+float2(-diagonal.x,diagonal.y)))));
        float alpha=saturate(outer-center)*_Color.a*input.color.a;
        float3 color=_Color.rgb*input.color.rgb;
        return float4(color*alpha,alpha);
    }
    ENDHLSL

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }
}
