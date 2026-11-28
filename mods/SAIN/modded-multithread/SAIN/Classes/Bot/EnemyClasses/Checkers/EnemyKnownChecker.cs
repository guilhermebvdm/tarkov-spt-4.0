using SAIN.SAINComponent.Classes.EnemyClasses;
using UnityEngine;

namespace SAIN.Components.BotComponentSpace.Classes.EnemyClasses;

public class EnemyKnownChecker(EnemyData enemyData)
{
    private readonly Enemy Enemy = enemyData.Enemy;

    public void Init(BotComponent bot)
    {
        bot.BotActivation.BotActiveToggle.OnToggle += BotStateChanged;
    }

    public void TickEnemy(float currentTime, float forgetEnemyTime, bool botSearching)
    {
        bool enemyKnown = ShallKnowEnemy(currentTime, forgetEnemyTime, botSearching);
        SetEnemyKnown(enemyKnown, currentTime);
    }

    public void Dispose(BotComponent bot)
    {
        bot.BotActivation.BotActiveToggle.OnToggle -= BotStateChanged;
    }

    private void BotStateChanged(bool botActive)
    {
        if (!botActive)
        {
            SetEnemyKnown(false, Time.time);
        }
    }

    public void SetEnemyKnown(bool enemyKnown, float currentTime)
    {
        Enemy.Events.OnEnemyKnownChanged.CheckToggle(enemyKnown, currentTime);
    }

    private bool ShallKnowEnemy(float currentTime, float forgetEnemyTime, bool searching)
    {
        if (!Enemy.IsEnemyActive(Enemy))
        {
            return false;
        }

        var places = Enemy.KnownPlaces;
        if (places.LastKnownPlace == null)
        {
            //if (Enemy.EnemyKnown)
            //    Logger.LogDebug("enemy null lastknown");
            return false;
        }

        float timeSinceUpdate = currentTime - places.TimeLastKnownUpdated;

        //if (Enemy.EnemyKnown && Enemy.EnemyPlayer.IsYourPlayer)
        //    Logger.LogDebug($"timesince update [{timeSinceUpdate}]");

        if (timeSinceUpdate > LAST_KNOWN_TIME_UPDATE_UPPER_LIMIT)
        {
            //if (Enemy.EnemyKnown)
            //    Logger.LogDebug("enemy forgotten becuz update too long");

            return false;
        }

        // ref: desengajamento por RECÊNCIA (não pelos booleanos permanentes Seen/ShotAtMe/
        // ShotMe, que uma vez true nunca voltam a false) — senão dois bots que tiveram um
        // contato real breve e seguem só se metralhando via ShotAtMe/ShotMe nunca
        // desengajariam, que é justamente o cenário central do bug relatado (01-spec.md).
        // ref: CR-01-01 — inclui Heard/TimeSinceHeard; sem isso, um inimigo conhecido só
        // por som (nunca visto, nunca atingiu/foi atingido) era esquecido mesmo com um
        // som ouvido há uma fração de segundo, quebrando busca por som pré-existente e a
        // própria reação nova do §10 (disparada justamente por som, sem Seen/ShotAtMe/ShotMe).
        float disengageTime = Enemy.Bot.Info.PersonalitySettings.General.DisengageWithoutContactTime;
        var status = Enemy.Status;
        bool noRecentPersonalSignal =
            !Enemy.IsVisible
            && (!Enemy.Seen || Enemy.TimeSinceSeen > disengageTime)
            && (!Enemy.Heard || Enemy.TimeSinceHeard > disengageTime)
            && (!status.ShotAtMe || currentTime - status.TimeLastShotAtMe > disengageTime)
            && (!status.ShotMe || currentTime - status.TimeLastShotMe > disengageTime);
        if (noRecentPersonalSignal && places.TimeSinceSquadPositionUpdated > disengageTime)
        {
            return false;
        }

        if (timeSinceUpdate <= forgetEnemyTime)
        {
            return true;
        }

        if (searching && BotIsSearchingForMe())
        {
            return true;
        }

        //if (Enemy.EnemyKnown)
        //    Logger.LogDebug($"enemy forgotten. timesinceupdate: {timeSinceUpdate} forgetenemytime: {Bot.Info.ForgetEnemyTime}");

        return false;
    }

    private const float LAST_KNOWN_TIME_UPDATE_UPPER_LIMIT = 400f;

    public bool BotIsSearchingForMe()
    {
        if (Enemy.Events.OnSearch.Value)
        {
            return !Enemy.KnownPlaces.SearchedAllKnownLocations;
        }
        return false;
    }
}
