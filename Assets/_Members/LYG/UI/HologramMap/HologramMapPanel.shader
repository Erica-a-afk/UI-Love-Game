Shader "LYG/UI/Hologram Map Panel"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _FrameColor ("Frame Color", Color) = (0.48,0.75,0.69,0.85)
        _FillColor ("Top Fill", Color) = (0.16,0.39,0.35,0.15)
        _BottomColor ("Bottom Fill", Color) = (0.3,0.62,0.55,0.36)
        _ScanColor ("Scan Lines", Color) = (0.55,0.8,0.73,0.035)
        _LineWidth ("Border Width (Pixels)", Range(0.25,4)) = 1
        _ScanCount ("Scan Line Count", Range(0,200)) = 100
        _CornerCut ("Chamfer Width / Height", Vector) = (0.22,0.46,0,0)
        _FadeSize ("Corner Fade Width / Height", Vector) = (0.32,0.55,0,0)
        _FadeStrength ("Corner Fade Strength", Range(0,1)) = 1
        _Opacity ("Overall Opacity", Range(0,1)) = 1
        [HideInInspector] _ProjectionOrigin ("Projection Origin", Vector) = (0.5,0.5,0,0)
        [HideInInspector] _HologramHeight ("Hologram Height", Range(0,1)) = 1
        [HideInInspector] _HologramWidth ("Hologram Width", Range(0,1)) = 1
        [HideInInspector] _HologramOpacity ("Hologram Opacity", Range(0,1)) = 1
        [HideInInspector] _FlashStrength ("Opening Flash", Range(0,1)) = 0
        [HideInInspector] _TransitionLine ("Transition Line", Range(0,1)) = 0
        [HideInInspector] _LineProgress ("Line Progress", Range(0,1)) = 1
        [HideInInspector] _ConnectorExtension ("Connector Extension", Range(0,1)) = 1
        [HideInInspector] _ChargeAmount ("Charge Amount", Range(0,1)) = 1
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
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="False" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off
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
            struct appdata { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float4 mask:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            float4 _FrameColor,_FillColor,_BottomColor,_ScanColor,_ProjectionOrigin,_CornerCut,_FadeSize,_ClipRect;
            float _LineWidth,_ScanCount,_FadeStrength,_Opacity;
            float _HologramHeight,_HologramWidth,_HologramOpacity,_FlashStrength;
            float _TransitionLine,_LineProgress,_ConnectorExtension;
            float _UIMaskSoftnessX,_UIMaskSoftnessY;
            v2f vert(appdata v)
            {
                v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color;
                float2 pixelSize=o.vertex.w/abs(mul((float2x2)UNITY_MATRIX_P,_ScreenParams.xy));
                float4 rect=clamp(_ClipRect,-2e10,2e10);
                o.mask=float4(v.vertex.xy*2-rect.xy-rect.zw,0.25/(0.25*float2(_UIMaskSoftnessX,_UIMaskSoftnessY)+abs(pixelSize)));
                return o;
            }
            float Side(float2 p,float2 a,float2 b)
            {
                float2 e=b-a,q=p-a;
                return (e.x*q.y-e.y*q.x)/max(length(e),0.00001);
            }
            float Line(float2 p,float2 a,float2 b,float2 pixel,float width)
            {
                float2 q=(p-a)/pixel,e=(b-a)/pixel;
                float t=saturate(dot(q,e)/max(dot(e,e),0.00001));
                return 1-smoothstep(max(0,width*0.5-0.5),width*0.5+0.5,length(q-e*t));
            }
            void Over(inout float4 result,float4 color,float mask)
            {
                float alpha=saturate(color.a*mask);
                result.rgb=color.rgb*alpha+result.rgb*(1-alpha);
                result.a=alpha+result.a*(1-alpha);
            }
            fixed4 frag(v2f i):SV_Target
            {
                float2 scale=max(float2(_HologramWidth,_HologramHeight),0.00001);
                float2 p=(i.uv-_ProjectionOrigin.xy)/scale+_ProjectionOrigin.xy;
                float2 screenPixel=max(fwidth(i.uv),0.000001);
                float2 pixel=screenPixel/scale;
                float2 a=float2(0.025+_CornerCut.x,0.975),b=float2(0.975,0.975);
                float2 c=float2(0.975,0.025+_CornerCut.y),d=float2(0.975-_CornerCut.x,0.025);
                float2 e=float2(0.025,0.025),f=float2(0.025,0.975-_CornerCut.y);
                float s=max(max(max(Side(p,a,b),Side(p,b,c)),max(Side(p,c,d),Side(p,d,e))),max(Side(p,e,f),Side(p,f,a)));
                float aa=max(fwidth(s)*0.5,0.00001);
                float inside=1-smoothstep(-aa,aa,s);
                float border=max(max(max(Line(p,a,b,pixel,_LineWidth),Line(p,b,c,pixel,_LineWidth)),max(Line(p,c,d,pixel,_LineWidth),Line(p,d,e,pixel,_LineWidth))),max(Line(p,e,f,pixel,_LineWidth),Line(p,f,a,pixel,_LineWidth)));
                float tr=length((p-b)/max(_FadeSize.xy,0.001));
                float bl=length((p-e)/max(_FadeSize.xy,0.001));
                float fade=lerp(1,smoothstep(0,1,min(tr,bl)),_FadeStrength);
                float4 result=0;
                float4 fill=lerp(_FillColor,_BottomColor,pow(saturate(1-p.y),1.6));
                Over(result,fill,inside);
                float scan=1-smoothstep(0.1,0.3,abs(frac(p.y*_ScanCount)-0.5));
                Over(result,_ScanColor,scan*inside);
                float4 frame=_FrameColor; frame.rgb=lerp(frame.rgb,float3(0.85,1,0.96),saturate(_FlashStrength)*0.45);
                Over(result,frame,border);
                float accent=max(Line(p,float2(0.88,0.92),float2(0.95,0.92),pixel,_LineWidth),Line(p,float2(0.915,0.905),float2(0.95,0.905),pixel,_LineWidth));
                accent=max(accent,max(Line(p,float2(0.05,0.08),float2(0.12,0.08),pixel,_LineWidth),Line(p,float2(0.05,0.065),float2(0.085,0.065),pixel,_LineWidth)));
                Over(result,_FrameColor,accent*0.5);
                result*=fade*_HologramOpacity*(1-_TransitionLine)*step(0.0001,_HologramWidth);
                // Same line-rise -> horizontal-spread phases as HologramSkillSlot.
                float beam=Line(i.uv,float2(_ProjectionOrigin.x,0.025),float2(_ProjectionOrigin.x,lerp(0.025,0.975,saturate(_LineProgress))),screenPixel,max(1.25,_LineWidth));
                Over(result,float4(0.8,1,0.93,1),beam*_TransitionLine*step(0.0001,_LineProgress));
                float seed=Line(i.uv,float2(_ProjectionOrigin.x,0.01),float2(_ProjectionOrigin.x,0.01+0.015*_ConnectorExtension),screenPixel,_LineWidth);
                Over(result,_FrameColor,seed*_ConnectorExtension*(1-_HologramOpacity));
                result.rgb=result.rgb/max(result.a,0.00001)*i.color.rgb;
                result.a*=i.color.a*_Opacity;
                #ifdef UNITY_UI_CLIP_RECT
                    float2 mask=saturate((_ClipRect.zw-_ClipRect.xy-abs(i.mask.xy))*i.mask.zw);
                    result.a*=mask.x*mask.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(result.a-0.001);
                #endif
                return result;
            }
            ENDCG
        }
    }
    Fallback Off
}
