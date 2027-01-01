Shader "Rivercraft/Ground"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert fullforwardshadows
        struct Input { float3 worldPos; };
        void surf (Input IN, inout SurfaceOutput o)
        {
            float n = frac(sin(dot(floor(IN.worldPos.xz * 2), float2(12.9898, 78.233))) * 43758.5453);
            float3 mud = float3(0.36, 0.29, 0.2);
            float3 stone = float3(0.5, 0.47, 0.42);
            float3 grass = float3(0.32, 0.45, 0.2);
            float3 c = lerp(mud, stone, smoothstep(-0.4, 0.3, IN.worldPos.y));
            c = lerp(c, grass, smoothstep(0.7, 1.3, IN.worldPos.y));
            o.Albedo = c * (0.85 + 0.3 * n);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
