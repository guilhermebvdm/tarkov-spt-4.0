using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using EFT;
using Comfort.Common;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Audio
{
    public class BotVoiceBridge : MonoBehaviour
    {
        private float lastTriggerTime = 0f;
        private const float COOLDOWN_INTERVAL = 1.5f; // Debounce de 1.5s entre emissões

        private bool isSampling = false;
        private float samplingTimer = 0f;
        private const float SAMPLING_WINDOW = 0.50f; // Janela de 500ms (0.50s) para capturar o pico real da fala
        private float accumulatedPeakLevel = 0f;

        public void ProcessVoiceFrame(Player player, float displayLevel, bool isTransmitting)
        {
            if (player == null || player.HealthController == null || !player.HealthController.IsAlive) return;
            if (VoIPPlugin.EnableBotInteraction != null && !VoIPPlugin.EnableBotInteraction.Value) return;

            if (!isTransmitting)
            {
                isSampling = false;
                samplingTimer = 0f;
                accumulatedPeakLevel = 0f;
                return;
            }

            // Se o cooldown de 1.5s entre emissões estiver ativo, ignoramos novos disparos
            if (Time.time - lastTriggerTime < COOLDOWN_INTERVAL) return;

            // Início da janela de amostragem (250ms) ao começar a falar
            if (!isSampling)
            {
                isSampling = true;
                samplingTimer = 0f;
                accumulatedPeakLevel = displayLevel;
                return;
            }

            // Acumula o maior pico de energia registrado durante a janela de 250ms
            if (displayLevel > accumulatedPeakLevel)
            {
                accumulatedPeakLevel = displayLevel;
            }

            samplingTimer += Time.deltaTime;

            // Quando a janela de 250ms completa, avaliamos o maior pico atingido na frase!
            if (samplingTimer >= SAMPLING_WINDOW)
            {
                TriggerBotVoiceEvent(player, accumulatedPeakLevel);
                isSampling = false;
                samplingTimer = 0f;
                accumulatedPeakLevel = 0f;
            }
        }

        private void TriggerBotVoiceEvent(Player player, float peakLevel)
        {
            float power;
            EPhraseTrigger trigger;
            bool isAggressive = false;

            // Interpolação Matemática Gradual e Contínua do Raio em Metros
            if (peakLevel < 0.025f)
            {
                float t = Mathf.Clamp01(peakLevel / 0.025f);
                power = Mathf.Lerp(3.0f, 10.0f, t); // Sussurro: 3.0m a 10.0m
                trigger = EPhraseTrigger.OnMutter;
            }
            else if (peakLevel < 0.150f)
            {
                float t = Mathf.Clamp01((peakLevel - 0.025f) / (0.150f - 0.025f));
                power = Mathf.Lerp(10.0f, 30.0f, t); // Voz Normal: 10.0m a 30.0m
                trigger = EPhraseTrigger.NoisePhrase;
            }
            else
            {
                float t = Mathf.Clamp01((peakLevel - 0.150f) / (0.400f - 0.150f));
                power = Mathf.Lerp(30.0f, 60.0f, t); // Grito: 30.0m a 60.0m (Teto máx)
                trigger = EPhraseTrigger.OnFight;
                isAggressive = true; // Ativa a tag Combat para xingamentos do Duplo F1
            }

            lastTriggerTime = Time.time;

            // ref: Fika.Core/Main/Utils/FikaBackendUtils.cs:136 — IsClient é true só quando NÃO
            // somos o host. BotsController local não é autoritativo num convidado (bots só são
            // simulados de fato no host — confirmado em FikaBot.cs:26-29 e pela ausência de
            // IBotGame em ClientGameController), então reportamos ao host em vez de notificar uma
            // cópia do bot que ninguém mais observa (item 010).
            if (Fika.Core.Main.Utils.FikaBackendUtils.IsClient)
            {
                SendVoicePowerToHost(player.ProfileId, power, trigger);
            }
            else
            {
                // Host ou singleplayer: comportamento idêntico ao de antes, sem mudança de caminho.
                NotifyBotsOfVoice(player, power, trigger);
            }

            // Reprodução audível da fala nativa no próprio PMC (apenas para o ouvido local se
            // configurado) — sempre roda no cliente de quem fala, independente de ser host ou
            // convidado.
            float debugVolume = VoIPPlugin.BotVoiceDebugVolume != null ? VoIPPlugin.BotVoiceDebugVolume.Value : 0.0f;

            if (debugVolume > 0.001f)
            {
                try
                {
                    player.Say(trigger, demand: true, 0f, (ETagStatus)0, 100, aggressive: isAggressive);
                }
                catch (Exception ex)
                {
                    VoIPPlugin.Log.LogWarning($"[SFT] Aviso ao reproduzir fala do personagem: {ex.Message}");
                }
            }
        }

        private float lastNativeShoutTime = 0f;
        private const float NATIVE_SHOUT_COOLDOWN = 1.5f; // mesmo valor do debounce do microfone (COOLDOWN_INTERVAL),
                                                            // campo PRÓPRIO e separado — microfone e grito nativo não
                                                            // devem se bloquear um ao outro (item 017)

        /// <summary>
        /// Chamado pelo Postfix de GesturesQuickPanel.ActivateCommand() (item 017) — o atalho
        /// rápido de grito/provocação nativo ("Double F1"). Reaproveita 100% o pipeline de
        /// notificação de bots do item 010 (SendVoicePowerToHost/NotifyBotsOfVoice), sem
        /// depender do guard de VoipController.Update() usado pelo caminho do microfone.
        /// </summary>
        public void TriggerNativeShout(Player player)
        {
            if (player == null || player.HealthController == null || !player.HealthController.IsAlive) return;
            if (VoIPPlugin.EnableBotInteraction != null && !VoIPPlugin.EnableBotInteraction.Value) return;
            if (Time.time - lastNativeShoutTime < NATIVE_SHOUT_COOLDOWN) return;
            lastNativeShoutTime = Time.time;

            const float power = 45f; // raio fixo "Grito" — decisão do usuário, sem interpolação (não há sinal de volume)
            const EPhraseTrigger trigger = EPhraseTrigger.OnFight;

            // ref: Fika.Core/Main/Utils/FikaBackendUtils.cs:136 — mesma bifurcação do item 010
            if (Fika.Core.Main.Utils.FikaBackendUtils.IsClient)
            {
                SendVoicePowerToHost(player.ProfileId, power, trigger); // método existente do item 010, sem mudança
            }
            else
            {
                NotifyBotsOfVoice(player, power, trigger); // método existente do item 010, sem mudança
            }
        }

        private static void SendVoicePowerToHost(string profileId, float power, EPhraseTrigger trigger)
        {
            if (!Singleton<Fika.Core.Networking.IFikaNetworkManager>.Instantiated) return;

            var packet = new Network.SftBotVoicePowerPacket
            {
                ProfileId = profileId,
                Power = power,
                Trigger = (byte)trigger
            };
            // broadcast:false — vai só pro host (ServerConnection), nunca é relayado a outros convidados.
            Singleton<Fika.Core.Networking.IFikaNetworkManager>.Instance.SendData(
                ref packet, Fika.Core.Networking.LiteNetLib.DeliveryMethod.ReliableOrdered, broadcast: false);
        }

        // Integração direta opcional (SoftDependency, zero Reflection — Item 022, v1.12.2).
        // Checa Chainloader.PluginInfos 1x; se SAIN não estiver instalado, SainHearingBridge
        // nunca é carregada pelo JIT e o mod usa automaticamente o fallback vanilla.
        private static bool _sainChecked;
        private static bool _sainInstalled;

        private static bool IsSainInstalled()
        {
            if (_sainChecked) return _sainInstalled;
            _sainChecked = true;
            _sainInstalled = Chainloader.PluginInfos != null
                && Chainloader.PluginInfos.ContainsKey(SainHearingBridge.SainPluginGuid);
            return _sainInstalled;
        }

        /// <summary>
        /// Notifica o sistema de bots sobre a voz de <paramref name="player"/>. SÓ deve ser chamado
        /// no host (localmente, quando quem fala é o próprio host, ou a partir do handler de rede
        /// quando o aviso vem de um convidado) — nunca num convidado, que não tem BotsController
        /// autoritativo (item 010 / item 022).
        /// </summary>
        internal void NotifyBotsOfVoice(Player player, float power, EPhraseTrigger trigger)
        {
            if (player == null) return;

            // Clamp defensivo: Power cruzou a rede quando reportado por um convidado — um cliente
            // bugado ou hostil poderia reportar um valor fora da faixa esperada (tiers em
            // TriggerBotVoiceEvent: sussurro 3-10m, normal 10-30m, grito 30-60m).
            power = Mathf.Clamp(power, 3.0f, 60.0f);

            Vector3 soundPos = player.PlayerBones != null && player.PlayerBones.Head != null
                ? player.PlayerBones.Head.Original.position
                : player.Transform.position;

            NotifyBotsAtPosition(player, soundPos, power, trigger);
        }

        /// <summary>
        /// Item 035: notifica bots (SAIN / vanilla) de um som emitido em uma posição 3D arbitrária
        /// (usado tanto para voz na cabeça do jogador quanto para o alto-falante de um Walkie-Talkie R-12
        /// ligado na cintura/mão ou dropado no chão). SÓ deve ser chamado no Host.
        /// </summary>
        internal void NotifyBotsAtPosition(Player sourcePlayer, Vector3 soundPos, float power, EPhraseTrigger trigger)
        {
            if (sourcePlayer == null) return;
            if (VoIPPlugin.EnableBotInteraction != null && !VoIPPlugin.EnableBotInteraction.Value) return;

            power = Mathf.Clamp(power, 3.0f, 60.0f);

            // Item 022 (AUD-22-01 + PA-22-03): quando SAIN está instalado, injeta direto em
            // BotHearing.PlayAISound(Conversation) via referência direta isolada (zero Reflection).
            // O próprio SAIN agenda BotEventHandler.PlaySound(..., AISoundType.step) 0.1s depois,
            // evitando disparo duplicado. Se SAIN não estiver instalado, usa fallback vanilla.
            bool handledBySain = IsSainInstalled()
                && SainHearingBridge.TryPlayConversationSound(sourcePlayer, soundPos, power, trigger);

            if (!handledBySain && Singleton<BotEventHandler>.Instantiated)
            {
                try
                {
                    // ref: Assembly-CSharp/BotEventHandler.cs:1277
                    // AISoundType.step (revertido de .gun, AUD-03-01) — voz não é mais tratada
                    // como tiro real, então não aciona SetPanicPoint/SetUnderFire.
                    Singleton<BotEventHandler>.Instance.PlaySound(sourcePlayer, soundPos, power, AISoundType.step);
                }
                catch (Exception ex)
                {
                    VoIPPlugin.Log.LogWarning($"[SFT] Erro ao notificar BotEventHandler: {ex.Message}");
                }
            }

            // SayPhrase() removido (AUD-03-10) — BotReceiver nativo ignora os triggers usados aqui
            // (ref: Assembly-CSharp/BotReceiver.cs:71-94), sem efeito comprovado na IA vanilla.

            // Resposta verbal direta apenas quando SAIN não está gerenciando a reação tática
            if (!handledBySain)
            {
                ForceBotResponsesInRadius(sourcePlayer, soundPos, power, trigger);
            }
        }

        private static int _botOcclusionMask = -1;

        private void ForceBotResponsesInRadius(Player player, Vector3 soundPos, float power, EPhraseTrigger trigger)
        {
            try
            {
                if (!Singleton<IBotGame>.Instantiated || Singleton<IBotGame>.Instance.BotsController == null) return;

                var botOwners = Singleton<IBotGame>.Instance.BotsController.Bots.BotOwners;
                if (botOwners == null) return;

                if (_botOcclusionMask == -1)
                {
                    try
                    {
                        // AUD-03-03: mesma correção do RemoteSpeaker.cs — DoorLayer é índice cru
                        // (LayerMaskClass.cs:82,125), precisa de "1 <<"; InteractiveMask já vem deslocado.
                        _botOcclusionMask = LayerMaskClass.HighPolyWithTerrainMask
                            | (1 << LayerMaskClass.DoorLayer)
                            | LayerMaskClass.InteractiveMask;
                    }
                    catch
                    {
                        _botOcclusionMask = LayerMask.GetMask("HighPolyWithRaycast", "Terrain", "LowPoly", "Interactive", "Doors", "Default");
                    }
                }

                EPhraseTrigger responsePhrase = trigger == EPhraseTrigger.OnMutter 
                    ? EPhraseTrigger.OnMutter 
                    : (trigger == EPhraseTrigger.NoisePhrase ? EPhraseTrigger.Greetings : EPhraseTrigger.OnFight);

                float sqrPower = power * power;
                float occludedPowerMult = trigger == EPhraseTrigger.OnMutter ? 0f : (trigger == EPhraseTrigger.NoisePhrase ? 0.50f : 0.65f);
                float sqrOccludedPower = (power * occludedPowerMult) * (power * occludedPowerMult);

                foreach (BotOwner bot in botOwners)
                {
                    if (bot == null || bot.IsDead) continue;

                    // Ignora se o perfil do bot for o próprio jogador
                    if (bot.ProfileId == player.ProfileId) continue;

                    Vector3 botHeadPos = bot.Position + Vector3.up * 1.5f;
                    float sqrDist = (soundPos - bot.Position).sqrMagnitude;

                    if (sqrDist <= sqrPower)
                    {
                        // Checagem de oclusão por paredes/portas (Zero-Alloc):
                        bool isOccluded = Physics.Linecast(soundPos, botHeadPos, out RaycastHit hit, _botOcclusionMask, QueryTriggerInteraction.Ignore);
                        if (isOccluded)
                        {
                            if (trigger == EPhraseTrigger.OnMutter) continue; // Sussurro não atravessa paredes de concreto
                            if (sqrDist > sqrOccludedPower) continue; // Voz abafada tem alcance reduzido através de paredes
                        }

                        try
                        {
                            // 1. Alerta a memória do bot se estiver desprevenido
                            if (bot.Memory != null && !bot.Memory.HaveEnemy)
                            {
                                bot.Memory.Spotted(byHit: false);
                            }

                            // 2. Destrava qualquer cooldown de conversa no BotTalk
                            if (bot.BotTalk != null)
                            {
                                bot.BotTalk.DropNextSayPeriod();
                            }

                            // 3. Força a fala/grito de resposta direta do bot (prioridade máxima demand: true)
                            if (bot.GetPlayer != null)
                            {
                                bot.GetPlayer.Say(responsePhrase, demand: true, 0f, (ETagStatus)0, 100, aggressive: true);
                            }
                        }
                        catch (Exception botEx)
                        {
                            VoIPPlugin.Log.LogWarning($"[SFT] Erro ao forçar fala no bot {bot.Id}: {botEx.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogWarning($"[SFT] Erro na varredura de resposta 100% dos bots: {ex.Message}");
            }
        }
    }
}
