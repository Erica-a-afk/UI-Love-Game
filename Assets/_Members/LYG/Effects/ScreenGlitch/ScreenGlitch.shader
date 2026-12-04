Shader "LYG/Fullscreen/Screen Glitch"
{
    Properties
    {
        _EffectStrength ("Effect Strength (0 Off - 1 Full)", Range(0,1)) = 0
        _Speed ("Glitch Changes Per Second", Range(1,60)) = 24
        _SliceCount ("Horizontal Slice Count", Range(4,100)) = 40
        _Displacement ("Horizontal Displacement (Pixels)", Range(0,80)) = 18
        _ColorSplit ("RGB Separation (Pixels)", Range(0,20)) = 4
        _Noise ("Static Noise", Range(0,1)) = 0.025
        _Dropout ("Signal Dropout", Range(0,1)) = 0.2
        _PreviewTime ("Preview Time (-1 Auto)", Float) = -1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "ScreenGlitch"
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
                float _EffectStrength, _Speed, _SliceCount;
                float _Displacement, _ColorSplit, _Noise, _Dropout, _PreviewTime;
            CBUFFER_END
            float Hash(float2 p)
            {
                return frac(sin(dot(p,float2(127.1,311.7))) * 43758.5453);
            }
            half4 ReadScreen(float2 uv)
            {
                float2 inset = abs(_BlitTexture_TexelSize.xy) * 0.5;
                return SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,clamp(uv,inset,1-inset));
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 original = ReadScreen(uv);
                if (_EffectStrength <= 0.0001) return original;
                float t = _PreviewTime >= 0 ? _PreviewTime : _Time.y;
                float strength = saturate(_EffectStrength);
                if (strength <= 0.0001) return original;
                float tick = floor(t * max(1,_Speed));
                float row = floor(uv.y * max(1,_SliceCount));
                float random = Hash(float2(row,tick));
                float tear = step(0.68,random);
                float2 pixel = abs(_BlitTexture_TexelSize.xy);
                float2 shifted = uv + float2((random*2-1)*tear*_Displacement*pixel.x*strength,0);
                float split = _ColorSplit*pixel.x*strength*(0.2+0.8*tear);
                half4 center = ReadScreen(shifted);
                float3 color = float3(ReadScreen(shifted+float2(split,0)).r,
                    center.g,ReadScreen(shifted-float2(split,0)).b);
                float grain = Hash(floor(uv/pixel)+float2(tick*7,tick*13));
                color = max(0,color+(grain-0.5)*saturate(_Noise)*strength);
                color *= 1-step(0.92,random)*saturate(_Dropout)*strength;
                return half4(color,original.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

