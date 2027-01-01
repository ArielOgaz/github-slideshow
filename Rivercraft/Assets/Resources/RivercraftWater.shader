Shader "Rivercraft/Water"
{
    Properties { _Color ("Color", Color) = (0.3,0.25,0.12,0.9) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Lambert alpha:fade
        fixed4 _Color;
        struct Input { float3 worldPos; };
        void surf (Input IN, inout SurfaceOutput o)
        {
            float2 p = IN.worldPos.xz;
            float w = sin(p.x * 2.1 + sin(p.y * 0.9 - _Time.y * 1.6)) * sin(p.y * 1.7 - _Time.y * 2.4);
            o.Albedo = _Color.rgb + 0.06 * w;
            o.Emission = smoothstep(0.85, 1.0, w) * 0.12;
            o.Alpha = _Color.a;
        }
        ENDCG
    }
}
