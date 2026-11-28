using BepInEx;
using System;
using System.Collections;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace RedLineShutdown
{
    [BepInPlugin("com.umbigopreto.redlineshutdown", "RedLine Shutdown Headless", "1.0.5")]
    public class RedLineShutdownPlugin : BaseUnityPlugin
    {
        private const string GistUrl = "https://gist.githubusercontent.com/rockettechnology-dev/1fe6a8a243ea568c07e46a84744dff41/raw/gistfile1.txt";

        // UnityWebRequest falhava o handshake TLS contra o cert self-signed do SPT.Server mesmo com
        // CertificateHandler customizado ("Unable to complete SSL connection", conexão nunca chega a
        // validar o certificado). Trocado para System.Net.Http.HttpClient — mesma stack que o
        // RedLineRestart já usa com sucesso do lado do jogador contra esse mesmo backend.
        private static readonly HttpClient _client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

        private string _serverUrl = "https://100.106.152.7:6969";

        private void Awake()
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            var configServerUrl = Config.Bind("General", "ServerUrl", "https://100.106.152.7:6969", "URL do Servidor SPT / Tarkov Red Line (ex: https://100.106.152.7:6969)");
            _serverUrl = configServerUrl.Value.TrimEnd('/');

            Logger.LogInfo($"[RedLineShutdown] Plugin 1.0.5 iniciado. Buscando URL atualizada via Gist...");
            StartCoroutine(FetchGistUrlAndStart());
        }

        private IEnumerator FetchGistUrlAndStart()
        {
            Task<string> task = null;
            try
            {
                task = _client.GetStringAsync(GistUrl);
            }
            catch (Exception e)
            {
                Logger.LogWarning($"[RedLineShutdown] Erro ao criar request do Gist: {e.Message}");
            }

            if (task != null)
            {
                while (!task.IsCompleted) yield return null;

                if (task.Status == TaskStatus.RanToCompletion)
                {
                    string content = task.Result?.Trim();
                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        // Mantém o scheme como veio do Gist (https) — o backend não aceita HTTP puro.
                        _serverUrl = content.TrimEnd('/');
                        Logger.LogInfo($"[RedLineShutdown] ServerUrl atualizado via Gist para: {_serverUrl}");
                    }
                }
                else
                {
                    Logger.LogWarning($"[RedLineShutdown] Falha ao consultar Gist (timeout ou erro de rede). Usando ServerUrl configurado: {_serverUrl}");
                }
            }

            StartCoroutine(CheckShutdownLoop());
        }

        private IEnumerator CheckShutdownLoop()
        {
            // Aguarda 5 segundos antes de começar a checar
            yield return new WaitForSecondsRealtime(5f);

            int checkCount = 0;
            bool wasInProgress = false;

            while (true)
            {
                // Checa a cada 10 segundos
                yield return new WaitForSecondsRealtime(10f);

                checkCount++;
                string url = $"{_serverUrl}/redline/vote/status";

                Task<string> task = null;
                try
                {
                    task = _client.GetStringAsync(url);
                }
                catch (Exception e)
                {
                    Logger.LogError($"[RedLineShutdown] [CHECK #{checkCount}] Erro ao criar request: {e.Message} | URL: {url}");
                    continue;
                }

                while (!task.IsCompleted) yield return null;

                if (task.Status == TaskStatus.RanToCompletion)
                {
                    string json = task.Result;
                    bool isInProgress = json.Contains("\"inProgress\":true") || json.Contains("\"inProgress\": true");

                    // Só loga o JSON completo quando o estado da votação muda (evita spam a cada 10s em idle).
                    if (isInProgress != wasInProgress)
                    {
                        Logger.LogInfo($"[RedLineShutdown] [CHECK #{checkCount}] Votação {(isInProgress ? "iniciada" : "encerrada")}. Resposta: {json}");
                        wasInProgress = isInProgress;
                    }

                    if (json.Contains("\"triggerRestart\":true") || json.Contains("\"triggerRestart\": true"))
                    {
                        Logger.LogWarning("[RedLineShutdown] !!! FLAG DE RESTART DETECTADA !!! Confirmando ao servidor e encerrando...");
                        // Primeiro confirma ao servidor que recebeu o comando (handshake ACK)
                        yield return StartCoroutine(AckRestartRoutine());
                        // Depois encerra o processo
                        Application.Quit();
                        System.Diagnostics.Process.GetCurrentProcess().Kill();
                    }
                }
                else
                {
                    string reason = task.Exception?.InnerException?.Message ?? task.Exception?.Message ?? "timeout";
                    Logger.LogError($"[RedLineShutdown] [CHECK #{checkCount}] ERRO de conexão: {reason} | URL: {url}");
                }
            }
        }

        /// <summary>
        /// Envia um POST ao servidor confirmando que o sinal de restart foi recebido.
        /// O servidor usa essa confirmação para zerar triggerRestart com precisão.
        /// </summary>
        private IEnumerator AckRestartRoutine()
        {
            string ackUrl = $"{_serverUrl}/redline/headless/ack-restart";
            Task<bool> task = PostAckTask(ackUrl);
            while (!task.IsCompleted) yield return null;

            if (task.Status == TaskStatus.RanToCompletion && task.Result)
            {
                Logger.LogInfo("[RedLineShutdown] ACK enviado ao servidor com sucesso. Encerrando...");
            }
            else
            {
                // Mesmo se falhar o ACK, o processo será encerrado de qualquer forma.
                // O servidor tem um fallback de 60s para limpar a flag automaticamente.
                Logger.LogWarning("[RedLineShutdown] Falha ao enviar ACK, encerrando mesmo assim.");
            }
        }

        private async Task<bool> PostAckTask(string url)
        {
            try
            {
                var content = new StringContent("{}", Encoding.UTF8, "application/json");
                var response = await _client.PostAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception e)
            {
                Logger.LogWarning($"[RedLineShutdown] Erro de POST no ACK: {e.Message}");
                return false;
            }
        }
    }
}
