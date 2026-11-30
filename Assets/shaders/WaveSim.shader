Shader "Custom/WaveSim"
{
    Properties
    {
        _MainTex ("Current Height", 2D) = "black" {}
        _PrevTex ("Previous Height", 2D) = "black" {}
        _BrushPos ("Brush UV (xy) Radius (z) Strength (w)", Vector) = (0.5, 0.5, 0.03, 0.0)
        _Damping ("Damping", Float) = 0.985
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            sampler2D _PrevTex;
            float4 _BrushPos;
            float _Damping;

            float4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float2 texel = _MainTex_TexelSize.xy;

                float c = tex2D(_MainTex, uv).r;
                float p = tex2D(_PrevTex, uv).r;

                float l = tex2D(_MainTex, uv - float2(texel.x, 0)).r;
                float r = tex2D(_MainTex, uv + float2(texel.x, 0)).r;
                float u = tex2D(_MainTex, uv + float2(0, texel.y)).r;
                float d = tex2D(_MainTex, uv - float2(0, texel.y)).r;

                // 2D wave propagation
                float nextH = ((l + r + u + d) * 0.5 - p) * _Damping;

                // Invisible ball / brush impulse at blob UV
                float dist = distance(uv, _BrushPos.xy);
                float brush = smoothstep(_BrushPos.z, 0.0, dist) * _BrushPos.w;
                nextH += brush;

                return float4(nextH, nextH, nextH, 1.0);
            }
            ENDCG
        }
    }
}