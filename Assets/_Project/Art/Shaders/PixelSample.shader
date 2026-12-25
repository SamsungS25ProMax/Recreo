// Shows a 3D picture (a bin's render texture) like Unity's default UI shader, but read on a grid of _RecreoPixelSize
// texels of a normal-size bin picture when the toon style asks for the intentional low resolution (D61): crisp square
// pixels instead of smooth ones, the same size whatever the render texture's own size.
// _RecreoPixelSize is global, set by ModelStage from the selected toon style (1 = off: a normal, smooth picture).
// Used by the bins' Model RawImages (UI_Bin, the main menu bins) through M_PixelSample. Keeps the standard UI parts
// (stencil, RectMask2D clipping, CanvasGroup alpha).
Shader "Recreo/UI/PixelSample"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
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
            float _RecreoPixelSize;
            // One texel of a normal-size bin picture (global, ModelStage), so a bigger picture (Sharper pictures, a
            // menu rig's saved texture) shows blocks of the same size; without it, the texture's own texel.
            float4 _RecreoBinTexel;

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
                float2 dx = ddx(i.texcoord);
                float2 dy = ddy(i.texcoord);
                bool pixel = _RecreoPixelSize > 1.5;
                float2 texel = _RecreoBinTexel.x > 0.0 ? _RecreoBinTexel.xy : _MainTex_TexelSize.xy;
                float2 block = texel * max(_RecreoPixelSize, 1.0);
                // A bin label is marked with alpha 250/255 by the Recreo toon shaders (_RecreoCrisp, set by BinView with
                // Crisp Bin Labels on): there the picture is read smoothly, so the label's text stays readable while the
                // rest of the bin keeps its blocks (fix of 3 Dec 2026). The mark is read from the exact texel under this
                // pixel (no filtering): the bin's own edges only give alphas in steps of the anti-aliasing samples
                // (quarters with 4), never 250/255.
                float2 size = _MainTex_TexelSize.zw;
                float mark = tex2Dlod(_MainTex, float4((floor(i.texcoord * size) + 0.5) / size, 0, 0)).a;
                bool crisp = pixel && abs(mark - 250.0 / 255.0) < 0.006;
                pixel = pixel && !crisp;
                float2 uv = pixel ? (floor(i.texcoord / block) + 0.5) * block : i.texcoord;
                fixed4 c = tex2Dgrad(_MainTex, uv, pixel ? float2(0, 0) : dx, pixel ? float2(0, 0) : dy);
                // The label's mark is not meant to be see-through.
                if (c.a > 0.97) c.a = 1.0;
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
