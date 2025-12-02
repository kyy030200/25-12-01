using UnityEngine;

public struct FinalStats
{
    public int maxHP;
    public int attack;
    public int defense;
    public float moveSpeed;

    public float attackInterval;
    public float attackRange;
}
    /// <summary>
    /// 기획서 공식대로 CharacterData + 포인트를 기반으로 최종 스탯 계산
    /// </summary>
    public static class StatBuilder
    {
        /// <summary>
        /// CharacterData + 스탯포인트 기반으로 실제 전투에서 사용할 최종 스탯 생성
        /// </summary>
        public static FinalStats Build(CharacterData data)
        {
            FinalStats stats = new FinalStats();

            // ---------------------------
            // 1) HP
            // ---------------------------
            int hpRange = data.hpMax - data.hpMin;
            stats.maxHP = Mathf.RoundToInt(data.hpMin + data.pointHP * (hpRange / 99f));

            // ---------------------------
            // 2) ATK
            // ---------------------------
            int atkRange = data.atkMax - data.atkMin;
            stats.attack = Mathf.RoundToInt(data.atkMin + data.pointATK * (atkRange / 99f));

            // ---------------------------
            // 3) DEF
            // ---------------------------
            int defRange = data.defMax - data.defMin;
            stats.defense = Mathf.RoundToInt(data.defMin + data.pointDEF * (defRange / 99f));

            // ---------------------------
            // 4) 이동속도
            // ---------------------------
            float movRange = data.movMax - data.movMin;
            stats.moveSpeed = data.movMin + data.pointMOV * (movRange / 99f);

            // ---------------------------
            // 5) 공격 간격 계산
            // baseAttackInterval / (속도배율)
            // 속도배율: 기본 1 + SPD포인트 비례 증가
            // ---------------------------
            float atkSpeedMultiplier = 1f + (data.pointSPD / 99f) * 1.5f;
            stats.attackInterval = data.baseAttackInterval / atkSpeedMultiplier;

        stats.attackRange = data.attackRange;

        return stats;
        }
    }

