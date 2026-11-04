// A UI material that can draw a soft shadow under its element (D59). It draws the element exactly like Unity's
// default UI shader; UiSoftShadow adds one extra quad to the element's mesh, marked in TEXCOORD1.x:
// - 0: the element itself (texture × vertex colour, as UI/Default).
// - 1: a soft rounded rectangle. TEXCOORD2.xy = this point relative to the shape's centre (pixels), TEXCOORD3.xy = the
//      shape's half size, TEXCOORD1.y = softness, TEXCOORD1.z = corner radius. Alpha from a signed distance (below).
// - 3: (D61) an ink outline around a rounded rectangle; TEXCOORD1.y = ink width in pixels, else as 1.
// - 4: (D61) an ink outline around a picture: its shape grown by TEXCOORD2.xy (texture units), else as 2.
// - 2: a blurred copy of the picture. TEXCOORD0 = texture coordinate (carried past the picture's edges),
//      TEXCOORD2.xy = blur radius in texture units, TEXCOORD3 = the picture's texture rectangle (min xy, max zw);
//      anything outside it counts as empty, so pictures packed in an atlas don't bleed.
// The shadow's colour and darkness come from the vertex colour. Keeps the standard UI parts: stencil masking,
// RectMask2D clipping, CanvasGroup alpha. The canvas must pass TEXCOORD1–3 (UiSoftShadow switches them on).
Shader "Recreo/UI/Shadowed"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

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
        Blend SrcAlpha OneMinusSrcAlpha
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
                float4 vertex    : POSITION;
                float4 color     : COLOR;
                float4 texcoord  : TEXCOORD0;
                float4 texcoord1 : TEXCOORD1;
                float4 texcoord2 : TEXCOORD2;
                float4 texcoord3 : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float4 shadow        : TEXCOORD2; // x kind, y softness, z radius
                float4 extra         : TEXCOORD3; // rounded rect: point xy; sprite: blur radius xy
                float4 box           : TEXCOORD4; // rounded rect: half size xy; sprite: texture rect
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.texcoord = TRANSFORM_TEX(v.texcoord.xy, _MainTex);
                o.color = v.color * _Color;
                o.shadow = v.texcoord1;
                o.extra = v.texcoord2;
                o.box = v.texcoord3;
                return o;
            }

            // Signed distance from a point to a rounded rectangle centred on 0 (negative inside).
            float RoundedBox(float2 p, float2 halfSize, float radius)
            {
                radius = min(radius, min(halfSize.x, halfSize.y));
                float2 q = abs(p) - halfSize + radius;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
            }

            // The picture's alpha at uv, or 0 outside its texture rectangle.
            float AlphaInRect(float2 uv, float4 rect)
            {
                float inside = step(rect.x, uv.x) * step(uv.x, rect.z) * step(rect.y, uv.y) * step(uv.y, rect.w);
                return tex2Dlod(_MainTex, float4(uv, 0, 0)).a * inside;
            }

            // The alpha averaged over a disc: the centre, 8 directions at half the radius, 12 at the full radius.
            float BlurredAlpha(float2 uv, float2 radius, float4 rect)
            {
                float a = AlphaInRect(uv, rect);
                [unroll] for (int i = 0; i < 8; i++)
                {
                    float angle = i * 0.78539816 + 0.3926991;
                    a += AlphaInRect(uv + float2(cos(angle), sin(angle)) * radius * 0.5, rect);
                }
                [unroll] for (int j = 0; j < 12; j++)
                {
                    float angle = j * 0.52359878;
                    a += AlphaInRect(uv + float2(cos(angle), sin(angle)) * radius, rect);
                }
                return a / 21.0;
            }

            // The picture's shape grown by radius: the most solid of 16 samples around the point and the point itself.
            float GrownAlpha(float2 uv, float2 radius, float4 rect)
            {
                float a = AlphaInRect(uv, rect);
                [unroll] for (int k = 0; k < 16; k++)
                {
                    float angle = k * 0.39269908;
                    a = max(a, AlphaInRect(uv + float2(cos(angle), sin(angle)) * radius, rect));
                }
                return smoothstep(0.3, 0.6, a);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Sampled outside the branches, so the texture's mip level is worked out the same way as UI/Default.
                fixed4 c = (tex2D(_MainTex, i.texcoord) + _TextureSampleAdd) * i.color;
                if (i.shadow.x > 3.5)
                {
                    // 4: ink around a picture: its shape grown by the ink width (the most solid sample around).
                    c = fixed4(i.color.rgb, i.color.a * GrownAlpha(i.texcoord, i.extra.xy, i.box));
                }
                else if (i.shadow.x > 2.5)
                {
                    // 3: ink around a rounded rectangle: everything up to the ink width outside its edge (the element
                    // drawn on top covers the inside), with a one-pixel soft edge.
                    float d = RoundedBox(i.extra.xy, i.box.xy, i.shadow.z);
                    c = fixed4(i.color.rgb, i.color.a * (1.0 - smoothstep(i.shadow.y - 0.75, i.shadow.y + 0.75, d)));
                }
                else if (i.shadow.x > 1.5)
                {
                    c = fixed4(i.color.rgb, i.color.a * BlurredAlpha(i.texcoord, i.extra.xy, i.box));
                }
                else if (i.shadow.x > 0.5)
                {
                    float d = RoundedBox(i.extra.xy, i.box.xy, i.shadow.z);
                    float soft = max(i.shadow.y, 0.001);
                    c = fixed4(i.color.rgb, i.color.a * (1.0 - smoothstep(-soft, soft, d)));
                }

                #ifdef UNITY_UI_CLIP_RECT
                c.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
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
