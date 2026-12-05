Shader "LYG/UI/Auto Glitch"
{
    Properties
    {
        [PerRendererData] _MainTex ("Image Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Strength ("Glitch Strength", Range(0,1)) = 0.55
        _Interval ("Burst Interval (0 = Continuous)", Range(0,5)) = 1.4
        _Duration ("Burst Duration (Seconds)", Range(0.02,0.5)) = 0.18
        _Speed ("Glitch Changes Per Second", Range(1,60)) = 24
        _SliceCount ("Horizontal Slice Count", Range(4,80)) = 28
        _Displacement ("Horizontal Displacement", Range(0,0.1)) = 0.035
        _ColorSplit ("RGB Separation", Range(0,0.04)) = 0.008
        _NoiseAmount ("Static Noise", Range(0,1)) = 0.08
        _Dropout ("Signal Dropout", Range(0,1)) = 0.25
        _SpriteUVRect ("Sprite UV Rect (Standalone PNG: 0,0,1,1)", Vector) = (0,0,1,1)
        _PreviewTime ("Preview Time (-1 = Auto)", Float) = -1
        // 기존 HologramIconGlitch의 스프라이트 UV 자동 갱신과 호환합니다.
        [HideInInspector] _GlitchStrength ("Icon Change Strength", Float) = 0
        [HideInInspector] _GlitchTime ("Icon Change Time", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 mask : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            sampler2D _MainTex;
            float4 _MainTex_TexelSize, _TextureSampleAdd, _Color, _ClipRect, _SpriteUVRect;
            float _UIMaskSoftnessX, _UIMaskSoftnessY;
            float _Strength, _Interval, _Duration, _Speed, _SliceCount;
            float _Displacement, _ColorSplit, _NoiseAmount, _Dropout, _PreviewTime;
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color;
                o.uv = v.uv;
                float2 pixelSize = o.vertex.w;
                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 rect = clamp(_ClipRect, -2e10, 2e10);
                o.mask = float4(v.vertex.xy * 2 - rect.xy - rect.zw,
                    0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));
                return o;
            }
            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1,311.7))) * 43758.5453);
            }
            float4 SampleImage(float2 localUV)
            {
                float inside = step(0,localUV.x) * step(localUV.x,1) * step(0,localUV.y) * step(localUV.y,1);
                float2 extent = max(_SpriteUVRect.zw - _SpriteUVRect.xy, 0.00001);
                float2 inset = min(abs(_MainTex_TexelSize.xy) * 0.5, extent * 0.25);
                float2 uv = clamp(lerp(_SpriteUVRect.xy,_SpriteUVRect.zw,saturate(localUV)),
                    _SpriteUVRect.xy + inset, _SpriteUVRect.zw - inset);
                float4 color = tex2D(_MainTex,uv) + _TextureSampleAdd;
                color.a *= inside;
                return color;
            }
            float4 frag(v2f i) : SV_Target
            {
                float t = _PreviewTime >= 0 ? _PreviewTime : _Time.y;
                float interval = max(0.02,_Interval);
                float duration = clamp(_Duration,0.001,interval);
                float phase = frac(t / interval) * interval;
                float envelope = _Interval <= 0 ? 1 : 1 - smoothstep(duration * 0.6,duration,phase);
                float strength = saturate(_Strength) * envelope;
                float2 extent = max(_SpriteUVRect.zw - _SpriteUVRect.xy,0.00001);
                float2 uv = (i.uv - _SpriteUVRect.xy) / extent;
                float tick = floor(t * max(1,_Speed));
                float slice = floor(uv.y * max(1,_SliceCount));
                float random = Hash(float2(slice,tick));
                float tear = step(0.62,random);
                float shift = (random * 2 - 1) * _Displacement * tear * strength;
                float2 torn = uv + float2(shift,0);
                float split = _ColorSplit * strength * (0.25 + 0.75 * tear);
                float4 center = SampleImage(torn);
                float4 red = SampleImage(torn + float2(split,0));
                float4 blue = SampleImage(torn - float2(split,0));
                // 채널별 알파를 함께 처리해 투명 영역의 색 번짐을 막습니다.
                float alpha = max(center.a,max(red.a,blue.a));
                float3 rgb = float3(red.r * red.a,center.g * center.a,blue.b * blue.a) / max(alpha,0.00001);
                float2 pixel = floor(uv * extent * _MainTex_TexelSize.zw);
                float noise = Hash(pixel + float2(tick * 7,tick * 13));
                rgb = lerp(rgb,noise.xxx,strength * saturate(_NoiseAmount));
                float signal = 1 - step(0.84,random) * saturate(_Dropout) * strength;
                float4 color = float4(rgb,alpha * signal) * i.color;
                #ifdef UNITY_UI_CLIP_RECT
                    float2 mask = saturate((_ClipRect.zw - _ClipRect.xy - abs(i.mask.xy)) * i.mask.zw);
                    color.a *= mask.x * mask.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(color.a - 0.001);
                #endif
                return color;
            }
            ENDCG
        }
    }
    Fallback Off
}


