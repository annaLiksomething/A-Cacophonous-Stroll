Shader "Custom/HeightToNormal"
{
    Properties
    {
        _MainTex ("Height Map", 2D) = "black" {}
        _Strength ("Normal Strength", Float) = 8.0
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
            float _Strength;

            float4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float2 texel = _MainTex_TexelSize.xy;

                float l = tex2D(_MainTex, uv - float2(texel.x, 0)).r;
                float r = tex2D(_MainTex, uv + float2(texel.x, 0)).r;
                float d = tex2D(_MainTex, uv - float2(0, texel.y)).r;
                float u = tex2D(_MainTex, uv + float2(0, texel.y)).r;

                float dx = (l - r) * _Strength;
                float dy = (d - u) * _Strength;

                float3 n = normalize(float3(dx, dy, 1.0));
                return float4(n * 0.5 + 0.5, 1.0);
            }
            ENDCG
        }
    }
}