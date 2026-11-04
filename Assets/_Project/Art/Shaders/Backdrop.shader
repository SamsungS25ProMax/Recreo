// The menus' backdrop (D59): a gentle vertical gradient and a vignette, drawn by one full-screen RawImage that sits
// just above each menu's Background and below everything else (BackdropView). It needs no texture, so any background
// picture can be put underneath it.
// - Gradient: _GradientBottom at the bottom to _GradientTop at the top; each colour's alpha is its strength.
// - Vignette: _VignetteColor, growing from _VignetteStart (distance from the centre, about 1.4 at a corner) over
//   _VignetteSoftness, up to _VignetteStrength.
// Premultiplied output, blended One OneMinusSrcAlpha. Keeps the standard UI parts (stencil, clipping, CanvasGroup).
Shader "Recreo/UI/Backdrop"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GradientTop ("Gradient Top", Color) = (1,1,1,0.22)
        _GradientBottom ("Gradient Bottom", Color) = (0.05,0.25,0.25,0.08)
        _VignetteColor ("Vignette Colour", Color) = (0.04,0.14,0.16,1)
        _VignetteStrength ("Vignette Strength", Range(0, 1)) = 0.22
        _VignetteStart ("Vignette Start", Float) = 0.55
        _VignetteSoftness ("Vignette Softness", Float) = 0.8
        _Aspect ("Width ÷ Height", Float) = 1.7778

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

            fixed4 _Color;
            fixed4 _GradientTop;
            fixed4 _GradientBottom;
            fixed4 _VignetteColor;
            float _VignetteStrength;
            float _VignetteStart;
            float _VignetteSoftness;
            float _Aspect;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.texcoord = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Gradient, premultiplied.
                fixed4 g = lerp(_GradientBottom, _GradientTop, i.texcoord.y);
                g.rgb *= g.a;

                // Vignette: distance from the centre, the width stretched so the corners are equally far.
                float2 d = (i.texcoord - 0.5) * 2.0;
                d.x *= max(_Aspect, 0.01) / 1.7778;
                float v = smoothstep(_VignetteStart, _VignetteStart + max(_VignetteSoftness, 0.01), length(d)) * _VignetteStrength;

                fixed4 c;
                c.rgb = _VignetteColor.rgb * v + g.rgb * (1.0 - v);
                c.a = v + g.a * (1.0 - v);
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
