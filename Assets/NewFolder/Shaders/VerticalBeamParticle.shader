Shader "TractorVsZombie/Vertical Beam Particle"
{
    Properties
    {
        _MainTex ("Beam Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _GlowTex ("Beam Glow", 2D) = "white" {}
        _GlowColor ("Glow Tint", Color) = (1, 0.45, 0.12, 0.3)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Blend One One
        ZWrite Off
        Cull Off
        ColorMask RGB

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _GlowTex;
            float4 _GlowTex_ST;
            fixed4 _Color;
            fixed4 _GlowColor;

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 glowUV : TEXCOORD1;
            };

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.glowUV = TRANSFORM_TEX(input.uv, _GlowTex);
                output.color = input.color * _Color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                fixed4 core = tex2D(_MainTex, input.uv);
                fixed4 glow = tex2D(_GlowTex, input.glowUV);
                fixed3 coreLight = core.rgb * core.a * input.color.rgb * input.color.a;
                fixed3 glowLight = glow.rgb * glow.a * _GlowColor.rgb * _GlowColor.a;
                return fixed4(coreLight + glowLight, 1);
            }
            ENDCG
        }
    }
}
