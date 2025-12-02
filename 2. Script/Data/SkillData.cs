using UnityEngine;
using GameBattleDefine;

[CreateAssetMenu(menuName = "Battle/SkillData")]

public class SkillData : ScriptableObject
{
    [Header("기본 정보")]
    public string skillName;
    [TextArea] public string description;
    public Sprite icon;

    public SkillKind kind;          // 단일타격 / 힐 / 버프 / 광역 등
    public bool isUltimate;         // 궁극기인지 여부

    [Header("수치")]
    public float powerMultiplier = 1.0f;  // 공격력 계수, 힐 계수 등
    public float cooldown = 5f;
    public float castRangeBonus = 0f;

    [Header("이동/넉백 옵션(선택)")]
    public bool hasDash;
    public float dashDistance;
    public float dashDuration;

    public bool knockback;
    public float knockbackDistance;

    // 필요해지면 상태이상, 버프 지속시간 등도 여기 추가
}

