// The Freeze button's meter (D62): its circle fills from the bottom like a glass of icy water. Drawn by an Image with
// a round sprite (PH_Circle) through M_LiquidFill; LiquidMeterView sets _Fill (0 empty to 1 full), the colours and the
// wave height. The liquid's surface moves in a gentle wave (_WaveHeight, 0 = flat) and has a bright line on it.
// Keeps the standard UI parts (stencil, RectMask2D clipping, CanvasGroup alpha).
Shader "Recreo/UI/Liquid Fill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Fill ("Fill", Range(0, 1)) = 0.5
        _LiquidColor ("Liquid Colour", Color) = (0.45, 0.78, 1, 0.95)
        _SurfaceColor ("Surface Colour", Color) = (0.92, 0.98, 1, 1)
        _WaveHeight ("Wave Height", Range(0, 0.1)) = 0.025
        _SurfaceWidth ("Surface Line Width", Range(0, 0.1)) = 0.03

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
            float _Fill;
            fixed4 _LiquidColor;
            fixed4 _SurfaceColor;
            float _WaveHeight;
            float _SurfaceWidth;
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

            fixed4 frag(v2f i) : SV_Target
            {
                float mask = tex2D(_MainTex, i.texcoord).a;
                // The surface: the fill level plus a gentle wave (flat when empty or full).
                float edgeFade = saturate(_Fill * 10.0) * saturate((1.0 - _Fill) * 10.0);
                float wave = _WaveHeight * edgeFade * sin(i.texcoord.x * 12.0 + _Time.y * 3.0);
                float level = _Fill + wave;
                float below = step(i.texcoord.y, level) * step(0.001, _Fill);
                float surface = below * step(level - _SurfaceWidth, i.texcoord.y) * edgeFade;

                fixed4 c = lerp(_LiquidColor, _SurfaceColor, surface);
                c.a *= mask * below;
                c *= i.color;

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
