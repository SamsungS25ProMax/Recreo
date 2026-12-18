// Shows a diorama's picture (its render texture, D66) on a UI RawImage with two finishing touches:
// - Tilt-shift: sharp in a horizontal band (_FocusCenter ± _FocusBand), blurred more and more above and below it
//   (up to _BlurMax mip levels), which makes the scene read as a miniature. Reading a smaller copy of the picture
//   (its mipmaps) is cheap; four taps around each point keep the blur smooth.
// - Softening: saturation, contrast, brightness and a tint, so the background stays behind the items and bins.
// - Blur everywhere (_BlurMin, 14 Nov 2026, D69): the menu screens over the town (Recycling Guide, Achievements,
//   Leaderboard, Settings) blur the whole picture a little and wash it towards a light cream (_Wash, _WashColor),
//   so their dark text reads well; 0 elsewhere.
// The values come from DioramaConfig (Recreo → Configuration → Visual Effects); DioramaRig copies them onto its RawImage's
// material copy. The saved M_DioramaView has the same defaults, so Edit Mode shows the real look. Keeps the standard UI
// parts (stencil, RectMask2D clipping, CanvasGroup alpha).
Shader "Recreo/UI/DioramaView"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _FocusCenter ("Focus Centre (0 bottom, 1 top)", Range(0, 1)) = 0.42
        _FocusBand ("Focus Band (half height)", Range(0, 0.5)) = 0.2
        _FocusFalloff ("Blur Falloff", Range(0.01, 1)) = 0.35
        _BlurMax ("Blur (mip levels)", Range(0, 5)) = 2.5
        _BlurMin ("Blur Everywhere (mip levels)", Range(0, 5)) = 0
        _Wash ("Wash", Range(0, 1)) = 0
        _WashColor ("Wash Colour", Color) = (0.96, 0.95, 0.92, 1)
        _Saturation ("Saturation", Range(0, 2)) = 0.88
        _Contrast ("Contrast", Range(0, 2)) = 0.9
        _Brightness ("Brightness", Range(0, 2)) = 1.04
        _SoftTint ("Soft Tint", Color) = (0.93, 0.96, 1, 1)
        _SoftTintAmount ("Soft Tint Amount", Range(0, 1)) = 0.12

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
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float _FocusCenter;
            float _FocusBand;
            float _FocusFalloff;
            float _BlurMax;
            float _BlurMin;
            float _Wash;
            fixed4 _WashColor;
            float _Saturation;
            float _Contrast;
            float _Brightness;
            fixed4 _SoftTint;
            float _SoftTintAmount;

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

            fixed4 frag(v2f i) : SV_Target
            {
                // Tilt-shift: how far outside the sharp band this point is, as a mip level.
                float outside = saturate((abs(i.texcoord.y - _FocusCenter) - _FocusBand) / _FocusFalloff);
                float lod = max(_BlurMin, outside * _BlurMax);
                float2 step = _MainTex_TexelSize.xy * exp2(lod) * 0.5;
                fixed4 c = tex2Dlod(_MainTex, float4(i.texcoord + float2(step.x, step.y), 0, lod));
                c += tex2Dlod(_MainTex, float4(i.texcoord + float2(-step.x, step.y), 0, lod));
                c += tex2Dlod(_MainTex, float4(i.texcoord + float2(step.x, -step.y), 0, lod));
                c += tex2Dlod(_MainTex, float4(i.texcoord + float2(-step.x, -step.y), 0, lod));
                c *= 0.25;
                c.rgb = saturate(c.rgb);

                // Softening: saturation, contrast around mid-grey, brightness, then a light tint.
                float grey = dot(c.rgb, float3(0.299, 0.587, 0.114));
                c.rgb = lerp(grey.xxx, c.rgb, _Saturation);
                c.rgb = (c.rgb - 0.5) * _Contrast + 0.5;
                c.rgb *= _Brightness;
                c.rgb = lerp(c.rgb, c.rgb * _SoftTint.rgb + _SoftTint.rgb * 0.15, _SoftTintAmount);
                c.rgb = lerp(c.rgb, _WashColor.rgb, _Wash);
                c.a = 1.0;
                c = (c + _TextureSampleAdd) * i.color;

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
