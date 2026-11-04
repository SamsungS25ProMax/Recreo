// The 3D item's timer outline (D48). Used on the RawImage that shows an item's render texture.
// - Outline: wherever a pixel is empty but a nearby pixel (within _OutlineWidth texels) belongs to the item, it is
//   painted _OutlineColor, so the outline hugs the item's own shape.
// - Drain: the outline only shows where the pixel's angle around the centre, measured clockwise from 12 o'clock
//   (0 to 1), is at least 1 - _Fill. As _Fill goes from 1 to 0 the outline empties clockwise from the top.
// - Edge: a thin, soft dark band just outside the outline (_EdgeAlpha), so a white outline still shows on light
//   backgrounds. Set _EdgeAlpha to 0 to turn it off.
// - Silhouette: _Silhouette (0 to 1) paints the item itself in _SilhouetteColor, for a mystery item (D52); the
//   outline is left as it is.
// The render texture holds premultiplied colour (the camera clears to transparent black), so it blends with
// One OneMinusSrcAlpha. Keeps the standard UI parts: stencil masking, RectMask2D clipping, CanvasGroup alpha.
Shader "Recreo/UI/ItemOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Colour", Color) = (1,1,1,1)
        _OutlineWidth ("Outline Width (texels)", Float) = 5
        _Fill ("Fill (1 = full, 0 = gone)", Range(0, 1)) = 1
        _EdgeAlpha ("Dark Edge Strength", Range(0, 1)) = 0.45
        _EdgeWidth ("Dark Edge Width (texels)", Float) = 2
        _Silhouette ("Silhouette (mystery item)", Range(0, 1)) = 0
        _SilhouetteColor ("Silhouette Colour", Color) = (0.12, 0.14, 0.18, 1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _Fill;
            float _EdgeAlpha;
            float _EdgeWidth;
            float _Silhouette;
            fixed4 _SilhouetteColor;
            float4 _ClipRect;

            // D61: the intentional low resolution. Global, set by ModelStage from the toon style (1 = off): the
            // picture is read on a grid of this many texels, so the item shows crisp square pixels, and the timer
            // outline (worked out from the same reads) is pixel-art too. Gradients are passed in so the mip level
            // stays right when it is off (Sharper pictures' mipmaps) and level 0 is used when it is on.
            // _RecreoItemTexel (global, ModelStage) is one texel of a normal-size item picture, so a picture drawn
            // bigger (Sharper pictures) still shows blocks of the same size; without it, the texture's own texel.
            float _RecreoPixelSize;
            float4 _RecreoItemTexel;
            static float2 gDx;
            static float2 gDy;

            float2 Snap(float2 uv)
            {
                float2 texel = _RecreoItemTexel.x > 0.0 ? _RecreoItemTexel.xy : _MainTex_TexelSize.xy;
                float2 block = texel * max(_RecreoPixelSize, 1.0);
                return (floor(uv / block) + 0.5) * block;
            }

            fixed4 Sample(float2 uv)
            {
                bool pixel = _RecreoPixelSize > 1.5;
                return tex2Dgrad(_MainTex, pixel ? Snap(uv) : uv, pixel ? float2(0, 0) : gDx, pixel ? float2(0, 0) : gDy);
            }

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            // The most solid neighbour within width texels: 16 directions at the full width, 8 at half.
            float Neighbours(float2 uv, float width)
            {
                float2 step = _MainTex_TexelSize.xy * width;
                float a = 0;
                [unroll] for (int i = 0; i < 16; i++)
                {
                    float angle = i * 0.39269908; // 2 pi / 16
                    float2 dir = float2(cos(angle), sin(angle));
                    a = max(a, Sample(uv + dir * step).a);
                    if ((i & 1) == 0) a = max(a, Sample(uv + dir * step * 0.5).a);
                }
                return a;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                gDx = ddx(i.texcoord);
                gDy = ddy(i.texcoord);
                // With the low resolution on, every pixel of a block is worked out at the block's centre.
                float2 uvMain = _RecreoPixelSize > 1.5 ? Snap(i.texcoord) : i.texcoord;
                fixed4 tex = Sample(uvMain);
                // A mystery item (D52) is painted as a silhouette; the colour stays premultiplied by its alpha.
                tex.rgb = lerp(tex.rgb, _SilhouetteColor.rgb * tex.a, _Silhouette);

                // Angle around the centre, clockwise from 12 o'clock, as 0 to 1.
                float2 d = uvMain - 0.5;
                float turn = frac(atan2(d.x, d.y) / 6.2831853 + 1.0);
                float shown = step(1.0 - _Fill, turn) * step(0.001, _Fill);

                float inner = saturate(Neighbours(uvMain, _OutlineWidth));
                float ring = inner * (1.0 - tex.a) * shown * _OutlineColor.a;
                float outer = _EdgeAlpha > 0 ? saturate(Neighbours(uvMain, _OutlineWidth + _EdgeWidth)) : 0;
                float edge = saturate(outer - inner) * (1.0 - tex.a) * shown * _EdgeAlpha;

                fixed4 c;
                c.rgb = tex.rgb + _OutlineColor.rgb * ring;
                c.a = tex.a + ring + edge;
                c.rgb *= i.color.rgb;
                c *= i.color.a;

                #ifdef UNITY_UI_CLIP_RECT
                c *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(c.a - 0.001);
                #endif

                return c;
            }
            ENDCG
        }
    }
}
