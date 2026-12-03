Shader "LYG/UI/Hologram Skill Frame"
{
        Properties
        {
                [PerRendererData] _MainTex ("Sprite (leave Image Source empty)", 2D) = "white" {}
                _FrameColor ("Frame Color", Color) = (0.48, 0.8, 0.73, 0.85)
                _FillColor ("Panel Top Color / Opacity", Color) = (0.25, 0.55, 0.48, 0.015)
                _BottomColor ("Panel Bottom Color / Opacity", Color) = (0.48, 0.8, 0.73, 0.45)
                _GradientPower ("Gradient Falloff", Range(0.2, 4)) = 1.4
                _ScanColor ("Scanline Color / Opacity", Color) = (0.55, 0.8, 0.75, 0.12)
                _BaseColor ("Base Fill / Opacity", Color) = (0.07, 0.1, 0.1, 0.65)
                _BaseEdgeColor ("Base Edge Color", Color) = (0.4, 0.65, 0.6, 0.65)
                _LineWidth ("Frame Width (screen pixels)", Range(0.25, 4)) = 0.8
                _BaseLineWidth ("Base Width (screen pixels)", Range(0.25, 4)) = 0.7
                _ScanCount ("Scanline Count", Range(0, 120)) = 55
                _ScanWidth ("Scanline Width (screen pixels)", Range(0.1, 2)) = 0.4
                _BaseWidth ("Base Length", Range(0.3, 0.8)) = 0.57
                _BaseHeight ("Base Height", Range(0.02, 0.1)) = 0.055
                _BaseGap ("Neck Height", Range(0.01, 0.06)) = 0.035
                [HideInInspector] _TransitionLine ("Transition Line", Range(0, 1)) = 0
                [HideInInspector] _LineProgress ("Line Progress", Range(0, 1)) = 1
                _ConnectorExtension ("Connector Extension", Range(0, 1)) = 1
                _StemWidth ("Neck Width", Range(0.02, 0.16)) = 0.075
                [HideInInspector] _ProjectionOrigin ("Projection Origin", Vector) = (0.43, 0.18, 0, 0)
                _HologramHeight ("Hologram Height", Range(0, 1)) = 1
                _HologramWidth ("Hologram Width", Range(0, 1)) = 1
                _HologramOpacity ("Hologram Opacity", Range(0, 1)) = 1
                _FlashStrength ("TV Flash", Range(0, 1)) = 0
                _ChargeAmount ("Base Charge", Range(0, 1)) = 1
                _ChargeColor ("Base Charge Color / Opacity", Color) = (0.48, 0.8, 0.73, 0.5)
                _Opacity ("Overall Opacity", Range(0, 1)) = 1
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
                                float4 localPosition : TEXCOORD1;
                                float4 mask : TEXCOORD2;
                                UNITY_VERTEX_OUTPUT_STEREO
                        };
                        float4 _FrameColor, _FillColor, _BottomColor, _ScanColor, _BaseColor, _BaseEdgeColor;
                        float _GradientPower;
                        float _HologramHeight, _HologramWidth, _HologramOpacity, _FlashStrength, _ChargeAmount;
                        float4 _ChargeColor, _ProjectionOrigin;
                        float _ConnectorExtension, _TransitionLine, _LineProgress;
                        float4 _ClipRect;
                        float _UIMaskSoftnessX, _UIMaskSoftnessY;
                        float _LineWidth, _BaseLineWidth, _ScanCount, _ScanWidth;
                        float _BaseWidth, _BaseHeight, _BaseGap, _StemWidth, _Opacity;

                        v2f vert(appdata v)
                        {
                                v2f o;
                                UNITY_SETUP_INSTANCE_ID(v);
                                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                                o.localPosition = v.vertex;
                                o.vertex = UnityObjectToClipPos(v.vertex);
                                o.uv = v.uv;
                                o.color = v.color;
                                float2 pixelSize = o.vertex.w;
                                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                                float4 rect = clamp(_ClipRect, -2e10, 2e10);
                                o.mask = float4(v.vertex.xy * 2 - rect.xy - rect.zw, 
                                        0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));
                                return o;
                        }

                        float Side(float2 p, float2 a, float2 b)
                        {
                                float2 e = b - a;
                                float2 q = p - a;
                                return (e.x * q.y - e.y * q.x) / max(length(e), 0.00001);
                        }

                        // Clockwise convex quadrilateral, antialiased in screen space.
                        float Quad(float2 p, float2 a, float2 b, float2 c, float2 d)
                        {
                                float s = max(max(Side(p, a, b), Side(p, b, c)), max(Side(p, c, d), Side(p, d, a)));
                                float aa = max(fwidth(s) * 0.5, 0.00001);
                                return 1 - smoothstep(-aa, aa, s);
                        }

                        float Line(float2 p, float2 a, float2 b, float2 pixelUV, float width)
                        {
                                float2 q = (p-a) / pixelUV;
                                float2 e = (b-a) / pixelUV;
                                float t = saturate(dot(q, e) / max(dot(e, e), 0.00001));
                                float distancePixels = length(q-e*t);
                                return 1 - smoothstep(max(0, width*0.5-0.5), width*0.5+0.5, distancePixels);
                        }

                        // Premultiplied internal composition avoids dark fringes between layers.
                        void Over(inout float4 result, float4 color, float coverage)
                        {
                                float a = saturate(color.a * coverage);
                                result.rgb = color.rgb * a + result.rgb * (1-a);
                                result.a = a + result.a * (1-a);
                        }

                        float4 frag(v2f i) : SV_Target
                        {
                                float2 originalUV = i.uv;
                                float2 scale = max(float2(_HologramWidth, _HologramHeight), float2(0.002, 0.002));
                                float2 p = (originalUV-_ProjectionOrigin.xy)/scale+_ProjectionOrigin.xy;
                                float2 pixelUV = max(fwidth(p), float2(0.00001, 0.00001));
                                float2 tl = float2(0.08, 0.91), tr = float2(0.94, 0.91);
                                float2 bl = float2(0.21, 0.18), br = float2(0.65, 0.18);
                                float panel = Quad(p, tl, tr, br, bl);
                                float4 result = 0;
                                // Normalize against the panel itself, excluding the pedestal.
                                float height = saturate((p.y-bl.y)/(tl.y-bl.y));
                                float bottomWeight = pow(1-height, max(_GradientPower, 0.001));
                                Over(result, lerp(_FillColor, _BottomColor, bottomWeight), panel);

                                float scanDistance = abs(frac(p.y * max(_ScanCount, 1) + 0.5)-0.5);
                                float scanPixel = scanDistance / max(pixelUV.y * max(_ScanCount, 1), 0.00001);
                                float scans = 1-smoothstep(max(0, _ScanWidth*0.5-0.5), _ScanWidth*0.5+0.5, scanPixel);
                                Over(result, _ScanColor, lerp(0.25, 1, bottomWeight) * scans * panel * step(0.5, _ScanCount) * (1-smoothstep(0.35, 0.65, pixelUV.y*_ScanCount)));

                                float edge = max(Line(p, tl, bl, pixelUV, _LineWidth), Line(p, bl, br, pixelUV, _LineWidth));
                                edge = max(edge, Line(p, br, float2(0.925, 0.88), pixelUV, _LineWidth));
                                edge = max(edge, Line(p, tl, float2(0.145, 0.91), pixelUV, _LineWidth));
                                edge = max(edge, Line(p, float2(0.84, 0.965), float2(0.965, 0.965), pixelUV, _LineWidth));
                                edge = max(edge, Line(p, float2(0.84, 0.935), float2(0.95, 0.935), pixelUV, _LineWidth));
                                edge = max(edge, Line(p, float2(0.95, 0.935), float2(0.946, 0.925), pixelUV, _LineWidth));
                                Over(result, _FrameColor, edge);

                                // Only the hologram collapses. The pedestal stays in its original coordinates.
                                float2 screenPixelUV = max(fwidth(originalUV), float2(0.00001, 0.00001));
                                float tube = Line(originalUV, float2(_ProjectionOrigin.x+(0.08-_ProjectionOrigin.x)*_HologramWidth, _ProjectionOrigin.y), 
                                        float2(_ProjectionOrigin.x+(0.94-_ProjectionOrigin.x)*_HologramWidth, _ProjectionOrigin.y), screenPixelUV, 1.5);
                                Over(result, float4(0.9, 1, 1, 1), tube*_FlashStrength*(1-smoothstep(0.02, 0.12, _HologramHeight)));
                                result.rgb = lerp(result.rgb, result.aaa, saturate(_FlashStrength*0.6));
                                result *= 1 - _TransitionLine;

                                // 세로선은 받침대 위로만 보이며, 아래로 내려가면 받침대 안으로 숨습니다.
                                float travel = saturate(_LineProgress);
                                float offsetY = (0.965 - _ProjectionOrigin.y) * (1 - travel);
                                float2 beamBottom = float2(_ProjectionOrigin.x, _ProjectionOrigin.y - offsetY);
                                float2 beamTop = float2(_ProjectionOrigin.x, 0.965 - offsetY);
                                float beam = Line(originalUV, beamBottom, beamTop, screenPixelUV, max(1.25, _LineWidth * 1.7));
                                float aboveBase = smoothstep(_ProjectionOrigin.y - screenPixelUV.y * 0.5,
                                        _ProjectionOrigin.y + screenPixelUV.y * 0.5, originalUV.y);
                                float4 beamColor = _FrameColor;
                                beamColor.rgb = lerp(beamColor.rgb, float3(0.9, 1, 1), 0.65 + _FlashStrength * 0.35);
                                Over(result, beamColor, beam * aboveBase * step(0.0001, travel) * _TransitionLine);
                                result *= _HologramOpacity;
                                p = originalUV;
                                pixelUV = screenPixelUV;
                                float center = 0.43;
                                float baseTop = 0.18-_BaseGap;
                                float baseBottom = baseTop-_BaseHeight;
                                float2 a = float2(center-_BaseWidth*0.5+0.035, baseTop);
                                float2 b = float2(center+_BaseWidth*0.5, baseTop);
                                float2 c = float2(b.x-0.035, baseBottom);
                                float2 d = float2(a.x-0.035, baseBottom);
                                float connectorTop = baseTop + _BaseGap * saturate(_ConnectorExtension);
                                float connectorVisible = step(0.0001, _ConnectorExtension);
                                float2 ntl = float2(center-_StemWidth*0.5, connectorTop);
                                float2 ntr = float2(center+_StemWidth*0.5, connectorTop);
                                float2 nbr = float2(ntr.x, baseTop), nbl = float2(ntl.x, baseTop);
                                Over(result, _BaseColor, max(Quad(p, a, b, c, d), Quad(p, ntl, ntr, nbr, nbl) * connectorVisible));
                                float baseY = saturate((p.y-baseBottom)/max(_BaseHeight, 0.001));
                                float left = lerp(d.x, a.x, baseY);
                                float right = lerp(c.x, b.x, baseY);
                                float chargeX = (p.x-left)/max(right-left, 0.001);
                                float chargeAA = max(fwidth(chargeX), 0.00001);
                                float chargeMask = (1-smoothstep(_ChargeAmount-chargeAA, _ChargeAmount+chargeAA, chargeX))
                                        * step(0.0001, _ChargeAmount);
                                chargeMask = lerp(chargeMask, 1, step(0.9999, _ChargeAmount));
                                float4 chargeColor = _ChargeColor;
                                chargeColor.rgb = lerp(chargeColor.rgb, float3(1, 1, 1), _FlashStrength*step(0.9999, _ChargeAmount)*0.5);
                                Over(result, chargeColor, Quad(p, a, b, c, d)*chargeMask);
                                float baseEdge = max(max(Line(p, a, b, pixelUV, _BaseLineWidth), Line(p, b, c, pixelUV, _BaseLineWidth)), 
                                        max(Line(p, c, d, pixelUV, _BaseLineWidth), Line(p, d, a, pixelUV, _BaseLineWidth)));
                                baseEdge = max(baseEdge, Line(p, ntl, nbl, pixelUV, _BaseLineWidth) * connectorVisible);
                                baseEdge = max(baseEdge, Line(p, ntr, nbr, pixelUV, _BaseLineWidth) * connectorVisible);
                                // A small bevel at the center ties the base to the fine line language.
                                float2 n0 = float2(center-0.045, baseBottom);
                                float2 n1 = float2(center-0.035, baseBottom+0.012);
                                float2 n2 = float2(center+0.035, baseBottom+0.012);
                                float2 n3 = float2(center+0.045, baseBottom);
                                baseEdge = max(baseEdge, Line(p, n0, n1, pixelUV, _BaseLineWidth));
                                baseEdge = max(baseEdge, Line(p, n1, n2, pixelUV, _BaseLineWidth));
                                baseEdge = max(baseEdge, Line(p, n2, n3, pixelUV, _BaseLineWidth));
                                Over(result, _BaseEdgeColor, baseEdge);

                                result.rgb = result.rgb / max(result.a, 0.00001) * i.color.rgb;
                                result.a *= i.color.a * _Opacity;
                                #ifdef UNITY_UI_CLIP_RECT
                                        float2 m = saturate((_ClipRect.zw-_ClipRect.xy-abs(i.mask.xy))*i.mask.zw);
                                        result.a *= m.x*m.y;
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
