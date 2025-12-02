using UnityEngine;
using System.Collections.Generic;
using GameBattleDefine;   // Side, Position 등을 쓰고 있다면

public static class BattleAIUtil
{
    /// <summary>
    /// caster와 같은 팀 중 HP% 가장 낮은 아군 반환
    /// </summary>
    public static BattleCharacter GetLowestHpAlly(BattleCharacter caster)
    {
        if (caster == null || BattleManager._instance == null)
            return null;

        BattleCharacter[] team =
            (caster.side == Side.Player)
            ? BattleManager._instance.playerCharactersInScene
            : BattleManager._instance.enemyCharactersInScene;

        if (team == null || team.Length == 0)
            return null;

        BattleCharacter best = null;
        float bestRate = 1.1f;

        foreach (var bc in team)
        {
            if (bc == null || bc.IsDead) continue;

            float hpRate = bc.GetHpPercent();
            if (hpRate < bestRate)
            {
                bestRate = hpRate;
                best = bc;
            }
        }

        return best;
    }
}
