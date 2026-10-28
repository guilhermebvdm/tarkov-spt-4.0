using EFT;
using tarkin.ladders.bep;
using tarkin.ladders.shared;
using UnityEngine;

#if SPT_4_0
using DamageInfo = DamageInfoStruct;
#endif

namespace tarkin.ladders.fika
{
    [DefaultExecutionOrder(100)]
    public class ObservedPlayerLadderController : MonoBehaviour
    {
        private Player player;
        private ProceduralLadderBody body;

        private float currentVisualAngle = 0f;
        private float targetAngle = 0f;
        private float angleVelocity = 0f;

        private const float SmoothTime = 0.08f;

        public void Init(Ladder ladder)
        {
            this.player = GetComponent<Player>();

            // ref: 003 — NÃO chamar player.HideWeapon() em ObservedPlayer!
            // ObservedPlayer herda de FikaPlayer (ObservedPlayer.cs:41) e usa o NetId do escalador (ObservedPlayer.cs:219).
            // Chamar HideWeapon() nele dispara FikaPlayer.DropCurrentController (FikaPlayer.cs:1047), que envia um
            // CommonPacket(Drop) reverso para a máquina do escalador e mata seu EmptyHandsController (Class1262/Finished).
            // O MainPlayer do escalador já replica ProceedPacket(EmptyHands) nativamente ao entrar na escada.

            body = new ProceduralLadderBody(player, ladder);

            currentVisualAngle = 0f;
            targetAngle = 0f;

            player.OnPlayerDead += Player_OnPlayerDead;
        }

        private void Player_OnPlayerDead(Player player, IPlayer lastAggressor, DamageInfo damageInfo, EBodyPart part)
        {
            Destroy(this);
        }

        public void ReceiveBarAngle(float angle)
        {
            targetAngle = angle;
        }

        void LateUpdate()
        {
            if (body == null || player == null || player.HealthController == null || !player.HealthController.IsAlive)
                return;

            currentVisualAngle = Mathf.SmoothDampAngle(
                currentVisualAngle,
                targetAngle,
                ref angleVelocity,
                SmoothTime
            );

            body.Update(currentVisualAngle);
        }

        void OnDestroy()
        {
            if (player != null)
            {
                player.OnPlayerDead -= Player_OnPlayerDead;

                // ref: 003 — NÃO chamar player.RevealWeapon() em ObservedPlayer pelo mesmo motivo de Init:
                // o MainPlayer do escalador já replica o ProceedPacket da arma via TrySetLastEquippedWeapon().
            }

            body?.Dispose();
            body = null;
        }
    }
}
