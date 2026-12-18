// Toon shading for the 3D items and bins (D58). The model stage swaps each model's URP Lit material for a copy that
// uses this shader, so the property names match URP Lit's (_BaseMap, _BaseColor, _Smoothness, _Surface, the blend
// settings) and the copy keeps the model's own texture, colour and see-through settings.
// - Light: the ambient light, plus each directional light (key, fill and the studio back light) stepped into
//   _RecreoToonBands flat bands with a soft edge (_RecreoBandSoftness), instead of a smooth gradient.
// - Highlight: a crisp spot of light on shiny materials (by _Smoothness), _RecreoHighlight strong.
// - Rim: a band of light along the model's edges, as seen by the camera (_RecreoRim, _RecreoRimWidth, _RecreoRimColor).
// - Reflection: the studio reflection (studio lighting) on shiny materials, _RecreoReflection strong (0 = off).
// The _Recreo… values are global (Shader.SetGlobal… by ModelStage from VisualEffectsConfig, every frame), so the
// Configuration changes them live for every model at once.
// See-through materials (glass, clear plastic) keep their blend settings. With URP's "preserve specular" blend
// (_SrcBlend = One) the colour is multiplied by its alpha here, and the highlight, rim and reflection are added on top,
// as URP Lit does. Opaque models write alpha 1, so the render texture's background stays transparent around them.
Shader "Recreo/3D/Toon"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Colour", Color) = (1,1,1,1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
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

        Pass
        {
            Name "ToonForward"
            Tags { "LightMode"="UniversalForward" }

            Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Smoothness;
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

            // Global, set by ModelStage from VisualEffectsConfig.
            float _RecreoToonBands;
            float _RecreoBandSoftness;
            float _RecreoHighlight;
            float _RecreoRim;
            float _RecreoRimWidth;
            float4 _RecreoRimColor;
            float _RecreoReflection;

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

            // How lit a surface is (0 to 1), stepped into bands with soft edges.
            half Band(half nDotL)
            {
                half bands = max(2.0, _RecreoToonBands);
                half x = saturate(nDotL) * bands;
                half whole = floor(x);
                half soft = max(0.001, _RecreoBandSoftness);
                half step = smoothstep(0.5 - soft, 0.5 + soft, x - whole);
                return saturate((whole + step) / bands);
            }

            half3 Diffuse(Light light, half3 normalWS)
            {
                return light.color * light.distanceAttenuation * Band(dot(normalWS, light.direction));
            }

            half4 frag(Varyings input, FRONT_FACE_TYPE facing : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                if (_AlphaClip > 0.5) clip(albedo.a - _Cutoff);

                // Back faces (seen inside a cup or a box) are lit from their own side.
                half3 normalWS = normalize(input.normalWS) * IS_FRONT_VFACE(facing, 1.0, -1.0);
                half3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = GetMainLight();
                half3 light = SampleSH(normalWS) + Diffuse(mainLight, normalWS);
                #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                for (uint i = 0u; i < count; i++)
                    light += Diffuse(GetAdditionalLight(i, input.positionWS), normalWS);
                #endif

                half3 colour = albedo.rgb * light;

                bool transparent = _Surface > 0.5;
                half alpha = transparent ? albedo.a : 1.0;
                // URP's "preserve specular" see-through blend (One, OneMinusSrcAlpha): premultiply the colour only.
                if (transparent && _SrcBlend > 0.5 && _SrcBlend < 1.5) colour *= alpha;

                half smooth = _Smoothness;
                half soft = max(0.001, _RecreoBandSoftness);

                // A crisp highlight from the key light.
                half3 halfDir = normalize(mainLight.direction + viewWS);
                half spot = pow(saturate(dot(normalWS, halfDir)), exp2(10.0 * smooth + 1.0));
                colour += mainLight.color * smoothstep(0.5 - soft, 0.5 + soft, spot) * _RecreoHighlight * smooth;

                // The rim along the edges.
                half edge = 1.0 - saturate(dot(normalWS, viewWS));
                half rimStart = 1.0 - _RecreoRimWidth;
                colour += _RecreoRimColor.rgb * smoothstep(rimStart, rimStart + 0.08 + soft, edge) * _RecreoRim;

                // The studio reflection, stronger at grazing angles and on smoother materials.
                if (_RecreoReflection > 0.0)
                {
                    half3 reflected = GlossyEnvironmentReflection(reflect(-viewWS, normalWS), 1.0 - smooth, 1.0);
                    colour += reflected * _RecreoReflection * smooth * smooth * lerp(0.3, 1.0, pow(edge, 3.0));
                }

                // A bin label marks its pixels with alpha 250/255 (an opaque surface only), so the bins' pixel look
                // (PixelSample) draws them smoothly: its text stays readable (fix of 3 Dec 2026, D88).
                if (_RecreoCrisp > 0.5 && !transparent) alpha = 250.0 / 255.0;
                return half4(colour, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Lit"
}
