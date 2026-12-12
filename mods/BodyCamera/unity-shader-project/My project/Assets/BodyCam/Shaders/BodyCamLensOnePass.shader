// BodyCamera (port TRL, modded-V2) — item 002, "lente em um passe".
// Replaces the ~17 GL immediate-mode passes of BodyCamLens.cs (1.1.0) with one fullscreen draw.
// Same math as the CPU/vertex code, evaluated per pixel. Every parameter arrives ready from the CPU.
// Built-in pipeline, one pass, no variants. Drawn by BodyCamLens.DrawOnePass with GL.LoadOrtho + GL.QUADS,
// where TEXCOORD0 == screen position in 0..1 (y = 0 at the bottom), the same convention as the old grid.
//
// Order (same as BodyCamLens.OnEndOfFrame, 1.1.0):
//   1. fisheye  (LensSource, BodyCamLens.cs:479-498)
//   2. radial blur, weighted mean of up to 12 rotated copies (BlurTurn :512, BuildBlur :520-569)
//   3. vertical flip of the frame read (:615, :557)
//   4. lens dirt, per channel lerp to white (DrawDirt :704-734)
//   5. vignette, multiplied (DrawVignette/BuildVignette :857-961, DstColor/Zero :1082)
//   6. HUD overlay with barrel curve, alpha blend (Barrel :636-643, :300-323)
//   7. F8 menu, alpha blend (:325-338)
//   8. alpha = 1 (replaces the alpha-fix pass :253-264)
Shader "BodyCam/LensOnePass"
{
    Properties
    {
        _MainTex ("Frame", 2D) = "black" {}
        _Dirt ("Dirt RGB", 2D) = "black" {}
        _VigRamp ("Vignette ramp", 2D) = "white" {}
        _Overlay ("Overlay", 2D) = "black" {}
        _Menu ("Menu", 2D) = "black" {}
    }

    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Blend Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"

            #define MAX_TAPS 12

            sampler2D _MainTex;   // captured final frame (after FSR/DLSS)
            sampler2D _Dirt;      // RGB = the three Alpha8 dirt channels; wrap Mirror, linear
            sampler2D _VigRamp;   // 256x1, vignette color from x0 to xLast; wrap Clamp, linear
            sampler2D _Overlay;   // HUD render texture
            sampler2D _Menu;      // F8 menu render texture

            float4 _Lens;         // x = fisheye H (kh), y = fisheye V (kv), z = aspect (w/h), w = flip frame (0/1)
            float4 _LensConst;    // x = LensDistH (0.30), y = LensCubicH (0.30), z = LensZoomH (0.5/0.55), w = BlurFalloff (3.4)
            float4 _BlurTaps[MAX_TAPS]; // x = signed angle (sign * baseAngle), y = weight
            float  _TapCount;     // 0 = no radial blur (single read)
            float4 _DirtParams;   // x = strength (0 = off), y = scale (0.5..3)
            float4 _Vig;          // x,y = center in screen 0..1 (with _offset), z = _vigSx, w = _vigSy
            float4 _VigRange;     // x = radius x[0], y = radius x[n-1], z = 3.0 (black), w = on (0/1)
            float4 _OverlayParams;// x = barrel k (OverlayK), y = flip overlay (0/1), z = overlay on (0/1)
            float  _MenuOn;       // 1 = menu texture valid this frame

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // BodyCamLens.LensSource (:479-498). LerpUnclamped(1, z * f, k) = 1 + (z * f - 1) * k.
            float2 LensSource(float2 p, float kh, float kv)
            {
                if (kv > 0.0001)
                {
                    float x = p.x - 0.5;
                    float f = 1.0 + x * x * (_LensConst.x + _LensConst.y * abs(x));
                    float s = 1.0 + (_LensConst.z * f - 1.0) * kv;
                    p = float2(0.5 + x * s, 0.5 + (p.y - 0.5) * s);
                }
                if (kh > 0.0001)
                {
                    float y = p.y - 0.5;
                    float f = 1.0 + y * y * (_LensConst.x + _LensConst.y * abs(y));
                    float s = 1.0 + (_LensConst.z * f - 1.0) * kh;
                    p = float2(0.5 + (p.x - 0.5) * s, 0.5 + y * s);
                }
                return p;
            }

            // BodyCamLens.BlurTurn (:512-518): rotation around the center in aspect-corrected space.
            float2 BlurTurn(float2 uv, float angle, float aspect)
            {
                float2 q = float2(uv.x - 0.5, (uv.y - 0.5) / aspect);
                float sn, cs;
                sincos(angle, sn, cs);
                float2 r = float2(q.x * cs - q.y * sn, q.x * sn + q.y * cs);
                return float2(0.5 + r.x, 0.5 + r.y * aspect);
            }

            float2 FlipY(float2 uv, float flip)
            {
                return flip > 0.5 ? float2(uv.x, 1.0 - uv.y) : uv;
            }

            // BodyCamLens.Barrel (:636-643).
            float2 Barrel(float2 p, float k, float aspect)
            {
                float rc = sqrt(0.25 * aspect * aspect + 0.25);
                float2 q = float2((p.x - 0.5) * aspect, p.y - 0.5);
                float r = length(q) / rc;
                float sc = 1.0 - k * (1.0 - r * r);
                return float2(0.5 + q.x * sc / aspect, 0.5 + q.y * sc);
            }

            float3 Frame(float2 uv)
            {
                return tex2Dlod(_MainTex, float4(uv, 0, 0)).rgb; // lod 0: no gradients inside the dynamic loop
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv;
                float aspect = _Lens.z;
                float flip = _Lens.w;

                // 1-3. Fisheye, radial blur, flip.
                float2 src = LensSource(p, _Lens.x, _Lens.y);
                float3 col;
                if (_TapCount < 0.5)
                {
                    col = Frame(FlipY(src, flip));
                }
                else
                {
                    // BuildBlur (:553-555): ff = (distance from center, aspect-corrected) ^ BlurFalloff, from the lens source.
                    float dx = src.x - 0.5, dy = (src.y - 0.5) / aspect;
                    float ff = pow(sqrt(dx * dx + dy * dy), _LensConst.w);
                    // The old code drew copy 0 opaque and copy n with alpha w_n / (w_0 + ... + w_n):
                    // the result is the weighted mean sum(w_n * c_n) / sum(w_n).
                    float3 acc = 0;
                    float wsum = 0;
                    [loop]
                    for (int t = 0; t < MAX_TAPS; t++)
                    {
                        if (t >= (int)_TapCount) break;
                        float4 tap = _BlurTaps[t];
                        acc += tap.y * Frame(FlipY(BlurTurn(src, tap.x * ff, aspect), flip));
                        wsum += tap.y;
                    }
                    col = acc / max(wsum, 0.0001);
                }

                // 4. Dirt (:716-733): UV = lerp(u0, u1, p) with u0 = 0.5 - 0.5/scale, Mirror wrap set on the texture.
                //    Old blend per channel: c = lerp(c, 1, dirt_c * strength).
                if (_DirtParams.x > 0.001)
                {
                    float hs = 0.5 / _DirtParams.y;
                    float2 duv = (0.5 - hs) + p * (2.0 * hs);
                    float3 dirt = tex2D(_Dirt, duv).rgb;
                    col = lerp(col, 1.0, saturate(dirt * _DirtParams.x));
                }

                // 5. Vignette (:857-961, RingVertex :1001-1008). Ring vertex = c + (cos * r * sx / aspect, sin * r * sy),
                //    so the ring radius of pixel p is d below. Inside x[0] nothing was drawn (factor 1 = white).
                //    x[0]..x[n-1]: ramp. x[n-1]..3.0: linear to black (the extra ring, :959-960).
                if (_VigRange.w > 0.5)
                {
                    float2 dv = float2((p.x - _Vig.x) * aspect / _Vig.z, (p.y - _Vig.y) / _Vig.w);
                    float d = length(dv);
                    float3 vig = 1.0;
                    if (d >= _VigRange.x)
                    {
                        float3 last = tex2D(_VigRamp, float2(255.5 / 256.0, 0.5)).rgb;
                        if (d <= _VigRange.y)
                        {
                            float u = (d - _VigRange.x) / max(_VigRange.y - _VigRange.x, 1e-5);
                            vig = tex2D(_VigRamp, float2((u * 255.0 + 0.5) / 256.0, 0.5)).rgb; // texel centers at both ends
                        }
                        else
                        {
                            float u = saturate((d - _VigRange.y) / max(_VigRange.z - _VigRange.y, 1e-5));
                            vig = lerp(last, 0.0, u);
                        }
                    }
                    col *= vig;
                }

                // 6. Overlay (:300-323): UV = Barrel(p, k) then optional flip; with k = 0 Barrel is the identity.
                //    UI/Default alpha blend: c = lerp(c, o.rgb, o.a).
                if (_OverlayParams.z > 0.5)
                {
                    float2 ouv = FlipY(Barrel(p, _OverlayParams.x, aspect), _OverlayParams.y);
                    float4 o = tex2D(_Overlay, ouv);
                    col = lerp(col, o.rgb, o.a);
                }

                // 7. Menu (:325-338): same flip flag as the overlay.
                if (_MenuOn > 0.5)
                {
                    float4 m = tex2D(_Menu, FlipY(p, _OverlayParams.y));
                    col = lerp(col, m.rgb, m.a);
                }

                // 8. Opaque result.
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
