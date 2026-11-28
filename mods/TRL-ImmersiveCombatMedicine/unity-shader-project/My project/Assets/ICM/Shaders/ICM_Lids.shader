// Autor: Umbigo Preto — TRL-ImmersiveCombatMedicine
// ICM — Pálpebras da concussão (v1.24.0). Desenha DUAS pálpebras (cima e baixo) sobre a imagem: bordas suaves, formato de olho
// (a borda cai nos cantos, "amêndoa") e cor escura configurável. NÃO escurece a imagem como um todo: só cobre as faixas das pálpebras.
// Todos os parâmetros chegam PRONTOS da CPU (cobertura de cada pálpebra já com envelope e balanço); este shader não conhece tempo.
// Pipeline Built-in, uma passada, sem variantes. Triângulo de tela cheia (DrawProcedural, SV_VertexID), como o shader da concussão.
Shader "Hidden/ICM/Lids"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha, Zero One   // mistura sobre a imagem; preserva o alpha dela (passes seguintes do jogo)
        ColorMask RGB
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5

            float  _Top;      // fração da ALTURA coberta pela pálpebra de cima, no centro (0..0.5)
            float  _Bottom;   // idem, pálpebra de baixo
            float  _Soft;     // largura da borda suave (fração da altura)
            float  _Curve;    // quanto a cobertura aumenta nos cantos (formato de olho): cobertura = c * (1 + _Curve * dx^2)
            float4 _LidColor; // rgb = cor da pálpebra; a = opacidade máxima
            float  _FlipY;    // 1 = inverte verticalmente (a orientação da tela final varia com o ponto de aplicação)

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

            float4 frag(v2f i) : SV_Target
            {
                float dx   = i.uv.x * 2.0 - 1.0;                         // -1 (esquerda) .. 1 (direita)
                float arch = 1.0 + _Curve * dx * dx;                     // formato de olho: mais cobertura nos cantos
                float s    = max(_Soft, 0.0001);

                float dTop = 1.0 - i.uv.y;                               // distância ao topo da tela
                float dBot = i.uv.y;                                     // distância à base da tela
                float aTop = smoothstep(0.0, 1.0, saturate((_Top    * arch - dTop) / s));   // some de forma contínua quando a cobertura vai a 0
                float aBot = smoothstep(0.0, 1.0, saturate((_Bottom * arch - dBot) / s));

                float a = max(aTop, aBot) * _LidColor.a;
                return float4(_LidColor.rgb, a);
            }
            ENDCG
        }
    }
    Fallback Off
}
