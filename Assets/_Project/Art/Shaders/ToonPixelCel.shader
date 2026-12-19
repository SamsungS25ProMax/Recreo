// Recreo Pixel Cel (D61, 4 Nov 2026): a refined Cel + Ink made for the intentional low-resolution look.
// - Three tones: lit (the model's colour), mid (× _MidColor) and shade (× _ShadeColor), split at _LitThreshold and
//   _ShadeThreshold with soft edges _CelSoftness wide. Ambient light keeps the shaded side from going flat.
// - Palette: the final colour is posterized to _PaletteLevels steps per channel, like a limited pixel-art palette.
// - Rim: a crisp band of _RimColor along the edges the camera sees side-on; a crisp highlight on shiny materials.
// - Ink: an inverted-hull outline _OutlineWidth pixels of the picture wide (see ToonCelInk), off on see-through
//   materials (ModelStage switches the pass off for them).
// The low resolution itself is made where the picture is shown (Recreo/UI/ItemOutline and Recreo/UI/PixelSample read
// the global _RecreoPixelSize), so this shader draws at full resolution. URP Lit property names, so ModelStage can copy
// a model's own material into it.
Shader "Recreo/3D/Pixel Cel"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Colour", Color) = (1,1,1,1)
        _Metallic ("Metallic", Range(0, 1)) = 0
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
        _MidColor ("Mid Colour (× base)", Color) = (0.86, 0.86, 0.94, 1)
        _ShadeColor ("Shade Colour (× base)", Color) = (0.58, 0.6, 0.78, 1)
        _LitThreshold ("Lit Threshold", Range(-1, 1)) = 0.45
        _ShadeThreshold ("Shade Threshold", Range(-1, 1)) = 0.0
        _CelSoftness ("Cel Softness", Range(0.001, 0.5)) = 0.02
        _PaletteLevels ("Palette Levels per channel (0 = off)", Range(0, 16)) = 7
        _RimColor ("Rim Colour", Color) = (1, 0.97, 0.9, 1)
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.35
        _RimWidth ("Rim Width", Range(0.02, 0.6)) = 0.18
        _Highlight ("Highlight", Range(0, 1)) = 0.4
        _OutlineWidth ("Ink Width (pixels)", Range(0, 16)) = 5
        _InkDepthPush ("Ink Depth Push (x ink width)", Range(0, 6)) = 2
        _OutlineColor ("Ink Colour", Color) = (0.1, 0.08, 0.11, 1)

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
            half _Metallic;
            half _Smoothness;
            half4 _MidColor;
            half4 _ShadeColor;
            half _LitThreshold;
            half _ShadeThreshold;
            half _CelSoftness;
            half _PaletteLevels;
            half4 _RimColor;
            half _RimStrength;
            half _RimWidth;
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
            Name "PixelCelForward"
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

            half Step(half threshold, half nDotL)
            {
                return smoothstep(threshold - _CelSoftness, threshold + _CelSoftness, nDotL);
            }

            // Three tones: shade, mid, lit.
            half3 Tone(half nDotL)
            {
                half3 tone = lerp(_ShadeColor.rgb, _MidColor.rgb, Step(_ShadeThreshold, nDotL));
                return lerp(tone, half3(1, 1, 1), Step(_LitThreshold, nDotL));
            }

            half Cel(half nDotL) { return Step(_LitThreshold, nDotL); }

            half3 Posterize(half3 c)
            {
                if (_PaletteLevels < 1.0) return c;
                return floor(saturate(c) * _PaletteLevels + 0.5) / _PaletteLevels;
            }

            half4 frag(Varyings input, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                if (_AlphaClip > 0.5) clip(albedo.a - _Cutoff);

                half3 normalWS = normalize(input.normalWS) * IS_FRONT_VFACE(facing, 1.0, -1.0);
                half3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = GetMainLight();
                half3 tone = Tone(dot(normalWS, mainLight.direction));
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
                half edge = 1.0 - saturate(dot(normalWS, viewWS));
                half3 halfDir = normalize(mainLight.direction + viewWS);
                half nDotH = saturate(dot(normalWS, halfDir));
                half3 normalVS = normalize(mul((float3x3)UNITY_MATRIX_V, normalWS));

                if (!transparent)
                {
                    if (_Metallic > 0.01)
                    {
                        half nDotL = dot(normalWS, mainLight.direction);
                        half3 darkSteel = albedo.rgb * half3(0.32, 0.38, 0.52);
                        half3 midMetal = albedo.rgb * half3(0.88, 0.92, 0.98);
                        half3 litMetal = albedo.rgb * half3(1.16, 1.20, 1.25);
                        half3 mTone = lerp(darkSteel, midMetal, Step(0.05, nDotL));
                        mTone = lerp(mTone, litMetal, Step(0.52, nDotL));

                        half3 gleamTint = lerp(half3(0.96, 0.99, 1.0), albedo.rgb * 1.45, 0.38);
                        half slash = normalVS.x * 0.78 + normalVS.y * 0.62;
                        half chromeBar1 = smoothstep(0.18, 0.23, slash) * (1.0 - smoothstep(0.42, 0.48, slash));
                        half chromeBar2 = smoothstep(-0.42, -0.37, slash) * (1.0 - smoothstep(-0.26, -0.21, slash)) * 0.55;
                        half specBand = smoothstep(0.46, 0.56, pow(max(nDotH, 1e-4), lerp(6.0, 16.0, _Smoothness)));
                        half chrome = saturate(max(specBand, chromeBar1 * 0.85) + chromeBar2);
                        half3 metalCol = mTone + gleamTint * (chrome * 0.76);
                        metalCol += lerp(_RimColor.rgb, half3(0.94, 0.98, 1.0), 0.5) * step(0.66, edge) * 0.48;
                        colour = lerp(colour, metalCol, _Metallic);
                    }
                    else
                    {
                        half spot = pow(max(nDotH, 1e-4), exp2(10.0 * _Smoothness + 1.0));
                        colour += smoothstep(0.45, 0.55, spot) * _Highlight * _Smoothness;
                        colour += _RimColor.rgb * step(1.0 - _RimWidth, edge) * _RimStrength;
                    }

                    // The studio reflection on shiny materials (Studio lighting).
                    if (_RecreoReflection > 0.0)
                    {
                        half3 reflected = GlossyEnvironmentReflection(reflect(-viewWS, normalWS), 1.0 - _Smoothness, 1.0);
                        colour += reflected * _RecreoReflection * _Smoothness * _Smoothness * lerp(0.5, 0.85, _Metallic);
                    }
                }
                else if (_Smoothness > 0.88)
                {
                    half wall = smoothstep(0.32, 0.70, edge);
                    alpha = saturate(albedo.a + wall * 0.50);
                    half innerRim = smoothstep(0.46, 0.65, edge) * (1.0 - smoothstep(0.70, 0.79, edge));
                    colour = lerp(colour, lerp(albedo.rgb * 1.45, half3(0.88, 1.0, 0.96), 0.50), innerRim * 0.86);

                    half inkRim = smoothstep(0.72, 0.82, edge);
                    half3 glassInk = lerp(_OutlineColor.rgb, albedo.rgb * 0.16, 0.28);
                    colour = lerp(colour, glassInk, inkRim);
                    alpha = lerp(alpha, 0.98, inkRim);

                    half gSlash1 = smoothstep(-0.56, -0.50, normalVS.x) * (1.0 - smoothstep(-0.28, -0.22, normalVS.x))
                                 * smoothstep(-0.15, 0.05, normalVS.y) * (1.0 - smoothstep(0.68, 0.82, normalVS.y));
                    half gSlash2 = smoothstep(-0.16, -0.12, normalVS.x) * (1.0 - smoothstep(-0.04, 0.00, normalVS.x))
                                 * smoothstep(0.00, 0.14, normalVS.y) * (1.0 - smoothstep(0.58, 0.72, normalVS.y)) * 0.85;
                    half gSpec1 = smoothstep(0.48, 0.58, pow(max(nDotH, 1e-4), 18.0)) * 0.85;
                    half gleam = saturate(max(gSlash1, gSpec1) + gSlash2) * (1.0 - inkRim * 0.85);

                    if (_SrcBlend > 0.5 && _SrcBlend < 1.5) colour *= alpha;
                    colour += half3(0.98, 1.0, 0.99) * gleam * 0.95;
                    alpha = max(alpha, gleam * 0.95);
                }
                else
                {
                    half pEdge = smoothstep(0.78, 0.90, edge);
                    half3 plasticEdge = lerp(albedo.rgb * 0.52, half3(0.26, 0.34, 0.44), 0.55);
                    colour = lerp(colour, plasticEdge, pEdge * 0.65);
                    alpha = lerp(alpha, 0.82, pEdge * 0.75);

                    half pSpec = smoothstep(0.42, 0.60, pow(max(nDotH, 1e-4), 10.0)) * 0.16;
                    if (_SrcBlend > 0.5 && _SrcBlend < 1.5) colour *= alpha;
                    colour += half3(0.92, 0.96, 1.0) * pSpec * alpha;
                }

                // A bin label marks its pixels with alpha 250/255 (an opaque surface only), so the bins' pixel look
                // (PixelSample) draws them smoothly: its text stays readable (fix of 3 Dec 2026, D88).
                if (_RecreoCrisp > 0.5 && !transparent) alpha = 250.0 / 255.0;
                return half4(Posterize(colour), alpha);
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
