Shader "Custom/AutoBurstHorizontalGlitch"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _WaitTime ("Wait Time", Float) = 3
        _PulseDuration ("Pulse Duration", Float) = 0.055
        _SecondPulseGap ("Second Pulse Gap", Float) = 0.06
        _DoublePulseChance ("Double Pulse Chance", Range(0, 1)) = 0.45

        _Strength ("Strength", Float) = 0.08
        _BandCount ("Band Count", Float) = 5
        _Chance ("Band Chance", Range(0, 1)) = 0.45
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;

            float _WaitTime;
            float _PulseDuration;
            float _SecondPulseGap;
            float _DoublePulseChance;

            float _Strength;
            float _BandCount;
            float _Chance;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            float Random(float2 value)
            {
                return frac(sin(dot(value, float2(12.9898, 78.233))) * 43758.5453);
            }

            float Pulse(float time, float start, float duration)
            {
                float afterStart = step(start, time);
                float beforeEnd = 1.0 - step(start + duration, time);
                return afterStart * beforeEnd;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // 한 사이클:
                // 3초 대기 + 1번째 글리치 + 짧은 간격 + 2번째 글리치 자리
                float cycleLength = _WaitTime + _PulseDuration * 2.0 + _SecondPulseGap;

                float cycleIndex = floor(_Time.y / cycleLength);
                float cycleTime = fmod(_Time.y, cycleLength);

                // 첫 번째 글리치
                float firstPulse = Pulse(cycleTime, _WaitTime, _PulseDuration);

                // 이번 사이클에 두 번 깨질지 랜덤 결정
                float doubleRandom = Random(float2(cycleIndex, 91.37));
                float useSecondPulse = step(1.0 - _DoublePulseChance, doubleRandom);

                // 두 번째 글리치
                float secondStart = _WaitTime + _PulseDuration + _SecondPulseGap;
                float secondPulse = Pulse(cycleTime, secondStart, _PulseDuration) * useSecondPulse;

                // 현재 글리치 켜짐 여부
                float glitchOn = saturate(firstPulse + secondPulse);

                // 글리치가 꺼져 있으면 strength는 0
                float currentStrength = _Strength * glitchOn;

                // 가로로 긴 큰 직사각형 조각 만들기
                float band = floor(uv.y * _BandCount);

                // 글리치마다 깨지는 위치가 바뀌게 seed 구성
                float burstSeed = cycleIndex * 10.0 + secondPulse * 4.73;

                float r1 = Random(float2(band, burstSeed));
                float r2 = Random(float2(band + 17.17, burstSeed + 6.31));

                // 일부 가로 조각만 밀기
                float bandMask = step(1.0 - _Chance, r1);

                // 왼쪽 또는 오른쪽으로 확 밀림
                float direction = r2 > 0.5 ? 1.0 : -1.0;
                float offsetX = direction * currentStrength * bandMask;

                uv.x += offsetX;

                fixed4 col = tex2D(_MainTex, uv) * i.color;

                return col;
            }
            ENDCG
        }
    }
}