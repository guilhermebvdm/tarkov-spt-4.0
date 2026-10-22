using System.Runtime.Serialization;

namespace Fika.Core.Networking.Models;

[DataContract]
public struct GetHostRequest
{
    [DataMember(Name = "serverId")]
    public string ServerId;

    // ref: CR-02-01 — senha opcional, validada em HandleRaidGetHost antes de liberar
    // ServerGuid/Ips/Port (antes, esse endpoint não checava senha nenhuma).
    [DataMember(Name = "password")]
    public string Password;

    public GetHostRequest(string serverId, string password = null)
    {
        ServerId = serverId;
        Password = password;
    }
}