// Recreo Diorama (D66, 8 Nov 2026): the shader of the 3D backgrounds (dioramas). It shares Pixel Cel's look (three toon
// tones, a crisp rim, a thin ink) so the backgrounds match the items, and adds what a whole scene needs:
// - Colour from the mesh's vertex colours (each object painted in Blender from one palette, BlenderSource/
//   PROMPT_dioramas.md), times _BaseColor. Blender exports them as sRGB; the project is linear, so they are converted.
// - Real-time shadows from the diorama's sun (the main light), softened by _ShadowStrength.
// - Haze: colour fades towards _HazeColor with distance from the camera (_HazeStart to _HazeEnd), which gives depth.
// - Wind (_Wind on): leaves and plants sway, more the higher a vertex is above the object's origin.
// - Glow (_Emission above 0): lamps and lit windows are brighter than white, so the diorama camera's bloom picks them up.
// - Unlit (_Unlit on): for the sky backdrop, which keeps its painted gradient.
// - A picture (_BaseMap, 10 Nov 2026): multiplied into the colour through the mesh's UVs. White by default, so every
//   vertex-coloured material is unchanged; DIO_Photo uses it for a picture in a frame (DioramaRig sets the image and
//   its crop from DioramaConfig).
// - See-through (_Clear on, 28 Nov 2026, the walkable town): the vertex colour's alpha is the opacity (clear plastic cups,
//   tea, the tied tea bag). Off by default, so every existing material is unchanged; DIO_Clear turns it on together with
//   alpha blending, no depth writing and the Transparent queue (set on the material, see _SrcBlend/_DstBlend/_ZWrite).
// - Border fog (28 Nov 2026, the walkable town): past a line round the town everything fades into the haze colour
//   (BorderFog below; off unless the town screen's TownBorderFog turns it on).
// - A normal map (_BumpMap with _NORMALMAP on, 3 Dec 2026, the tutorial's sky island): the Poly Haven pictures' bumps
//   catch the light (stone joints, bark, leaf veins). Off by default, so every existing material is unchanged.
// - Both sides (_Cull = Off, 3 Dec 2026): for thin leaves, flowers and grass blades modelled as single sheets; the back
//   of a sheet is lit as its front turned round. Back (one side) by default. The depth and shadow passes cull the same
//   way, so the renderer's depth priming keeps both sides.
// It is separate from the item shaders, so its haze and wind never touch the items and bins. Every value is on the
// saved materials in Art/Materials/Dioramas/ (Edit Mode shows the real look).
Shader "Recreo/3D/Diorama"
{
    Properties
    {
        [MainColor] _BaseColor ("Tint (× vertex colour)", Color) = (1,1,1,1)
        [MainTexture] _BaseMap ("Picture (× colour; white = none)", 2D) = "white" {}
        _MidColor ("Mid Colour (× base)", Color) = (0.88, 0.88, 0.95, 1)
        _ShadeColor ("Shade Colour (× base)", Color) = (0.62, 0.64, 0.8, 1)
        _LitThreshold ("Lit Threshold", Range(-1, 1)) = 0.35
        _ShadeThreshold ("Shade Threshold", Range(-1, 1)) = -0.1
        _CelSoftness ("Cel Softness", Range(0.001, 0.5)) = 0.04
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.55
        _AmbientStrength ("Sky Light", Range(0, 1)) = 0.35
        _RimColor ("Rim Colour", Color) = (1, 0.96, 0.88, 1)
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.2
        _RimWidth ("Rim Width", Range(0.02, 0.6)) = 0.15
        _OutlineWidth ("Ink Width (pixels)", Range(0, 8)) = 1.2
        _OutlineColor ("Ink Colour", Color) = (0.16, 0.14, 0.18, 1)
        _HazeColor ("Haze Colour", Color) = (0.74, 0.84, 0.93, 1)
        _HazeStart ("Haze Start (m)", Float) = 30
        _HazeEnd ("Haze End (m)", Float) = 110
        _HazeStrength ("Haze Strength", Range(0, 1)) = 0.75
        [Toggle] _Wind ("Wind Sway", Float) = 0
        _WindStrength ("Wind Strength (m)", Range(0, 0.5)) = 0.08
        _WindSpeed ("Wind Speed", Range(0, 5)) = 1.3
        _Emission ("Glow (0 = none)", Range(0, 8)) = 0
        [Toggle] _Unlit ("Unlit (sky)", Float) = 0
        [Toggle] _Clear ("See-through (vertex alpha)", Float) = 0
        [Normal] _BumpMap ("Normal Map (with _NORMALMAP)", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0, 2)) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (Off = both sides)", Float) = 2
        [HideInInspector] _SrcBlend ("Src Blend", Float) = 1
        [HideInInspector] _DstBlend ("Dst Blend", Float) = 0
        [HideInInspector] _ZWrite ("Z Write", Float) = 1
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap);
        SAMPLER(sampler_BumpMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _MidColor;
            half4 _ShadeColor;
            half _LitThreshold;
            half _ShadeThreshold;
            half _CelSoftness;
            half _ShadowStrength;
            half _AmbientStrength;
            half4 _RimColor;
            half _RimStrength;
            half _RimWidth;
            half _OutlineWidth;
            half4 _OutlineColor;
            half4 _HazeColor;
            float _HazeStart;
            float _HazeEnd;
            half _HazeStrength;
            half _Wind;
            half _WindStrength;
            half _WindSpeed;
            half _Emission;
            half _Unlit;
            half _Clear;
            half _BumpScale;
        CBUFFER_END

        // The walkable town's border fog (28 Nov 2026, Iteration 51): past a line round the town, surfaces fade into the
        // haze colour wherever the camera is, so the world ends in fog instead of an edge. Two globals, set by
        // TownBorderFog (MainMenu scene) while the town screen is open; zero everywhere else (strength 0 = off), so the
        // levels and the main menu's own shots are unchanged. Kept outside UnityPerMaterial (SRP Batcher safe).
        float4 _TownFogBox;      // x: the town's centre along the street (world x); y: half the clear length (m);
                                 // z: the clear area's near edge (world z; the camera side); w: unused
        float4 _TownFogParams;   // x: metres over which the fog thickens; y: strength (0 = off)

        half BorderFog(float3 positionWS)
        {
            if (_TownFogParams.y <= 0.0) return 0.0;
            float outside = max(abs(positionWS.x - _TownFogBox.x) - _TownFogBox.y, positionWS.z - _TownFogBox.z);
            return saturate(outside / max(0.5, _TownFogParams.x)) * _TownFogParams.y;
        }

        // The wind: a slow sway of the whole plant plus a quicker flutter, more towards the top.
        float3 Sway(float3 positionOS, float3 positionWS)
        {
            if (_Wind < 0.5) return positionWS;
            float weight = saturate(positionOS.y * 0.35);
            float t = _Time.y * _WindSpeed;
            float phase = positionWS.x * 0.21 + positionWS.z * 0.17;
            float sway = sin(t + phase) * 0.7 + sin(t * 2.3 + phase * 3.1) * 0.3;
            positionWS.x += sway * _WindStrength * weight;
            positionWS.z += cos(t * 0.8 + phase) * _WindStrength * 0.5 * weight;
            return positionWS;
        }
        ENDHLSL

        Pass
        {
            Name "DioramaForward"
            Tags { "LightMode"="UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma shader_feature_local _NORMALMAP

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                half4 color       : TEXCOORD2;
                float2 uv         : TEXCOORD3;
                float4 tangentWS  : TEXCOORD4;
            };

            Varyings vert(Attributes input)
            {
                Varyings o;
                float3 positionWS = Sway(input.positionOS.xyz, TransformObjectToWorld(input.positionOS.xyz));
                o.positionWS = positionWS;
                o.positionCS = TransformWorldToHClip(positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.tangentWS = float4(TransformObjectToWorldDir(input.tangentOS.xyz), input.tangentOS.w * GetOddNegativeScale());
                o.color = input.color;
                o.uv = input.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
                return o;
            }

            half Step(half threshold, half nDotL)
            {
                return smoothstep(threshold - _CelSoftness, threshold + _CelSoftness, nDotL);
            }

            half4 frag(Varyings input, bool frontFace : SV_IsFrontFace) : SV_Target
            {
                // Blender's sRGB vertex colour, made linear (the project renders in linear colour space).
                half3 albedo = SRGBToLinear(input.color.rgb) * _BaseColor.rgb
                    * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb;
                if (_Unlit > 0.5) return half4(albedo, 1.0);

                half3 normalWS = normalize(input.normalWS);
                #if defined(_NORMALMAP)
                    // the picture's bumps (a tangent-space normal map), when the mesh has tangents
                    float3 tangent = input.tangentWS.xyz;
                    if (dot(tangent, tangent) > 1e-6)
                    {
                        tangent = normalize(tangent);
                        float3 bitangent = cross(normalWS, tangent) * input.tangentWS.w;
                        half3 bumpTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
                        normalWS = normalize(TransformTangentToWorld(bumpTS, half3x3(tangent, bitangent, normalWS)));
                    }
                #endif
                // the back of a two-sided sheet (leaves, grass) is lit as its front turned round
                if (!frontFace) normalWS = -normalWS;
                half3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half nDotL = dot(normalWS, sun.direction);
                // A cast shadow darkens like the shaded side, never to black.
                half shadow = lerp(1.0, sun.shadowAttenuation, _ShadowStrength);
                half lit = Step(_LitThreshold, nDotL) * shadow;
                half3 tone = lerp(_ShadeColor.rgb, _MidColor.rgb, Step(_ShadeThreshold, nDotL) * shadow);
                tone = lerp(tone, half3(1, 1, 1), lit);
                half3 colour = albedo * tone * (0.7 + 0.3 * sun.color);
                colour += albedo * SampleSH(normalWS) * _AmbientStrength;

                // A soft rim of light along the edges.
                half edge = 1.0 - saturate(dot(normalWS, viewWS));
                colour += _RimColor.rgb * step(1.0 - _RimWidth, edge) * _RimStrength * lit;

                // Lamps and lit windows glow (bloom picks up values above 1).
                colour += albedo * _Emission;

                // Haze with distance.
                float distance = length(input.positionWS - GetCameraPositionWS());
                half haze = saturate((distance - _HazeStart) / max(1.0, _HazeEnd - _HazeStart)) * _HazeStrength;
                haze = max(haze, BorderFog(input.positionWS));
                colour = lerp(colour, _HazeColor.rgb, haze);
                half alpha = _Clear > 0.5 ? input.color.a * _BaseColor.a : 1.0;
                return half4(colour, alpha);
            }
            ENDHLSL
        }

        Pass
        {
            // A thin ink outline (as Pixel Cel's, thinner), back faces pushed out a fixed number of pixels.
            Name "Ink"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite On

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
                float3 positionWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings o;
                float3 positionWS = Sway(input.positionOS.xyz, TransformObjectToWorld(input.positionOS.xyz));
                float4 positionCS = TransformWorldToHClip(positionWS);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float2 normalCS = mul((float3x3)UNITY_MATRIX_VP, normalWS).xy;
                float len = length(normalCS);
                float2 direction = len > 1e-5 ? normalCS / len : float2(0, 0);
                float width = (_Unlit > 0.5 || _Emission > 0.0) ? 0.0 : _OutlineWidth;
                positionCS.xy += direction * (width * 2.0 / _ScreenParams.xy) * positionCS.w;
                // No ink at all at width 0 (glow, sky, grass): the vertex goes outside the view, so the hull isn't drawn
                // (on two-sided grass blades it would otherwise sit exactly on the blade and flicker).
                if (width <= 0.0) positionCS = float4(2.0, 2.0, 0.5, 1.0);
                o.positionCS = positionCS;
                o.positionWS = positionWS;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // The ink fades into the haze with distance, like the surfaces.
                float distance = length(input.positionWS - GetCameraPositionWS());
                half haze = saturate((distance - _HazeStart) / max(1.0, _HazeEnd - _HazeStart)) * _HazeStrength;
                haze = max(haze, BorderFog(input.positionWS));
                return half4(lerp(_OutlineColor.rgb, _HazeColor.rgb, haze), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            Cull [_Cull]
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            float4 vert(Attributes input) : SV_POSITION
            {
                float3 positionWS = Sway(input.positionOS.xyz, TransformObjectToWorld(input.positionOS.xyz));
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return positionCS;
            }

            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            // Depth only: the renderer draws depth first (depth priming) and then the colour pass only where it matches,
            // so this pass must sway exactly like the colour pass.
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            Cull [_Cull]
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            float4 vert(Attributes input) : SV_POSITION
            {
                return TransformWorldToHClip(Sway(input.positionOS.xyz, TransformObjectToWorld(input.positionOS.xyz)));
            }

            half frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }

    // Any other pass URP asks for (depth normals) comes from URP Lit.
    FallBack "Universal Render Pipeline/Lit"
}
