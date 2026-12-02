Shader "LYG/UI/Hologram Skill Icon Glitch"
{
        Properties
        {
                [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
                _Color ("Tint", Color) = (1, 1, 1, 1)
                _SliceCount ("Horizontal Slice Count", Range(4, 64)) = 20
                _Displacement ("Horizontal Displacement", Range(0, 0.2)) = 0.09
                _NoiseAmount ("Static Noise", Range(0, 1)) = 0.65
                _ColorSplit ("Color Separation", Range(0, 0.1)) = 0.025
                [HideInInspector] _GlitchStrength ("Glitch Strength", Range(0, 1)) = 0
                [HideInInspector] _GlitchTime ("Glitch Time", Float) = 0
                [HideInInspector] _SpriteUVRect ("Sprite UV Rect", Vector) = (0, 0, 1, 1)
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
                        #pragma vertex vert
                        #pragma fragment frag
                        #pragma target 3.0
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
                        float4 _MainTex_TexelSize, _TextureSampleAdd, _Color;
                        float4 _SpriteUVRect, _ClipRect;
                        float _UIMaskSoftnessX, _UIMaskSoftnessY;
                        float _GlitchStrength, _GlitchTime, _SliceCount, _Displacement, _NoiseAmount, _ColorSplit;

                        v2f vert(appdata v)
                        {
                                v2f o;
                                UNITY_SETUP_INSTANCE_ID(v);
                                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                                o.vertex = UnityObjectToClipPos(v.vertex);
                                o.uv = v.uv;
                                o.color = v.color * _Color;
                                float2 pixelSize = o.vertex.w;
                                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                                float4 rect = clamp(_ClipRect, -2e10, 2e10);
                                o.mask = float4(v.vertex.xy * 2 - rect.xy - rect.zw,
                                        0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));
                                return o;
                        }

                        float Hash(float2 p)
                        {
                                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
                        }

                        float4 SampleIcon(float2 localUV)
                        {
                                float inside = step(0, localUV.x) * step(localUV.x, 1) * step(0, localUV.y) * step(localUV.y, 1);
                                float2 minimum = _SpriteUVRect.xy;
                                float2 maximum = _SpriteUVRect.zw;
                                float2 uv = lerp(minimum, maximum, saturate(localUV));
                                float2 inset = min(_MainTex_TexelSize.xy * 0.5, (maximum - minimum) * 0.25);
                                uv = clamp(uv, minimum + inset, maximum - inset);
                                float4 color = tex2D(_MainTex, uv) + _TextureSampleAdd;
                                color.a *= inside;
                                return color;
                        }

                        float4 frag(v2f i) : SV_Target
                        {
                                float2 size = max(_SpriteUVRect.zw - _SpriteUVRect.xy, float2(0.00001, 0.00001));
                                float2 uv = (i.uv - _SpriteUVRect.xy) / size;
                                float strength = saturate(_GlitchStrength);
                                float tick = floor(_GlitchTime * 40);
                                float slice = floor(uv.y * _SliceCount);
                                float random = Hash(float2(slice, tick));
                                float shift = (random * 2 - 1) * _Displacement * strength;
                                float2 tornUV = uv + float2(shift, 0);
                                float4 color = SampleIcon(tornUV);
                                float split = _ColorSplit * strength;
                                color.r = SampleIcon(tornUV + float2(split, 0)).r;
                                color.b = SampleIcon(tornUV - float2(split, 0)).b;

                                float2 pixel = floor(uv * size * _MainTex_TexelSize.zw);
                                float noise = Hash(pixel + float2(tick * 7, tick * 13));
                                float tear = step(0.8, random);
                                color.rgb = lerp(color.rgb, noise.xxx, strength * _NoiseAmount);
                                color.rgb = lerp(color.rgb, float3(0.8, 1, 1), tear * strength * 0.65);
                                color.a *= 1 - step(0.92, Hash(float2(slice + 37, tick))) * strength * 0.8;
                                color *= i.color;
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
