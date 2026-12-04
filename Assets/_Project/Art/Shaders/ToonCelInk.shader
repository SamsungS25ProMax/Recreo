// Recreo Cel + Ink (D60): a cartoon style for the 3D items and bins, made for this project.
// - Cel shading: two tones. The lit side shows the model's colour, the shaded side the colour × _ShadeColor, split at
//   _CelThreshold with a soft edge _CelSoftness wide. Ambient light keeps the shaded side from going flat.
// - Highlight: a crisp spot on shiny materials (by _Smoothness), _Highlight strong.
// - Ink: an outline drawn by a second pass ("inverted hull": the model drawn again, a little bigger, back faces only,
//   in _OutlineColor). Its width is in pixels of the picture (_OutlineWidth), so small and big items get the same line.
// Uses URP Lit's property names (_BaseMap, _BaseColor, _Smoothness, _Surface, the blend settings), so ModelStage can
// copy a model's own material into it and see-through materials (glass, clear plastic) keep their settings.
// Opaque models write alpha 1, so the render texture stays transparent around them (the timer outline needs that).
Shader "Recreo/3D/Cel Ink"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Colour", Color) = (1,1,1,1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
        _ShadeColor ("Shade Colour (× base)", Color) = (0.62, 0.66, 0.8, 1)
        _CelThreshold ("Cel Threshold", Range(-1, 1)) = 0.2
        _CelSoftness ("Cel Softness", Range(0.001, 0.5)) = 0.03
        _Highlight ("Highlight", Range(0, 1)) = 0.35
        _OutlineWidth ("Ink Width (pixels)", Range(0, 12)) = 4
        _InkDepthPush ("Ink Depth Push (x ink width)", Range(0, 6)) = 2
        _OutlineColor ("Ink Colour", Color) = (0.12, 0.1, 0.12, 1)

        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
        _AlphaClip ("Alpha Clip", Float) = 0
        _Surface ("Surface (0 opaque, 1 transparent)", Float) = 0
        _SrcBlend ("Src Blend", Float) = 1
        _DstBlend ("Dst Blend", Float) = 0
        _SrcBlendAlpha ("Src Blend Alpha", Float) = 1
        _DstBlendAlpha ("Dst Blend Alpha", Float) = 0
        _ZWrite ("ZWrite", Float) = 1
        _Cull ("Cull", Float) = 2
        // Set per renderer by BinView on a bin's label (Crisp Bin Labels): its pixels are marked so the bins' pixel look
        // (PixelSample) draws them smoothly and the label's text stays readable.
        [HideInInspector] _RecreoCrisp ("Crisp in the pixel look", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Smoothness;
            half4 _ShadeColor;
            half _CelThreshold;
            half _CelSoftness;
            half _Highlight;
            half _OutlineWidth;
            half _InkDepthPush;
            half4 _OutlineColor;
            half _Cutoff;
            half _AlphaClip;
            half _Surface;
            half _SrcBlend;
            half _DstBlend;
            half _SrcBlendAlpha;
            half _DstBlendAlpha;
            half _ZWrite;
            half _Cull;
            half _RecreoCrisp;
        CBUFFER_END

        // Global, set by ModelStage (0 with Studio lighting off).
        float _RecreoReflection;
        ENDHLSL

        Pass
        {
            Name "CelForward"
            Tags { "LightMode"="UniversalForward" }

            Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings o;
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = pos.positionCS;
                o.positionWS = pos.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return o;
            }

            // 0 on the shaded side, 1 on the lit side, with a soft step at the threshold.
            half Cel(half nDotL)
            {
                return smoothstep(_CelThreshold - _CelSoftness, _CelThreshold + _CelSoftness, nDotL);
            }

            half4 frag(Varyings input, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                if (_AlphaClip > 0.5) clip(albedo.a - _Cutoff);

                half3 normalWS = normalize(input.normalWS) * IS_FRONT_VFACE(facing, 1.0, -1.0);
                half3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = GetMainLight();
                half lit = Cel(dot(normalWS, mainLight.direction));
                // Two tones: the colour on the lit side, the colour × shade colour on the other, a little ambient.
                half3 tone = lerp(_ShadeColor.rgb, half3(1, 1, 1), lit);
                half3 colour = albedo.rgb * tone * (0.75 + 0.25 * mainLight.color);
                colour += albedo.rgb * SampleSH(normalWS) * 0.25;
                #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                for (uint i = 0u; i < count; i++)
                {
                    Light extra = GetAdditionalLight(i, input.positionWS);
                    colour += albedo.rgb * extra.color * Cel(dot(normalWS, extra.direction)) * 0.15;
                }
                #endif

                bool transparent = _Surface > 0.5;
                half alpha = transparent ? albedo.a : 1.0;
                if (transparent && _SrcBlend > 0.5 && _SrcBlend < 1.5) colour *= alpha;

                // A crisp highlight.
                half3 halfDir = normalize(mainLight.direction + viewWS);
                half spot = pow(saturate(dot(normalWS, halfDir)), exp2(10.0 * _Smoothness + 1.0));
                colour += smoothstep(0.45, 0.55, spot) * _Highlight * _Smoothness;

                // The studio reflection on shiny materials (Studio lighting).
                if (_RecreoReflection > 0.0)
                {
                    half3 reflected = GlossyEnvironmentReflection(reflect(-viewWS, normalWS), 1.0 - _Smoothness, 1.0);
                    colour += reflected * _RecreoReflection * _Smoothness * _Smoothness * 0.5;
                }

                // A bin label marks its pixels with alpha 250/255 (an opaque surface only), so the bins' pixel look
                // (PixelSample) draws them smoothly: its text stays readable (fix of 3 Dec 2026, D88).
                if (_RecreoCrisp > 0.5 && !transparent) alpha = 250.0 / 255.0;
                return half4(colour, alpha);
            }
            ENDHLSL
        }

        Pass
        {
            // The ink: the model again, pushed out along its normals by a fixed number of pixels, back faces only.
            Name "Ink"
            Tags { "LightMode"="SRPDefaultUnlit" }

            Cull Front
            ZWrite On
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            // How many times bigger than normal the picture is drawn (Sharper pictures), set by ModelStage before each of
            // its cameras draws (4 Nov 2026), so the ink is as thick on screen whatever the picture's size. 0 = unset.
            float _RecreoPictureScale;

            Varyings vert(Attributes input)
            {
                Varyings o;
                float4 positionCS = TransformObjectToHClip(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float2 normalCS = mul((float3x3)UNITY_MATRIX_VP, normalWS).xy;
                float len = length(normalCS);
                float2 direction = len > 1e-5 ? normalCS / len : float2(0, 0);
                // _ScreenParams.xy is the size of the picture being drawn, so the width is in its pixels (of a
                // normal-size picture: times the picture scale).
                float2 offsetCS = direction * (_OutlineWidth * max(_RecreoPictureScale, 1.0) * 2.0 / _ScreenParams.xy) * positionCS.w;
                positionCS.xy += offsetCS;
                // The ink is also pushed away from the camera, by _InkDepthPush times its own width (10 Nov 2026). A thin
                // two-sided shell (a paper label, a tray) has an inner side that counts as a back face on the near side
                // of the model, so it is inked too; moved sideways by the ink's width it came out in front of the outer
                // side as a black spike. Pushed back, it stays behind. The outline round the model is not affected.
                float2 offsetVS = offsetCS / float2(UNITY_MATRIX_P[0][0], abs(UNITY_MATRIX_P[1][1]));
                float3 positionVS = TransformWorldToView(TransformObjectToWorld(input.positionOS.xyz));
                positionVS.z -= length(offsetVS) * _InkDepthPush;
                float4 pushedCS = TransformWViewToHClip(positionVS);
                positionCS.z = pushedCS.z / pushedCS.w * positionCS.w;
                o.positionCS = positionCS;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(_OutlineColor.rgb, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Lit"
}
