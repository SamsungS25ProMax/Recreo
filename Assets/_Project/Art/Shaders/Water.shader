// Recreo Water (3 Dec 2026, the tutorial's sky island, D86): semi-realistic water for the pond, its stream and the
// waterfall, after the developer found the first, flat-coloured water "doesn't look nice, it should look semi realistic".
// - Ripples: three layers of moving gradient noise, each turned to its own angle, bend the surface normal (no texture
//   needed); on a stream they travel along the flow (UV v, in metres), on a pond they only drift. (Same day: the first
//   version used square-grid value noise and a coarse slope step, which drew pale rectangles on the pond.)
// - Colour: a shallow-to-deep body colour (the mesh's depth mask), lit by the sun, mixed with a reflection of the
//   golden-hour sky (_SkyHorizon to _SkyZenith) by the Fresnel term, plus a sharp sun glint.
// - Foam: at the banks and round the pond's rim (the mesh's foam mask) and on falling water (its fall mask), broken up
//   by noise and by the streak picture (_FoamMap) scrolling with the flow.
// - See-through: more opaque at grazing angles and in foam; the mesh's alpha fades the waterfall out at its foot.
// - The same distance haze as Recreo/3D/Diorama, so the water melts into the cloud sea like the islands.
// The masks come from Blender (BlenderSource/Dioramas/build_sky_island.py, water()) in the vertex colour:
// red = foam, green = falling water, blue = depth, alpha = opacity. They are written as sRGB, so they are made linear here.
// Everything moves with _Time, so the water flows in Edit Mode too; nothing in C# drives it.
Shader "Recreo/3D/Water"
{
    Properties
    {
        _ShallowColor ("Shallow Colour", Color) = (0.42, 0.74, 0.74, 1)
        _DeepColor ("Deep Colour", Color) = (0.05, 0.27, 0.36, 1)
        _SkyHorizon ("Sky Reflection (horizon)", Color) = (1.0, 0.82, 0.68, 1)
        _SkyZenith ("Sky Reflection (overhead)", Color) = (0.83, 0.66, 0.78, 1)
        _ReflectionStrength ("Reflection Strength", Range(0, 1)) = 0.7
        _FresnelPower ("Fresnel Power", Range(1, 8)) = 4
        _Opacity ("Opacity Looking Down", Range(0, 1)) = 0.82
        _FoamColor ("Foam Colour", Color) = (1, 0.98, 0.95, 1)
        _FoamMap ("Foam Streaks (r)", 2D) = "white" {}
        _EdgeFoam ("Bank Foam", Range(0, 1)) = 0.55
        _FallFoam ("Waterfall Foam", Range(0, 1)) = 0.75
        _FlowSpeed ("Flow Speed (m/s along v)", Range(0, 4)) = 0.9
        _WaveScale ("Ripple Size (m)", Range(0.05, 3)) = 0.45
        _WaveStrength ("Ripple Strength", Range(0, 2)) = 0.55
        _WaveSpeed ("Ripple Drift", Range(0, 2)) = 0.35
        _Specular ("Sun Glint", Range(0, 6)) = 2.2
        _Glossiness ("Glint Sharpness", Range(8, 1024)) = 260
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.45
        _HazeColor ("Haze Colour", Color) = (0.98, 0.82, 0.74, 1)
        _HazeStart ("Haze Start (m)", Float) = 45
        _HazeEnd ("Haze End (m)", Float) = 170
        _HazeStrength ("Haze Strength", Range(0, 1)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }

        Pass
        {
            Name "WaterForward"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5   // whole-number maths in Hash (OpenGL ES 3 / Vulkan on Android, D3D11 on Windows)
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_FoamMap);
            SAMPLER(sampler_FoamMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _FoamMap_ST;
                half4 _ShallowColor;
                half4 _DeepColor;
                half4 _SkyHorizon;
                half4 _SkyZenith;
                half _ReflectionStrength;
                half _FresnelPower;
                half _Opacity;
                half4 _FoamColor;
                half _EdgeFoam;
                half _FallFoam;
                half _FlowSpeed;
                half _WaveScale;
                half _WaveStrength;
                half _WaveSpeed;
                half _Specular;
                half _Glossiness;
                half _ShadowStrength;
                half4 _HazeColor;
                float _HazeStart;
                float _HazeEnd;
                half _HazeStrength;
            CBUFFER_END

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
                float4 tangentWS  : TEXCOORD2;
                half4 masks       : TEXCOORD3;
                float2 uv         : TEXCOORD4;
            };

            Varyings vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.tangentWS = float4(TransformObjectToWorldDir(input.tangentOS.xyz), input.tangentOS.w * GetOddNegativeScale());
                o.masks = half4(SRGBToLinear(input.color.rgb), input.color.a);
                o.uv = input.uv;
                return o;
            }

            // a random 0..1 per grid corner from whole-number maths (PCG-style), so both cells sharing a corner always get
            // exactly the same value; the first, float-based hash differed by rounding and drew thin lines on the pond
            float Hash(float2 cell)
            {
                uint2 q = uint2(int2(cell) + 32768);
                uint h = q.x * 1597334677u ^ q.y * 3812015801u;
                h = h * 747796405u + 2891336453u;
                h = ((h >> ((h >> 28u) + 4u)) ^ h) * 277803737u;
                h = (h >> 22u) ^ h;
                return h * (1.0 / 4294967295.0);
            }

            // value noise (blocky, kept for breaking up the foam)
            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = Hash(i), b = Hash(i + float2(1, 0)), c = Hash(i + float2(0, 1)), d = Hash(i + float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            // gradient (Perlin-style) noise, 0..1: round, smooth bumps with no square grid showing
            float2 Gradient(float2 i)
            {
                float a = Hash(i) * 6.2831853;
                return float2(cos(a), sin(a));
            }

            float GradientNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
                float a = dot(Gradient(i), f);
                float b = dot(Gradient(i + float2(1, 0)), f - float2(1, 0));
                float c = dot(Gradient(i + float2(0, 1)), f - float2(0, 1));
                float d = dot(Gradient(i + float2(1, 1)), f - float2(1, 1));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y) * 0.7 + 0.5;
            }

            // the ripple height: three octaves, each turned and drifting its own way; `flow` carries them downstream
            float Ripples(float2 p, float t, float flow)
            {
                float2 down = float2(0, flow);
                const float2x2 turn1 = float2x2(0.8, -0.6, 0.6, 0.8);
                const float2x2 turn2 = float2x2(0.28, -0.96, 0.96, 0.28);
                return GradientNoise(p + down + t * float2(0.31, 0.17)) * 0.55
                     + GradientNoise(mul(turn1, p + down) * 2.13 - t * float2(0.27, -0.33)) * 0.3
                     + GradientNoise(mul(turn2, p + down) * 4.37 + t * float2(-0.52, 0.41)) * 0.15;
            }

            half4 frag(Varyings input, bool frontFace : SV_IsFrontFace) : SV_Target
            {
                half foamMask = input.masks.r;
                half fallMask = input.masks.g;
                half depth = input.masks.b;
                float t = _Time.y * _WaveSpeed;
                // downstream along v (the pond's material has no flow); falling water runs three times as fast
                float speed = _FlowSpeed * (1.0 + 2.0 * fallMask);
                float flow = -_Time.y * speed / _WaveScale;

                // geometry frame (a missing tangent falls back to one along world x)
                float3 n0 = normalize(input.normalWS);
                if (!frontFace) n0 = -n0;
                float3 tangent = input.tangentWS.xyz;
                if (dot(tangent, tangent) < 1e-6) tangent = float3(1, 0, 0);
                tangent = normalize(tangent - n0 * dot(tangent, n0));
                float3 bitangent = cross(n0, tangent) * (input.tangentWS.w < 0 ? -1.0 : 1.0);

                // ripple normal from the height's slope (finite differences), stronger on the pond than on the fall
                float2 p = input.uv / _WaveScale;
                float e = 0.02;   // small next to the finest octave (period about 0.23), so its slope is measured right
                float h0 = Ripples(p, t, flow);
                float hx = Ripples(p + float2(e, 0), t, flow);
                float hy = Ripples(p + float2(0, e), t, flow);
                float strength = _WaveStrength * (1.0 - 0.6 * fallMask);
                float3 bumpTS = normalize(float3(-(hx - h0) / e * strength, -(hy - h0) / e * strength, 1.0));
                float3 normalWS = normalize(tangent * bumpTS.x + bitangent * bumpTS.y + n0 * bumpTS.z);

                float3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half shadow = lerp(1.0, sun.shadowAttenuation, _ShadowStrength);

                // the body of the water: shallow to deep, lit softly by the sun and the sky
                half nDotL = saturate(dot(n0, sun.direction));
                half3 body = lerp(_ShallowColor.rgb, _DeepColor.rgb, saturate(depth));
                body *= (0.55 + 0.45 * nDotL) * shadow * (0.75 + 0.25 * sun.color);
                body += _ShallowColor.rgb * SampleSH(n0) * 0.25;

                // the sky's reflection, by the Fresnel term
                half fresnel = pow(1.0 - saturate(dot(normalWS, viewWS)), _FresnelPower);
                float3 r = reflect(-viewWS, normalWS);
                half3 sky = lerp(_SkyHorizon.rgb, _SkyZenith.rgb, saturate(r.y * 1.6));
                half reflection = saturate(0.08 + fresnel) * _ReflectionStrength;
                half3 colour = lerp(body, sky, reflection);

                // the sun's glint
                float3 halfDir = normalize(sun.direction + viewWS);
                half glint = pow(saturate(dot(normalWS, halfDir)), _Glossiness) * _Specular;
                colour += glint * sun.color * sun.shadowAttenuation;

                // foam: banks, the pond's rim and falling water, broken by noise and the streak picture
                float2 foamUV = input.uv * _FoamMap_ST.xy + _FoamMap_ST.zw + float2(0, -_Time.y * speed * _FoamMap_ST.y);
                half streaks = SAMPLE_TEXTURE2D(_FoamMap, sampler_FoamMap, foamUV).r;
                half broken = Noise(p * 3.1 + float2(0, flow * 3.1) + t * 0.7);
                half foam = saturate(foamMask * _EdgeFoam * (0.45 + broken));
                foam = max(foam, saturate(fallMask * _FallFoam * (0.35 + 0.9 * (streaks - 0.7) * 3.0 + 0.3 * broken)));
                half3 foamLit = _FoamColor.rgb * (0.65 + 0.35 * nDotL) * shadow;
                colour = lerp(colour, foamLit, foam);

                half alpha = lerp(_Opacity, 1.0, saturate(fresnel * 1.5));
                alpha = max(alpha, foam);
                alpha *= input.masks.a;

                // haze with distance, as the islands
                float distance = length(input.positionWS - GetCameraPositionWS());
                half haze = saturate((distance - _HazeStart) / max(1.0, _HazeEnd - _HazeStart)) * _HazeStrength;
                colour = lerp(colour, _HazeColor.rgb, haze);
                return half4(colour, alpha);
            }
            ENDHLSL
        }
    }
}
