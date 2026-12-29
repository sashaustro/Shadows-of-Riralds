Shader "ShadowsOfRiralds/PortalVFX"
{
    Properties
    {
        _MainTex ("Flipbook Atlas (4x4)", 2D) = "white" {}
        [HDR] _Tint ("Tint Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _EmissionIntensity ("Brightness", Range(0.5, 4.0)) = 1.4
        _Columns ("Grid Columns", Float) = 4
        _Rows ("Grid Rows", Float) = 4
        _FPS ("Playback FPS", Range(1.0, 30.0)) = 10.0
        [Toggle] _UseManualProgress ("Use Manual Progress", Float) = 0
        _ManualProgress ("Manual Progress (0..1)", Range(0.0, 1.0)) = 0.0
        _PortalCenter ("Portal Center (Local XY)", Vector) = (0.0, 1.8, 0.0, 0.0)
        _PortalSize ("Portal Size (Local XY)", Vector) = (4.5, 3.6, 0.0, 0.0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "PortalFlipbookForward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 portalUV : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _EmissionIntensity;
                float _Columns;
                float _Rows;
                float _FPS;
                float _UseManualProgress;
                float _ManualProgress;
                float4 _PortalCenter;
                float4 _PortalSize;
            CBUFFER_END

            float2 GetFrameUV(float2 uv, float frameIndex, float cols, float rows)
            {
                float col = fmod(frameIndex, cols);
                float row = floor(frameIndex / cols);
                float flippedRow = (rows - 1.0) - row;
                return float2((col + uv.x) / cols, (flippedRow + uv.y) / rows);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                float2 size = max(_PortalSize.xy, float2(0.01, 0.01));
                OUT.portalUV = saturate((IN.positionOS.xy - _PortalCenter.xy) / size + 0.5);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float cols = max(1.0, _Columns);
                float rows = max(1.0, _Rows);
                float totalFrames = cols * rows;

                float frame0, frame1, blend;
                if (_UseManualProgress > 0.5)
                {
                    float f = saturate(_ManualProgress) * (totalFrames - 1.0);
                    frame0 = floor(f);
                    frame1 = min(frame0 + 1.0, totalFrames - 1.0);
                    blend = frac(f);
                }
                else
                {
                    float f = fmod(_Time.y * _FPS, totalFrames);
                    frame0 = floor(f);
                    frame1 = fmod(frame0 + 1.0, totalFrames);
                    blend = frac(f);
                }

                float2 uv0 = GetFrameUV(IN.portalUV, frame0, cols, rows);
                float2 uv1 = GetFrameUV(IN.portalUV, frame1, cols, rows);

                half4 c0 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv0);
                half4 c1 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv1);
                half4 col = lerp(c0, c1, blend);

                col.rgb *= _Tint.rgb * _EmissionIntensity;
                col.a *= _Tint.a;
                return col;
            }
            ENDHLSL
        }
    }
}
