Shader "Custom/VR_CRT_Screen"
{
    Properties
    {
        _MainTex ("Screen Texture", 2D) = "black" {}
        _Curvature ("Screen Curvature", Range(0.0, 1.0)) = 0.35
        _ScanlineIntensity ("Scanline Intensity", Range(0.0, 1.0)) = 0.35
        _ScanlineCount ("Scanline Count", Float) = 240.0
        _VignetteStrength ("Vignette Strength", Range(0.0, 1.0)) = 0.25
        _Brightness ("Brightness Boost", Range(0.5, 2.0)) = 1.2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Curvature;
            float _ScanlineIntensity;
            float _ScanlineCount;
            float _VignetteStrength;
            float _Brightness;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            float2 CurveUV(float2 uv)
            {
                float2 centered = uv * 2.0 - 1.0;
                float2 offset = centered.yx * _Curvature;
                centered += centered * offset * offset;
                return centered * 0.5 + 0.5;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv = CurveUV(i.uv);

                // Mask curved corners to black bezel
                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                    return fixed4(0, 0, 0, 1);

                fixed3 col = tex2D(_MainTex, uv).rgb;

                // Horizontal scanlines matched to 240p NES height
                float scanline = sin(uv.y * _ScanlineCount * 6.2831853);
                col *= 1.0 - (_ScanlineIntensity * (0.5 - 0.5 * scanline));

                // Corner vignette
                float2 vigUV = uv * (1.0 - uv.yx);
                float vig = vigUV.x * vigUV.y * 15.0;
                col *= pow(saturate(vig), _VignetteStrength);

                return fixed4(col * _Brightness, 1.0);
            }
            ENDCG
        }
    }
}