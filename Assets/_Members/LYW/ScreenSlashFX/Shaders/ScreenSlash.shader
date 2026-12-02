Shader "LYW/UI/Screen Slash"
{
    Properties
    {
        [PerRendererData] _MainTex("Captured Screen", 2D) = "white" {}
        _Red("Cut Color", Color) = (1,0,0,1)
        [HideInInspector] _Elapsed("Elapsed", Float) = 0
        [HideInInspector] _LineTime("Line Time", Float) = 0.025
        [HideInInspector] _FallTime("Fall Time", Float) = 1.25
        [HideInInspector] _HoldTime("Line Hold", Float) = 0.24
        [HideInInspector] _HitStop("Hit Stop", Float) = 0.065
        [HideInInspector] _Aspect("Aspect", Float) = 1.7778
        [HideInInspector] _Angle("Angle", Float) = -12
        [HideInInspector] _Pivot("Pivot", Vector) = (0.5,0.5,0,0)
        [HideInInspector] _Slide("Slide", Float) = 0.26
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Red, _Pivot;
            float _Elapsed, _LineTime, _FallTime, _HoldTime, _HitStop, _Aspect, _Angle, _Slide;
            struct Input { float4 vertex:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct Output { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            Output Vert(Input input)
            {
                Output output;
                output.vertex=UnityObjectToClipPos(input.vertex);
                output.uv=input.uv; output.color=input.color;
                return output;
            }
            float4 ScreenColor(float2 uv)
            {
                #if UNITY_UV_STARTS_AT_TOP
                uv.y=1-uv.y;
                #endif
                return tex2D(_MainTex,uv);
            }
            float CutFlash()
            {
                float age=_Elapsed-_LineTime-_HoldTime;
                return step(0,age)*(1-smoothstep(_HitStop+0.12,_HitStop+0.28,age));
            }
            float4 Piece(float2 p,float side,float fall,float2 tangent,float2 normal)
            {
                float span=abs(tangent.x)*_Aspect+abs(tangent.y);
                float travel=span*(1+max(_Slide,0))*(fall*0.25+fall*fall*0.75);
                float2 source=p-tangent*side*travel;
                float2 uv=source/float2(_Aspect,1)+_Pivot.xy;
                float distance=dot(source,normal);
                float mask=step(0,side*distance)*step(0,uv.x)*step(uv.x,1)*step(0,uv.y)*step(uv.y,1);
                float4 image=ScreenColor(saturate(uv));
                float edge=exp2(-pow(distance/0.005,2))*exp(-fall*7);
                float redFlash=exp2(-pow(distance/0.026,2))*CutFlash();
                image.rgb=lerp(image.rgb,_Red.rgb,saturate(edge+redFlash*0.95));
                image.a*=mask;
                return float4(image.rgb*image.a,image.a);
            }
            float4 Frag(Output input):SV_Target
            {
                float2 p=(input.uv-_Pivot.xy)*float2(_Aspect,1);
                float2 tangent=float2(cos(radians(_Angle)),sin(radians(_Angle)));
                float2 normal=float2(-tangent.y,tangent.x);
                float impactTime=_LineTime+_HoldTime;
                if(_Elapsed<impactTime+_HitStop)
                {
                    float reveal=smoothstep(0,max(_LineTime,0.001),_Elapsed);
                    float distance=abs(dot(p,normal));
                    float cutLine=exp2(-pow(distance/0.0018,2));
                    float glow=exp2(-pow(distance/0.009,2))*0.4;
                    float4 image=ScreenColor(input.uv);
                    image.rgb=lerp(image.rgb,_Red.rgb,saturate(cutLine+glow)*reveal);
                    float flash=CutFlash();
                    float redFlash=exp2(-pow(distance/0.026,2))*flash;
                    image.rgb=lerp(image.rgb,_Red.rgb,saturate(redFlash*0.95+cutLine*flash));
                    return float4(image.rgb*image.a,image.a)*input.color;
                }
                float fall=saturate((_Elapsed-impactTime-_HitStop)/max(_FallTime,0.001));
                fall*=fall;
                float4 a=Piece(p,1,fall,tangent,normal);
                float4 b=Piece(p,-1,fall,tangent,normal);
                return (a+b*(1-a.a))*input.color;
            }
            ENDCG
        }
    }
}
