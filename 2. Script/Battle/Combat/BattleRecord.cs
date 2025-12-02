using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterResult
{
    public string name;
    public Sprite portrait;

    public int kill;
    public int death;
    public int assist;

    public int totalDamage;
    public int totalHeal;

    public float lastHpPercent;   // 전투 종료 시 남은 체력 (0~1)
    public bool isAlive;
}

[Serializable]
public class BattleRecord
{
    public bool isPlayerWin;
    public string stageId;
    public string timestamp;

    public List<CharacterResult> playerResults = new();
    public List<CharacterResult> enemyResults = new();

    // 우세 그래프 (0~1, 0.5가 균형)
    public List<float> advantageTimeline = new();

    // 보상
    public int rewardGold;
    public int rewardExp;
}
