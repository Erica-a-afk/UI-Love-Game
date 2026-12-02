Shader "LYW/Skyward Beam"
{
    Properties
    {
        [HDR] _Purple("Red", Color) = (1,0,0,1)
        [HDR] _Blue("Shadow", Color) = (0,0,0,1)
        _Brightness("Brightness", Range(0,8)) = 1.7
        [HideInInspector] _Mode("Mode", Float) = 0
        [HideInInspector] _Clock("Clock", Float) = 0
        [HideInInspector] _Strength("Strength", Float) = 1
        [HideInInspector] _Aspect("Aspect", Float) = 5
        [HideInInspector] _ShotAge("Shot age", Float) = -1
    }
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial)
        float4 _Purple, _Blue;
        float _Brightness, _Mode, _Clock, _Strength, _Aspect, _ShotAge;
    CBUFFER_END
    struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
    struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
    Varyings Vert(Attributes input)
    {
        Varyings o;
        o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
        o.uv = input.uv;
        o.color = input.color;
        return o;
    }
    float Hash(float2 p) { return frac(sin(dot(p,float2(127.1,311.7))) * 43758.5453); }
    float Noise(float2 p)
    {
        float2 i = floor(p), f = frac(p);
        f = f*f*(3-2*f);
        return lerp(lerp(Hash(i),Hash(i+float2(1,0)),f.x),lerp(Hash(i+float2(0,1)),Hash(i+1),f.x),f.y);
    }
    float4 Frag(Varyings input) : SV_Target
    {
        float2 uv = input.uv;
        float alpha;
        float3 color;
        if (_Mode > 2.5) return float4(_Purple.rgb,1);
        if (_Mode > 1.5)
        {
            float2 p = abs(uv-0.5)*2;
            alpha = exp2(-dot(p*float2(2.2,1),p*float2(2.2,1))*3) * (1-smoothstep(0.7,1,p.y)) * input.color.a;
            color = _Purple.rgb * input.color.rgb * _Brightness * 2;
            return float4(color*alpha,alpha);
        }
        if (_Mode > 0.5)
        {
            float2 p = (uv-0.5)*2;
            float r = length(p);
            float angle = atan2(p.y,p.x);
            if (_ShotAge < 0)
            {
                float charge = saturate(_Clock/max(_Clock-_ShotAge,0.01));
                float energy = 0;
                float stored = 0;
                // Each fragment has its own birth and arrival; delivered energy stays in the core.
                [unroll] for (int i=0; i<36; i++)
                {
                    float seed = Hash(float2(i,3));
                    float birth = (i+seed*0.7)/36*0.78;
                    float lifetime = min(0.16+Hash(float2(i,17))*0.14,0.985-birth);
                    float age = charge-birth;
                    float progress = saturate(age/lifetime);
                    stored += step(lifetime,age)/36;
                    float radius = (0.54+Hash(float2(i,9))*0.28)*(1-pow(progress,2.2));
                    float theta = i*2.39996 + progress*(0.35+seed*0.65);
                    float2 direction = float2(cos(theta),sin(theta));
                    float2 delta = p-direction*radius;
                    float across = dot(delta,float2(-direction.y,direction.x));
                    float along = dot(delta,direction);
                    float size = 0.009+seed*0.009;
                    float head = exp2(-dot(delta,delta)/(size*size)*1.5);
                    float tailLength = 0.045+progress*0.16;
                    float tail = exp2(-pow(across/size,2)*3-pow((along-tailLength*0.35)/tailLength,2)*5);
                    tail *= smoothstep(-size,0,along);
                    float visible = smoothstep(0,0.035,age)*(1-smoothstep(0.95,1,progress));
                    energy += (head+tail*0.7)*visible;
                }
                float coreRadius = lerp(0.012,0.14,sqrt(stored));
                coreRadius *= 1-smoothstep(0.86,0.995,charge)*0.3;
                float disk = 1-smoothstep(coreRadius-0.006,coreRadius+0.006,r);
                float rim = exp2(-pow((r-coreRadius)*160,2))*stored;
                float halo = exp2(-r*r*100)*stored*0.2;
                float core = disk*stored*(0.8+Noise(p*65-_Clock*10)*0.2);
                alpha = saturate(energy+rim+halo+disk*saturate(stored*4));
                color = _Purple.rgb*(energy*5+core*2+rim*3+halo);
                return float4(color*alpha*_Brightness*_Strength,alpha);
            }
            float impact = exp(-_ShotAge*11);
            float jag = sin(angle*13+_Clock*15)*0.045 + sin(angle*29-_Clock*22)*0.025;
            float ringRadius = 0.08+(1-exp(-_ShotAge*22))*0.77;
            float ring = exp2(-pow((r-ringRadius-jag)*24,2))*impact;
            float secondAge = max(_ShotAge-0.055,0);
            float secondRadius = 0.1+(1-exp(-secondAge*20))*0.6;
            float secondRing = exp2(-pow((r-secondRadius+jag)*32,2));
            secondRing *= smoothstep(0,0.012,secondAge)*exp(-secondAge*15);
            float spikes = pow(saturate(sin(angle*17+sin(angle*7)*1.2)),22);
            spikes *= exp2(-pow((r-0.48)*3.8,2))*exp(-_ShotAge*18);
            float flash = exp2(-r*r*18)*exp(-_ShotAge*65);
            float debris = pow(saturate(sin(angle*31-_Clock*9)),28);
            debris *= exp2(-pow((r-ringRadius-0.05)*20,2))*impact;
            alpha = saturate(ring+secondRing+spikes+flash*3+debris);
            color = _Purple.rgb*(ring*6+secondRing*4+spikes*7+flash*10+debris*4);
            return float4(color*alpha*_Brightness*_Strength,alpha);
        }

        float t = _Clock;
        float x = (uv.x-0.5)*2;
        float neck = saturate(uv.y*max(_Aspect,0.1)*3);
        float shoulder = sqrt(max(neck*(2-neck),0.00001));
        float flow = Noise(float2(uv.y*48-t*32,7));
        float fine = Noise(float2(uv.y*115-t*57,x*5));
        float radius = (0.54 + exp2(-pow((uv.y-0.13)*9,2))*0.15)*shoulder;
        float pressure = pow(0.5+0.5*sin(uv.y*46-_ShotAge*110),8);
        float front = exp2(-pow((uv.y-saturate(_ShotAge/0.085))*13,2))*exp(-max(_ShotAge,0)*15);
        radius *= (1-uv.y*0.1)*(1+pressure*0.10+front*0.28);
        radius += (flow-0.5)*0.045*neck;
        float bend = (sin(uv.y*23-t*17)*0.009+(Noise(float2(uv.y*67-t*45,4))-0.5)*0.025)*neck;
        float q = (x+bend)/max(radius,0.001);
        float capHeight = lerp(0.018,clamp(0.55/max(_Aspect,0.1),0.015,0.24),saturate(_ShotAge/0.18));
        float capY = max((uv.y-1+capHeight)/capHeight,0);
        float d = length(float2(q,capY));
        float aa = max(fwidth(d),0.008);
        float body = 1-smoothstep(1-aa,1+aa,d);
        float rim = exp2(-pow((d-0.98)*22,2));
        float inner = smoothstep(0.6,1,d)*body;
        float filament = exp2(-pow((abs(q)-0.72-sin(uv.y*42-t*31)*0.035)*65,2))*body;
        float stream = smoothstep(0.53,0.7,Noise(float2(x*18,uv.y*33-t*35)));
        float fringe = exp2(-pow((d-1.12)*9,2))*stream*(1+pressure*1.4+front);
        float halo = exp2(-pow(max(d-1,0)*3.2,2))*(1-body)*0.18;
        float ends = smoothstep(0,0.003,uv.y)*(1-smoothstep(0.997,1,uv.y));
        float sides = 1-smoothstep(0.91,1,abs(x));
        alpha = saturate(body+rim+fringe*0.7+halo)*ends*sides;
        color = _Blue.rgb*body;
        color += _Purple.rgb*(inner*0.65+rim*(4.5+fine*2)+filament*0.45+fringe*2.5+halo*1.4)*smoothstep(0.5,0.64,d);
        return float4(color*alpha*_Brightness*_Strength,alpha);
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
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }
}
