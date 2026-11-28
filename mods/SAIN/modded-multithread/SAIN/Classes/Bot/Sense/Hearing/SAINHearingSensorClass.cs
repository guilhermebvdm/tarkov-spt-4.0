using System;
using SAIN.Components;
using SAIN.Components.PlayerComponentSpace;
using SAIN.Helpers;
using SAIN.SAINComponent.Classes.EnemyClasses;
using UnityEngine;

namespace SAIN.SAINComponent.Classes;

public class SAINHearingSensorClass : BotComponentClassBase
{
    public event Action<AISoundData, Enemy> OnEnemySoundHeard;

    public HearingInputClass SoundInput { get; }
    public HearingAnalysisClass Analysis { get; }
    public HearingDispersionClass Dispersion { get; }

    public SAINHearingSensorClass(BotComponent sain)
        : base(sain)
    {
        TickRequirement = ESAINTickState.OnlyNoSleep;
        SoundInput = new HearingInputClass(this);
        Analysis = new HearingAnalysisClass(this);
        Dispersion = new HearingDispersionClass(this);
    }

    public override void Init()
    {
        SoundInput.Init();
        Analysis.Init();
        Dispersion.Init();
        base.Init();
    }

    public override void ManualUpdate()
    {
        SoundInput.ManualUpdate();
        Analysis.ManualUpdate();
        Dispersion.ManualUpdate();
        base.ManualUpdate();
    }

    public override void Dispose()
    {
        SoundInput.Dispose();
        Analysis.Dispose();
        Dispersion.Dispose();
        base.Dispose();
    }

    // ref: CR-01-02 — o multiplicador de dispersão maior foi revertido. Confirmado por
    // grep que a EstimatedPosition mais dispersa não era consumida em nenhum lugar da
    // reação pessoal (RegisterPersonalThreat não recebe posição; o roteamento em
    // EnemyDecisionClass e o espalhamento em SAINBotSuppressClass usam
    // Enemy.SuppressionTarget/LastKnownPosition, alimentados pela dispersão normal) — só
    // degradava Bot.Memory.SetUnderFire e Squad.AddPointToSearch pra TODOS os usos,
    // fora do escopo deste item (01-spec.md, Fora de escopo: balanceamento de percepção).
    public void ReactToBulletFlyBy(AISoundData sound, float FlyByDistance)
    {
        bool underFire = FlyByDistance <= SAINPlugin.LoadedPreset.GlobalSettings.Mind.MaxUnderFireDistance;
        if (SoundInput.IsIgnoringSounds(underFire))
        {
            return;
        }

        Vector3 EstimatedPosition = Dispersion.CalcRandomizedPosition(sound, 1f);
        ReactToBulletFlyBy(sound, FlyByDistance, EstimatedPosition, underFire);
        OnEnemySoundHeard?.Invoke(sound, sound.Enemy);
    }

    public void ReactToHeardSound(AISoundData sound)
    {
        Vector3 EstimatedPosition;
        if (Analysis.CheckIfSoundHeard(sound))
        {
            if (sound.IsGunShot && !ShallChaseGunshot(sound.PlayerDistance))
            {
                return;
            }
            EstimatedPosition = Dispersion.CalcRandomizedPosition(sound, 1f);
            // ref: reação pessoal a tiro sem confirmação visual (01-spec.md §10) — tiro
            // audível e perto o bastante conta como "ameaça pessoal" (mesmo raio
            // PersonalThreatFlyByDistance do caso de trajetória, review PA-02-02: raio
            // PRÓPRIO deste item, independente do MaxUnderFireDistance nativo).
            if (
                sound.IsGunShot
                && !sound.Enemy.Seen
                && sound.PlayerDistance <= Bot.Info.PersonalitySettings.General.PersonalThreatFlyByDistance
            )
            {
                sound.Enemy.Status.RegisterPersonalThreat();
            }
            Bot.Squad.SquadInfo?.AddPointToSearch(sound.Enemy, EstimatedPosition, sound, Bot);
            CheckCalcGoal();
            OnEnemySoundHeard?.Invoke(sound, sound.Enemy);
        }
    }

    private bool ShallChaseGunshot(float Distance)
    {
        var searchSettings = Bot.Info.PersonalitySettings.Search;
        if (searchSettings.WillChaseDistantGunshots)
        {
            return true;
        }
        if (Distance > searchSettings.AudioStraightDistanceToIgnore)
        {
            return false;
        }
        return true;
    }

    private void ReactToBulletFlyBy(AISoundData sound, float ProjectionPointDistance, Vector3 EstimatedPosition, bool UnderFire)
    {
        Enemy enemy = sound.Enemy;
        if (UnderFire)
        {
            BotOwner?.HearingSensor?.OnEnemySounHearded?.Invoke(EstimatedPosition, sound.PlayerDistance, sound.SoundType.Convert());
            Bot.Memory.SetUnderFire(enemy, EstimatedPosition);
            enemy.SetEnemyAsSniper(enemy.RealDistance > Bot.Info.PersonalitySettings.General.ENEMYSNIPER_DISTANCE);
        }
        // ref: reação pessoal a tiro sem confirmação visual (01-spec.md §10) — raio
        // PRÓPRIO deste item (review PA-02-02), independente do MaxUnderFireDistance
        // nativo usado acima em "UnderFire" (que fica intocado pros outros consumidores).
        if (!enemy.Seen && ProjectionPointDistance <= Bot.Info.PersonalitySettings.General.PersonalThreatFlyByDistance)
        {
            enemy.Status.RegisterPersonalThreat();
        }
        Bot.Suppression.CheckAddSuppression(enemy, ProjectionPointDistance);
        enemy.Status.RegisterEnemyFlyBy();
        Bot.Squad.SquadInfo?.AddPointToSearch(enemy, EstimatedPosition, sound, Bot);
        CheckCalcGoal();
    }

    private void CheckCalcGoal()
    {
        //if (BotOwner.Memory.GoalEnemy == null || Bot.GoalEnemy?.IsVisible != true)
        //{
        //    try
        //    {
        //        BotOwner.BotsGroup.CalcGoalForBot(BotOwner);
        //    }
        //    catch { /* Gotta love eft code throwing errors randomly */ }
        //}
    }
}
