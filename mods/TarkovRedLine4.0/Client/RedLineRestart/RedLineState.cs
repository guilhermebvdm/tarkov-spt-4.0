namespace RedLineRestart
{
    public static class RedLineState
    {
        // Valor default, que será atualizado no Awake() do Plugin buscando do Gist / BepInEx Config
        // HTTPS: o SPT.Server 4.0 serve tudo (incl. as rotas do RedLine) no Kestrel do core,
        // que só escuta HTTPS com certificado self-signed (mesmo backend que o Launcher acessa
        // via SPT.Launcher.Base/MiniCommon/Request.cs com ServerCertificateValidationCallback).
        public static string ServerUrl = "https://100.106.152.7:6969";
        public static string ClientId = System.Guid.NewGuid().ToString();


        // Estado do Servidor
        public static int TimeLeft = 0;
        public static int CooldownLeft = 0;
        public static int YesVotes = 0;
        public static bool InProgress = false;
        public static bool IsVetoed = false;

        // Estado Local
        public static bool VotedInThisSession = false;
        public static bool ShowVoteWindow = false;
        public static bool AmITheInitiator = false;
    }
}