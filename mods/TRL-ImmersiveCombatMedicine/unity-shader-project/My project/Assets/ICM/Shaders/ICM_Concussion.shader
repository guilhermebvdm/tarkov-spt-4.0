// Autor: Umbigo Preto — TRL-ImmersiveCombatMedicine
// ICM — Concussão (item 030). Efeito de tela: zoom centrado, ondulação, visão dupla simétrica,
// separação cromática, dessaturação e vinheta. Todos os parâmetros chegam PRONTOS da CPU
// (já multiplicados por intensidade e envelope); este shader não conhece tempo nem intensidade.
// Pipeline Built-in, uma passada, sem variantes (sem multi_compile/shader_feature).
//
// v1.18.1: desenhado como TRIÂNGULO DE TELA CHEIA (DrawProcedural, SV_VertexID) por um CommandBuffer, com viewport
// explícito — não depende do Blit nem do retângulo reduzido da câmera (DLSS/FSR). A textura de origem é um GLOBAL
// (_ICM_Src, ligado por CommandBuffer.SetGlobalTexture) e NÃO uma propriedade do material.
Shader "Hidden/ICM/Concussion"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5

            sampler2D _ICM_Src;  // imagem de origem (global)
            float2 _Offset;      // deslocamento total da visão dupla, em UV (as duas cópias ficam em +/- _Offset/2)
            float  _DoubleMix;   // peso da 2ª cópia (0 = sem duplicação; 0,5 = mistura igual)
            float  _Wave;        // amplitude da ondulação, em UV
            float  _WavePhase;   // fase da ondulação (radianos)
            float  _Chroma;      // k da separação cromática (UV por unidade de distância ao centro)
            float  _Desat;       // 0..1
            float  _Vignette;    // 0..1
            float  _Zoom;        // >= 1 (calculado na CPU para a amostragem nunca sair da imagem)
            float  _Quality;     // 1 = alta (3 leituras por cópia), 0 = baixa (1 leitura por cópia)
            float  _FlipY;       // 1 = inverte verticalmente (a orientação da tela final varia com o ponto de aplicação)

            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(uint id : SV_VertexID)
            {
                v2f o;
                float2 uv = float2((id << 1) & 2, id & 2);              // triângulo de tela cheia: (0,0) (2,0) (0,2)
                o.pos = float4(uv * 2.0 - 1.0, 0.0, 1.0);
                o.uv = uv;
                if (_FlipY > 0.5) o.uv.y = 1.0 - o.uv.y;
                return o;
            }

            float4 sampleCopy(float2 uv, float2 off, float2 ca)
            {
                float4 col = tex2D(_ICM_Src, uv + off);              // leitura central (qualidade baixa usa só esta)
                if (_Quality > 0.5)                                  // alta: canais R e B deslocados (separação cromática)
                {
                    col.r = tex2D(_ICM_Src, uv + off + ca).r;
                    col.b = tex2D(_ICM_Src, uv + off - ca).b;
                }
                return col;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 c  = i.uv - 0.5;
                float2 uv = c / _Zoom + 0.5;                                    // zoom centrado
                float2 wv = float2(sin(uv.y * 9.0 + _WavePhase),
                                   sin(uv.x * 7.0 + _WavePhase * 1.3)) * _Wave; // ondulação
                float2 b  = uv + wv;
                float2 ca = c * _Chroma;                                        // separação maior nas bordas
                float2 o  = _Offset * 0.5;

                float4 a1  = sampleCopy(b, +o, ca);
                float3 col = a1.rgb;
                float alpha = a1.a;                                             // preserva o alpha da imagem (passes seguintes do jogo)
                if (_DoubleMix > 0.0001)                                        // 2ª cópia só quando há visão dupla
                    col = lerp(col, sampleCopy(b, -o, ca).rgb, _DoubleMix);

                float l = dot(col, float3(0.299, 0.587, 0.114));
                col = lerp(col, l.xxx, _Desat);                                 // perda de cor

                float r = length(c) * 1.41421356;
                col *= 1.0 - _Vignette * smoothstep(0.35, 1.0, r);              // vinheta

                return float4(col, alpha);
            }
            ENDCG
        }
    }
    Fallback Off
}
