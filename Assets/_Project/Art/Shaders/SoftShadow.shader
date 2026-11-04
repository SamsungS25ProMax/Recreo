// The soft shadow behind a 3D item or bin (D58). Used on a RawImage that shows the same render texture as the model,
// offset a little away from the key light (ModelShadowView). It ignores the picture's colours and draws only a blurred
// copy of its shape: the alpha is averaged over a disc _Radius wide (in UV units of the picture, so the blur is the
// same on screen whatever the texture size), then painted _ShadowColor at _Strength.
// Premultiplied output, blended One OneMinusSrcAlpha like ItemOutline. Keeps the standard UI parts: stencil masking,
// RectMask2D clipping, CanvasGroup alpha (so the shadow fades and flies with its item).
Shader "Recreo/UI/SoftShadow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ShadowColor ("Shadow Colour", Color) = (0.05, 0.06, 0.08, 1)
        _Strength ("Strength", Range(0, 1)) = 0.35
        _Radius ("Blur Radius (UV)", Float) = 0.04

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
            #pragma target 2.0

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
            fixed4 _Color;
            fixed4 _ShadowColor;
            float _Strength;
            float _Radius;
            float4 _ClipRect;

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

            // The picture's alpha averaged over a disc: the centre, 8 directions at half the radius, 12 at the full.
            float Blurred(float2 uv)
            {
                float a = tex2D(_MainTex, uv).a;
                [unroll] for (int i = 0; i < 8; i++)
                {
                    float angle = i * 0.78539816 + 0.3926991; // 2 pi / 8, turned half a step
                    a += tex2D(_MainTex, uv + float2(cos(angle), sin(angle)) * _Radius * 0.5).a;
                }
                [unroll] for (int j = 0; j < 12; j++)
                {
                    float angle = j * 0.52359878; // 2 pi / 12
                    a += tex2D(_MainTex, uv + float2(cos(angle), sin(angle)) * _Radius).a;
                }
                return a / 21.0;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float a = saturate(Blurred(i.texcoord)) * _Strength * _ShadowColor.a;
                fixed4 c = fixed4(_ShadowColor.rgb * a, a);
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
