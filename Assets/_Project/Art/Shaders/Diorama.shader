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
        _EvenLight ("Even Light (painted style, for faces)", Range(0, 1)) = 0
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
            half _EvenLight;
        CBUFFER_END

        // The walkable town's border fog (28 Nov 2026, Iteration 51): past a line round the town, surfaces fade into the
        // haze colour wherever the camera is, so the world ends in fog instead of an edge. Two globals, set by
        // TownBorderFog (MainMenu scene) while the town screen is open; zero everywhere else (strength 0 = off), so the
        // levels and the main menu's own shots are unchanged. Kept outside UnityPerMaterial (SRP Batcher safe).
        float4 _TownFogBox;      // x: the town's centre along the street (world x); y: half the clear length (m);
                                 // z: the clear area's near edge (world z; the camera side); w: unused
        float4 _TownFogParams;   // x: metres over which the fog thickens; y: strength (0 = off)

        // D111 (18 Dec 2026, Antigravity): Illustrated Comic / Sketchbook Ink 3D environment globals
        // (set by DioramaRig from DioramaConfig; outside UnityPerMaterial so SRP Batcher stays intact,
        // and defaulting to 0 falls back cleanly to the original D66 look).
        half4 _DioWarmSun;       // rgb: warm sunlit tint, a: warmSunStrength
        half4 _DioCoolShadow;    // rgb: cool comic shadow tint, a: coolShadowStrength
        float4 _DioCloudParams;  // x: cloudStrength (0 indoors), y: cloudScale, z: cloudSpeed, w: groundBounceAO
        float4 _DioStyleParams;  // x: paperTooth, y: coloredInk, z: outlineBoost, w: stylisedOn (1 = on)
        float4 _DioComicParams;  // x: hatchStrength, y: hatchSpacingPx, z: halftoneMix (0=hatch, 1=dots), w: shadowCrispness
        float _DioGroundY;       // active diorama's ground plane Y (for subtle vertical height gradient)

        // D113 (22 Dec 2026): the Painted Cartoon style, a second look beside Comic Ink. _DioStyleParams.w is 2 while it
        // is on, and only then are these read, so Comic Ink (1) and the original D66 look (0) are unchanged.
        half4 _DioPaintSun;      // rgb: sunlight colour times its brightness (x albedo)
        half4 _DioPaintShadow;   // rgb: the one shadow colour (x albedo), a: how strong it is
        float4 _DioPaintParams;  // x: brush patches, y: patch size (m), z: shadow edge wobble (m), w: drifting shade (0 indoors)

        half BorderFog(float3 positionWS)
        {
            if (_TownFogParams.y <= 0.0) return 0.0;
            float outside = max(abs(positionWS.x - _TownFogBox.x) - _TownFogBox.y, positionWS.z - _TownFogBox.z);
            return saturate(outside / max(0.5, _TownFogParams.x)) * _TownFogParams.y;
        }

        // Trig-free hash & rotated value noise (zero periodic stripes on flat surfaces).
        float Hash12(float2 p)
        {
            float3 p3 = frac(float3(p.xyx) * 0.1031);
            p3 += dot(p3, p3.yzx + 33.33);
            return frac((p3.x + p3.y) * p3.z);
        }

        float ValueNoise2D(float2 p)
        {
            float2 i = floor(p);
            float2 f = frac(p);
            float2 u = f * f * (3.0 - 2.0 * f);
            float a = Hash12(i);
            float b = Hash12(i + float2(1.0, 0.0));
            float c = Hash12(i + float2(0.0, 1.0));
            float d = Hash12(i + float2(1.0, 1.0));
            return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
        }

        float Fbm2D(float2 p)
        {
            float v = ValueNoise2D(p) * 0.64;
            float2 q = float2(0.8 * p.x - 0.6 * p.y, 0.6 * p.x + 0.8 * p.y) * 2.07 + float2(13.7, 29.3);
            v += ValueNoise2D(q) * 0.36;
            return v;
        }

        half CloudShadow(float3 positionWS)
        {
            if (_DioCloudParams.x <= 0.001) return 1.0;
            float2 p = positionWS.xz * _DioCloudParams.y
                + float2(_Time.y * _DioCloudParams.z, _Time.y * _DioCloudParams.z * 0.38);
            float cloud = smoothstep(0.45, 0.72, Fbm2D(p));
            return lerp(1.0, 1.0 - _DioCloudParams.x, cloud);
        }

        // Resolution-independent screen-space single-direction sketchbook ink hatching & optional halftone dots.
        // Kept single-direction so shaded walls/ceilings never turn into a diamond waffle grid.
        half ComicShadowPattern(float2 screenPos, half shadowMask)
        {
            if (_DioComicParams.x <= 0.001 || shadowMask <= 0.08) return 0.0;
            float2 sp = screenPos * (1080.0 / max(1.0, _ScreenParams.y));
            float spacing = max(4.5, _DioComicParams.y);
            float wobble = (ValueNoise2D(sp * 0.025) - 0.5) * 1.4;

            float2 rot = float2(0.743 * sp.x - 0.669 * sp.y, 0.669 * sp.x + 0.743 * sp.y);
            float u = (rot.x + wobble) / spacing;
            float dist = abs(frac(u) - 0.5);
            float aa = max(fwidth(u), 0.045);
            float thick = lerp(0.045, 0.10, saturate(shadowMask));
            float mask = smoothstep(0.32, 0.68, shadowMask);
            float inkHatch = (1.0 - smoothstep(thick - aa, thick + aa, dist)) * mask;

            float halftone = 0.0;
            if (_DioComicParams.z > 0.001)
            {
                float2 dotCell = frac(rot / (spacing * 1.1)) - 0.5;
                float dotDist = length(dotCell);
                float dotRad = lerp(0.15, 0.38, saturate(shadowMask));
                float dotAA = max(fwidth(dotDist), 0.04);
                halftone = (1.0 - smoothstep(dotRad - dotAA, dotRad + dotAA, dotDist)) * mask;
            }

            return (half)lerp(inkHatch, halftone, saturate(_DioComicParams.z)) * (half)_DioComicParams.x;
        }

        // Whisper-light screen-anchored sketchbook paper tooth (trig-free, never stripes or blotches).
        half PaperTooth(float2 screenPos)
        {
            if (_DioStyleParams.x <= 0.0005) return 0.0;
            float2 sp = screenPos * (1080.0 / max(1.0, _ScreenParams.y));
            float n = ValueNoise2D(sp * 0.42) * 0.65 + ValueNoise2D(sp * 0.95 + float2(11.3, 5.7)) * 0.35;
            return (half)((n - 0.5) * 2.0 * _DioStyleParams.x);
        }

        // D113: brush patches on the surface itself (world space, on the plane the surface faces most), in a few flat
        // steps like gouache. About -1..1.
        half BrushPatches(float3 positionWS, half3 normalWS)
        {
            half3 n = abs(normalWS);
            float2 p = n.y > 0.6 ? positionWS.xz : (n.x > n.z ? positionWS.zy : positionWS.xy);
            p /= max(0.05, _DioPaintParams.y);
            float broad = Fbm2D(p);
            float dabs = ValueNoise2D(p * float2(5.3, 3.1) + broad * 2.0);
            float patches = smoothstep(0.40, 0.46, broad) + smoothstep(0.58, 0.64, broad) - 1.0;
            return (half)(patches * 0.6 + (smoothstep(0.62, 0.70, dabs) - smoothstep(0.38, 0.30, dabs)) * 0.4);
        }

        // D113: the sun's cast shadow with a clean, slightly hand-drawn edge: the lookup wobbles a few centimetres and is
        // averaged over five taps, then cut to a crisp edge (the shadow map alone is hard and jagged). 1 = in the sun.
        half PaintedShadow(float3 positionWS)
        {
            float3 q = positionWS;
            float2 w = float2(ValueNoise2D(positionWS.xz * 2.3 + positionWS.y), ValueNoise2D(positionWS.zx * 2.3 + 17.0)) - 0.5;
            q.xz += w * 2.0 * _DioPaintParams.z;
            float4 c = TransformWorldToShadowCoord(q);
            // The size comes from the map itself: URP only fills _MainLightShadowmapSize when soft shadows are on, and
            // this project draws hard ones (it read 1 x 1 in Play, which threw the taps off the map: no shadows at all).
            float2 t = 0.0;
            #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                float2 mapSize;
                _MainLightShadowmapTexture.GetDimensions(mapSize.x, mapSize.y);
                t = 1.25 / max(1.0, mapSize);
            #endif
            half s = MainLightRealtimeShadow(c);
            s += MainLightRealtimeShadow(float4(c.xy + float2(t.x, t.y), c.zw));
            s += MainLightRealtimeShadow(float4(c.xy + float2(-t.x, t.y), c.zw));
            s += MainLightRealtimeShadow(float4(c.xy + float2(t.x, -t.y), c.zw));
            s += MainLightRealtimeShadow(float4(c.xy - float2(t.x, t.y), c.zw));
            return smoothstep(0.38, 0.62, s * 0.2);
        }

        // D113: large leafy patches of shade drifting over the ground, in the same colour as every other shadow. 1 = sun.
        half DriftingShade(float3 positionWS)
        {
            if (_DioPaintParams.w <= 0.001) return 1.0;
            float2 p = positionWS.xz * _DioCloudParams.y * 3.2 + _Time.y * _DioCloudParams.z * float2(1.0, 0.38);
            float n = Fbm2D(p) * 0.72 + ValueNoise2D(p * 5.0) * 0.18 + ValueNoise2D(p * 11.0) * 0.10;
            return 1.0 - smoothstep(0.62, 0.64, n) * _DioPaintParams.w;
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
                float camDist = length(input.positionWS - GetCameraPositionWS());
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half nDotL = dot(normalWS, sun.direction);
                bool stylised = _DioStyleParams.w > 0.5;

                // D113 Painted Cartoon: two tones only. Cast shadows, faces turned from the sun and drifting shade share
                // one mask and one blue-violet colour, so overlapping shadows never double up; brush patches vary the paint.
                if (_DioStyleParams.w > 1.5)
                {
                    half facing = smoothstep(-0.02, 0.06, nDotL);
                    half inSun = min(min(facing, PaintedShadow(input.positionWS)), DriftingShade(input.positionWS));
                    // D129: a talking face stays readable, without the hard edge of a shadow across it (0 everywhere else)
                    inSun = lerp(inSun, 1.0, _EvenLight);
                    half brush = BrushPatches(input.positionWS, normalWS) * _DioPaintParams.x;
                    // greens (lawns, trees) take stronger patches, leaning yellow in the light ones
                    half leafy = saturate((albedo.g - max(albedo.r, albedo.b)) * 6.0);
                    half3 paint = albedo * (1.0 + brush * (1.0 + leafy));
                    paint.r *= 1.0 + brush * leafy * 0.8;

                    // a sunlit wall at a grazing angle is a little darker than the ground
                    half3 sunTone = _DioPaintSun.rgb * lerp(0.86, 1.0, max(smoothstep(0.28, 0.34, nDotL), _EvenLight));
                    half3 shadeTone = lerp(half3(1, 1, 1), _DioPaintShadow.rgb, _DioPaintShadow.a)
                        * lerp(0.86, 1.0, saturate(normalWS.y * 0.5 + 0.5));
                    half3 painted = paint * lerp(shadeTone, sunTone, inSun);

                    half paintEdge = 1.0 - saturate(dot(normalWS, viewWS));
                    painted += _RimColor.rgb * paint * step(1.0 - _RimWidth, paintEdge) * _RimStrength * inSun;
                    painted += albedo * half3(1.0, 0.94, 0.82) * (_Emission * 0.82);

                    half paintHaze = saturate((camDist - _HazeStart) / max(1.0, _HazeEnd - _HazeStart)) * _HazeStrength;
                    paintHaze = max(paintHaze, BorderFog(input.positionWS));
                    painted = lerp(painted, _HazeColor.rgb, paintHaze);
                    return half4(painted, _Clear > 0.5 ? input.color.a * _BaseColor.a : 1.0);
                }

                // D111 Illustrated Comic / Sketchbook Ink:
                // 1) Crisp graphic cast shadow with one unified edge (no double/overlapping cutout shadow).
                half rawAtten = sun.shadowAttenuation;
                half crispHalfWidth = lerp(0.28, 0.08, saturate((half)_DioComicParams.w));
                half crispCast = stylised
                    ? smoothstep(0.48 - crispHalfWidth, 0.48 + crispHalfWidth, rawAtten)
                    : rawAtten;
                half shadow = lerp(1.0, crispCast, _ShadowStrength);

                // 2) Crisp cel lighting bands.
                half celSoft = stylised ? 0.018 : _CelSoftness;
                half midStep = smoothstep(_ShadeThreshold - celSoft, _ShadeThreshold + celSoft, nDotL) * shadow;
                half lit = smoothstep(_LitThreshold - celSoft, _LitThreshold + celSoft, nDotL) * shadow;

                // 3) Warm sunlit highlight vs cool indigo-violet cel shadows (single shadow mask, no double step).
                half3 litTone = lerp(half3(1, 1, 1), _DioWarmSun.rgb, _DioWarmSun.a);
                half3 coolShade = lerp(_ShadeColor.rgb, _ShadeColor.rgb * _DioCoolShadow.rgb, _DioCoolShadow.a);
                half castMask = stylised ? saturate((1.0 - crispCast) * _ShadowStrength) : 0.0;
                half3 tone = lerp(coolShade, _MidColor.rgb, midStep);
                tone = lerp(tone, litTone, lit);

                // Subtle drifting outdoor cloud wash (gentle brightness only; never clutters sunlit road with ink).
                half cloud = CloudShadow(input.positionWS);

                // Grounded underside shading, sky bounce, and subtle vertical height gradient (bases grounded, roofs lifted).
                half upFactor = saturate(normalWS.y * 0.5 + 0.5);
                half ao = lerp(1.0 - _DioCloudParams.w, 1.0 + _DioCloudParams.w * 0.14, upFactor);
                half heightGrad = stylised ? lerp(0.91, 1.06, saturate((input.positionWS.y - _DioGroundY) / 7.5)) : 1.0;

                half3 colour = albedo * tone * (0.7 + 0.3 * sun.color) * ao * heightGrad * cloud;
                colour += albedo * SampleSH(normalWS) * (_AmbientStrength * (stylised ? 0.85 : 1.0));

                // 4) Single-direction ink hatching inside cast shadows & deep core shadows only (keeps mid-tone walls clean).
                half haze = saturate((camDist - _HazeStart) / max(1.0, _HazeEnd - _HazeStart)) * _HazeStrength;
                haze = max(haze, BorderFog(input.positionWS));
                if (stylised)
                {
                    half coreShade = 1.0 - smoothstep(_ShadeThreshold - celSoft, _ShadeThreshold + celSoft, nDotL);
                    half shadowMask = max(castMask, coreShade * 0.72);
                    half inkPattern = ComicShadowPattern(input.positionCS.xy, shadowMask) * (1.0 - haze * 0.85);
                    half3 hatchInk = lerp(half3(0.08, 0.07, 0.14), albedo * 0.18, 0.35);
                    colour = lerp(colour, hatchInk, saturate(inkPattern));
                }

                // Whisper-light sketchbook paper tooth (completely clean, no blotches or stripes).
                half tooth = stylised ? PaperTooth(input.positionCS.xy) : 0.0;
                colour *= (1.0 + tooth);

                // 5) Crisp comic silhouette rim highlight on sunlit edges.
                half edge = 1.0 - saturate(dot(normalWS, viewWS));
                half rimMask = stylised
                    ? smoothstep(1.0 - _RimWidth - 0.025, 1.0 - _RimWidth + 0.015, edge) * step(0.15, nDotL)
                    : step(1.0 - _RimWidth, edge);
                half rimBoost = stylised ? 1.55 : 1.0;
                colour += _RimColor.rgb * rimMask * _RimStrength * rimBoost * lit;

                // Lamps and lit windows glow; warmed gently in comic mode so shopfronts don't glare pure white.
                half3 glowTint = stylised ? half3(1.0, 0.94, 0.82) : half3(1.0, 1.0, 1.0);
                half glowScale = stylised ? 0.82 : 1.0;
                colour += albedo * glowTint * (_Emission * glowScale);

                // Atmospheric haze with distance.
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
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 inkColor    : TEXCOORD1;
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
                if (width > 0.0 && _DioStyleParams.w > 0.5)
                {
                    // Bold graphic comic ink contour weight (matches cardboard UI's hand-inked borders).
                    width *= max(1.0, _DioStyleParams.z);
                }
                positionCS.xy += direction * (width * 2.0 / _ScreenParams.xy) * positionCS.w;
                // No ink at all at width 0 (glow, sky, grass): the vertex goes outside the view, so the hull isn't drawn
                // (on two-sided grass blades it would otherwise sit exactly on the blade and flicker).
                if (width <= 0.0) positionCS = float4(2.0, 2.0, 0.5, 1.0);
                o.positionCS = positionCS;
                o.positionWS = positionWS;
                // D111 Illustrated Comic Ink: rich dark espresso-sepia outline tinted subtly to each object's colour.
                // (D121) The picture counts too, or a painted model gets the pale ink of its white vertices.
                half3 surfAlbedo = SRGBToLinear(input.color.rgb) * _BaseColor.rgb
                    * SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, input.uv * _BaseMap_ST.xy + _BaseMap_ST.zw, 2).rgb;
                half3 comicInk = lerp(half3(0.08, 0.06, 0.08), surfAlbedo * 0.20, _DioStyleParams.y);
                o.inkColor = _DioStyleParams.w > 0.5 ? comicInk : _OutlineColor.rgb;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // The ink fades into the haze with distance, like the surfaces.
                float distance = length(input.positionWS - GetCameraPositionWS());
                half haze = saturate((distance - _HazeStart) / max(1.0, _HazeEnd - _HazeStart)) * _HazeStrength;
                haze = max(haze, BorderFog(input.positionWS));
                return half4(lerp(input.inkColor, _HazeColor.rgb, haze), 1.0);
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
