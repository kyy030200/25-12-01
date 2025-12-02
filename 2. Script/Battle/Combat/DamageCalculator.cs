using UnityEngine;

public static class DamageCalculator
{
    /// <summary>
    /// 단순 기본 공격 데미지 계산
    /// (공격력 × power) × 방어력 감소
    /// </summary>
    public static int CalculateDamage(FinalStats attacker, FinalStats defender, float power = 1f)
    {        

        // 1) 공격력 × 계수 (기본 공격이면 power = 1)
        float raw = attacker.attack * power;

        // 2) 방어력에 따른 감소
        //    DEF 0   → 100 / 100 = 1.0배
        //    DEF 50  → 100 / 150 ≈ 0.66배
        //    DEF 100 → 100 / 200 = 0.5배
        float defFactor = 100f / (100f + Mathf.Max(0f, defender.defense));
        float afterDef = raw * defFactor;

        // 3) 최소 데미지 1 보장
        int final = Mathf.Max(1, Mathf.RoundToInt(afterDef));
        return final;
    }
}
