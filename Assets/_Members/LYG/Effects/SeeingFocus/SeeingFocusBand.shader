Shader "LYG/Fullscreen/Seeing Focus Band"
{
    Properties
    {
        _EffectStrength ("Effect Strength", Range(0,1)) = 0
        _FocusPoints ("Player XY / Target XY", Vector) = (0.3,0.3,0.7,0.7)
        _BandWidth ("Band Width (Screen Height)", Range(0.1,1.5)) = 0.6
        _EdgeSoftness ("Band Edge Softness", Range(0.0005,0.1)) = 0.003
        _Darkness ("Outside Darkness", Range(0,1)) = 0.98
        _LineColor ("Outside Outline Color", Color) = (0.055,0.1,0.14,1)
        _Thickness ("Outline Thickness (Pixels)", Range(0.5,3)) = 1
        _Threshold ("Outline Threshold", Range(0.005,0.5)) = 0.06
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "SeeingFocusBand"
            ZWrite Off ZTest Always Cull Off Blend Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _EffectStrength;
                float4 _FocusPoints;
                float _BandWidth;
                float _EdgeSoftness;
                float _Darkness;
                float4 _LineColor;
                float _Thickness;
                float _Threshold;
            CBUFFER_END
            float Luma(float2 uv)
            {
                return dot(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb, float3(0.2126,0.7152,0.0722));
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 original = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                if (_EffectStrength <= 0.0001) return original;
                float2 screenUV = uv;
                float aspect = abs(_BlitTexture_TexelSize.z / max(_BlitTexture_TexelSize.w, 1.0));
                float2 scale = float2(aspect,1);
                float2 start = _FocusPoints.xy * scale;
                float2 delta = (_FocusPoints.zw - _FocusPoints.xy) * scale;
                float2 direction = dot(delta,delta)>0.00001 ? normalize(delta) : normalize(float2(1,0.65));
                float2 relative = screenUV * scale - start;
                float distanceToLine = abs(relative.x * direction.y - relative.y * direction.x);
                float outside = smoothstep(_BandWidth * 0.5, _BandWidth * 0.5 + max(_EdgeSoftness,0.0001), distanceToLine);
                if (outside <= 0.0001) return original;
                float2 pixel = abs(_BlitTexture_TexelSize.xy) * _Thickness;
                float tl=Luma(uv+pixel*float2(-1,1)), tc=Luma(uv+pixel*float2(0,1)), tr=Luma(uv+pixel*float2(1,1));
                float ml=Luma(uv+pixel*float2(-1,0)), mr=Luma(uv+pixel*float2(1,0));
                float bl=Luma(uv+pixel*float2(-1,-1)), bc=Luma(uv+pixel*float2(0,-1)), br=Luma(uv+pixel*float2(1,-1));
                float2 gradient = float2(tr+2*mr+br-tl-2*ml-bl, tl+2*tc+tr-bl-2*bc-br)*0.25;
                float edge = smoothstep(_Threshold*0.6, _Threshold*1.4, length(gradient));
                float3 background = original.rgb * (1-saturate(_Darkness));
                float3 filtered = lerp(background,_LineColor.rgb,edge);
                return half4(lerp(original.rgb,filtered,outside*saturate(_EffectStrength)),original.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
