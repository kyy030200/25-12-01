using GameBattleDefine;
using UnityEngine;

[CreateAssetMenu(menuName = "Wishlist/CharacterData", fileName = "CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Basic Info")]
    public string characterName;
    public Sprite portrait;

    [Header("Combat Role")]
    public Position position = Position.Front;          // Front / Back / Support
    public Strategy defaultTactic = Strategy.Default;    // Rush, Survive, Guard ...

    [Header("Prefab")]
    [Tooltip("BattleCharacter가 붙어있는 전투 프리팹")]
    public BattleCharacter battlePrefab;

    // ========== Stats ==========
    [Header("Core Stats")]
    public int hpMin = 150;
    public int hpMax = 400;

    public int atkMin = 20;
    public int atkMax = 80;

    public int defMin = 5;
    public int defMax = 40;

    [Header("Movement / Range")]
    public float movMin = 3f;
    public float movMax = 6f;

    [Tooltip("기본 공격 사거리")]
    public float attackRange = 1.5f;

    [Tooltip("기본 공격 간격(초)")]
    public float baseAttackInterval = 1.5f;

    // ========== Stat Points ==========
    [Header("Stat Points (0 ~ 99)")]
    [Range(0, 99)] public int pointHP;
    [Range(0, 99)] public int pointATK;
    [Range(0, 99)] public int pointDEF;
    [Range(0, 99)] public int pointMOV;
    [Range(0, 99)] public int pointSPD;   // 공격속도 옵션
}
    