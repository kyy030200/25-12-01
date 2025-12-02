using GameBattleDefine;
using UnityEngine;

[System.Serializable]
public class TeamSetupData
{
    public CharacterData character; // 어떤 캐릭터인지
    public Strategy strategy;        // 전략 정보
}

/// <summary>
/// 픽창 → 전투씬으로 데이터 전달하는 컨텍스트
/// </summary>
public static class BattlePickContext
{
    /// <summary>
    /// 플레이어 팀 (캐릭터 + 전략)
    /// </summary>
    public static CharacterData[] playerCharacters;

    /// <summary>
    /// 적 캐릭터 데이터 (전략은 AI가 자동 판단)
    /// </summary>
    public static CharacterData[] enemyCharacters;

    // 추가
    public static Strategy[] playerStrategies;
}
