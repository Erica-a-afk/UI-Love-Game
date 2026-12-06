Shader "LYW/Effects/Green Circuit Power"
{
    Properties
    {
        _WireColor("Wire Color", Color) = (0.015, 0.24, 0.035, 1)
        [HDR] _PulseColor("Power Color (HDR)", Color) = (0.16, 5, 0.08, 1)
        _Speed("Power Speed", Range(0, 10)) = 2
        _Spacing("Power Spacing", Range(0.2, 20)) = 6
        _Length("Power Length", Range(0.02, 3)) = 0.275
        _Glow("Soft Edge Glow", Range(0, 1)) = 0.12
        _PhaseOffset("Timing Offset (Seconds)", Float) = 0
    }

    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    CBUFFER_START(UnityPerMaterial)
        float4 _WireColor, _PulseColor;
        float _Speed, _Spacing, _Length, _Glow, _PhaseOffset;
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
        output.uv = input.uv;
        output.color = input.color;
        return output;
    }
    float4 Frag(Varyings input) : SV_Target
    {
        // Tile UV follows distance from the first point towards the tree.
        float spacing = max(_Spacing, 0.001);
        float behindHead = frac(((_Time.y - _PhaseOffset) * _Speed - input.uv.x) / spacing) * spacing;
        float pulse = 1 - smoothstep(0, min(_Length, spacing * 0.85), behindHead);

        float edge = abs(input.uv.y * 2 - 1);
        float aa = max(fwidth(edge), 0.015);
        float core = 1 - smoothstep(0.32 - aa, 0.32 + aa, edge);
        float halo = pow(saturate(1 - edge), 2) * _Glow;
        float3 light = _WireColor.rgb + _PulseColor.rgb * pulse;
        float alpha = saturate(core + halo) * input.color.a;
        return float4(light * input.color.rgb * alpha, alpha);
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
