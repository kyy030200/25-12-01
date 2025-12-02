using UnityEngine;
using GameBattleDefine;

[RequireComponent(typeof(BattleCharacter))]
[RequireComponent(typeof(MovementController))]
public class BattleAIController : MonoBehaviour
{
    public BattleCharacter bc;
    public MovementController mc;
    public BattleCharacter target;

    [Header("공통 설정")]
    public float minRange = 0.8f; // 최소 사거리
    public float attackTimer = 0f;

    private float retargetTimer = 0f;
    public float retargetInterval = 0.3f;
    private bool isAttacking = false;

    [Header("서포터 위치 오프셋")]
    private Vector2 supportOffset;
    public float supportOffsetRadius = 1.2f;

    [Header("디버그 설정")]
    public bool enableDebugLogs = true;  // 콘솔 로그 켜기/끄기
    public bool debugMove = true;        // 이동 디버그
    public bool debugRangeGizmos = true; // 기즈모로 사거리 표시


    private void Awake()
    {
        bc = GetComponent<BattleCharacter>();
        mc = GetComponent<MovementController>();

        if (bc.Position == Position.Support)
            supportOffset = Random.insideUnitCircle.normalized * supportOffsetRadius;
    }

    private void Start()
    {
        if (enableDebugLogs)
        {
            Debug.Log($"[AI] {bc.name} Init " +
                      $"Side={bc.side}, Pos={bc.Position}, Range={bc.stats.attackRange}, MoveSpeed={bc.stats.moveSpeed}");
        }
    }

    private void Update()
    {
        if (bc.IsDead) return;
        if (BattleManager._instance == null ||
            BattleManager._instance.State != BattleState.Fighting)
            return;

        attackTimer -= Time.deltaTime;
        retargetTimer -= Time.deltaTime;

        UpdateTarget();

        // ★ 공격 중엔 이동만 멈추고, Attack 애니가 끝났는지 체크해서 자동으로 풀어준다.
        if (isAttacking)
        {
            mc.Move(Vector2.zero);   // 실제 이동 멈춤

            if (bc.anim != null)
            {
                var st = bc.anim.GetCurrentAnimatorStateInfo(0);

                // Attack 상태가 아니거나(다른 상태로 넘어갔거나),
                // Attack 한 바퀴 이상 돌았으면(노말라이즈 타임 1 이상) 공격 종료로 간주
                if (!st.IsName("Attack") || st.normalizedTime >= 0.99f)
                {
                    isAttacking = false;

                    if (enableDebugLogs)
                        Debug.Log($"[ATTACK_END_AUTO] {bc.name} state={st.fullPathHash}, normTime={st.normalizedTime:F2}");
                }
            }

            return;
        }

        // 공격 중이 아닐 때만 AI 행동
        if (bc.Position != Position.Support)
            CombatLogic();
        else
            SupportLogic();

        UpdateFlip();
    }

    private void UpdateFlip()
    {
        if (target == null) return;

        float dx = target.transform.position.x - transform.position.x;

        if (Mathf.Abs(dx) > 0.05f)
        {
            Vector3 sc = transform.localScale;
            sc.x = (dx > 0f) ? Mathf.Abs(sc.x) : -Mathf.Abs(sc.x);
            transform.localScale = sc;
        }
    }

    // ===============================
    // 근거리/원거리 판별 (사거리 기준)
    // ===============================
    private bool IsRanged()
    {
        // 사거리 3 이상이면 원거리 취급 (원하면 수치 조절)
        return bc.stats.attackRange >= 3f;
    }

    // ===============================
    // 타겟 로직
    // ===============================
    private void UpdateTarget()
    {
        if (target == null || target.IsDead)
        {
            target = BattleManager._instance.GetClosestEnemy(bc);
            retargetTimer = retargetInterval;

            if (enableDebugLogs)
            {
                Debug.Log($"[AI] {bc.name} Target Set -> {(target != null ? target.name : "NONE")}");
            }
            return;
        }

        if (retargetTimer > 0f) return;

        BattleCharacter closest = BattleManager._instance.GetClosestEnemy(bc);
        if (closest != null)
        {
            float distCurrent = Vector2.Distance(transform.position, target.transform.position);
            float distNew = Vector2.Distance(transform.position, closest.transform.position);

            if (distNew < distCurrent * 0.8f)
            {
                if (enableDebugLogs)
                    Debug.Log($"[AI] {bc.name} Retarget {target.name} -> {closest.name} ({distCurrent:F2} -> {distNew:F2})");

                target = closest;
            }
        }

        retargetTimer = retargetInterval;
    }

    // ===============================
    // 공격형 로직
    // ===============================
    private void CombatLogic()
    {
        if (target == null) return;

        float dist = Vector2.Distance(transform.position, target.transform.position);
        float range = Mathf.Max(minRange, bc.stats.attackRange);

        Move_Attacker(dist, range);
        TryBasicAttack(dist, range);
    }


    private void Move_Attacker(float dist, float range)
    {
        if (target == null)
        {
            mc.Move(Vector2.zero);
            return;
        }

        Vector2 dir = (target.transform.position - transform.position).normalized;

        // 너무 자주 방향이 바뀌지 않도록 공통 여유 구간
        const float stopEpsilon = 0.1f;

        if (IsRanged())
        {
            // ───────── 원거리 딜러 ─────────
            // 너무 가까운 구간 / 너무 먼 구간을 나눠서,
            // 그 사이면 그냥 멈춰서 쏜다.

            float near = Mathf.Max(minRange, range * 0.6f); // 이보다 안쪽이면 "너무 붙었다"
            float far = range * 0.9f;                      // 이보다 바깥이면 "너무 멀다"

            if (dist < near - stopEpsilon)
            {
                // 1) 너무 붙어버린 상황 → 살짝만 뒤로 (카이팅)
                mc.Move(-dir);
            }
            else if (dist > far + stopEpsilon)
            {
                // 2) 사거리 밖 → 앞으로 접근
                mc.Move(dir);
            }
            else
            {
                // 3) 사거리 안 + 너무 가깝지도 않은 구간 → 제자리에서 쏨
                mc.Move(Vector2.zero);
            }
        }
        else
        {
            // ───────── 근접 딜러 ─────────
            // 근딜은 "벽몰이"를 막기 위해 뒤로 빠지지 않게 한다.
            // 일정 거리 안까지는 계속 앞으로만 가고, 붙으면 멈춘다.

            float engage = range * 0.9f;  // 이 거리 안쪽이면 "붙었다"로 취급

            if (dist > engage + stopEpsilon)
            {
                // 아직 안 붙었다 → 계속 전진
                mc.Move(dir);
            }
            else
            {
                // 충분히 붙었다 → 더 이상 뒤로 물러나지 않고 제자리 유지
                mc.Move(Vector2.zero);
            }
        }
    }



    private void TryBasicAttack(float dist, float range)
    {
        // 사거리 밖이면 못 때림
        if (dist > range)
        {
            if (enableDebugLogs)
                Debug.Log($"[ATTACK_FAIL] {bc.name} -> {target.name} dist={dist:F2} > range={range:F2}");
            return;
        }

        if (attackTimer > 0f) return;
        if (isAttacking) return;  // 이미 공격 중이면 또 시작 X

        attackTimer = bc.stats.attackInterval;

        // 공격 시작
        isAttacking = true;

        // 공격 중에는 즉시 이동 멈추기
        mc.Move(Vector2.zero);
        bc.SetMoving(false);

        // 공격 모션 재생 (AniState=2, attack 트리거는 여기서 처리됨)
        bc.PlayAttackAnim();

        if (enableDebugLogs)
            Debug.Log($"[ATTACK_START] {bc.name} -> {target.name} dist={dist:F2}, range={range:F2}");
    }


    public void OnAttackHit()
    {
        // AnimationEvent에서 잘못 호출되었거나, 공격 중이 아니면 무시
        if (!isAttacking) return;
        if (bc.IsDead) { isAttacking = false; return; }
        if (target == null || target.IsDead)
        {
            isAttacking = false;
            return;
        }

        float dist = Vector2.Distance(transform.position, target.transform.position);
        float range = Mathf.Max(minRange, bc.stats.attackRange);

        // 타격 시점에 너무 멀어졌으면 미스 처리
        if (dist > range * 1.2f)
        {
            if (enableDebugLogs)
                Debug.Log($"[ATTACK_MISS] {bc.name} -> {target.name} dist={dist:F2} > {range * 1.2f:F2}");
            isAttacking = false;
            return;
        }

        int dmg = DamageCalculator.CalculateDamage(bc.stats, target.stats, 1f);
        target.TakeDamage(dmg, bc);

        if (enableDebugLogs)
            Debug.Log($"[ATTACK_HIT] {bc.name} -> {target.name} dmg={dmg}, dist={dist:F2}");

        // 여기서 바로 꺼도 되고, 위의 애니 검사에서 한 번 더 안전장치 걸려 있음
        isAttacking = false;
    }

    // ===============================
    // 서포트 로직
    // ===============================
    private void SupportLogic()
    {
        BattleCharacter ally = GetLowestHpAlly();
        if (ally == null) return;

        float dist = Vector2.Distance(transform.position, ally.transform.position);
        float range = Mathf.Max(minRange, bc.stats.attackRange * 0.8f);

        Move_Support(ally, dist, range);
        TrySupportHeal(ally, dist, range);
    }

    private void Move_Support(BattleCharacter ally, float dist, float range)
    {
        if (ally == null)
        {
            mc.Move(Vector2.zero);
            return;
        }

        // 1) 적이 너무 가까우면 적 반대 방향으로 도망
        BattleCharacter closestEnemy = BattleManager._instance.GetClosestEnemy(bc);
        if (closestEnemy != null)
        {
            float enemyDist = Vector2.Distance(transform.position, closestEnemy.transform.position);
            float safeDist = Mathf.Max(3f, range * 0.8f); // 최소 3은 띄우기

            if (enemyDist < safeDist)
            {
                Vector2 dirFromEnemy = ((Vector2)transform.position - (Vector2)closestEnemy.transform.position).normalized;
                mc.Move(dirFromEnemy);

                if (debugMove && enableDebugLogs && Time.frameCount % 15 == 0)
                {
                    Debug.Log($"[MOVE-SUPPORT-FLEE] {bc.name} enemyDist={enemyDist:F2}, safeDist={safeDist:F2}");
                }
                return;
            }
        }

        // 2) supportOffset 기준으로 아군 옆자리 유지
        Vector2 desired = (Vector2)ally.transform.position + supportOffset;
        Vector2 to = desired - (Vector2)transform.position;
        float d = to.magnitude;

        float stopDist = range * 0.7f;
        float tolerance = range * 0.3f;

        if (debugMove && enableDebugLogs && Time.frameCount % 20 == 0)
        {
            Debug.Log($"[MOVE-SUPPORT] {bc.name} d={d:F2}, stop={stopDist:F2}, range={range:F2}");
        }

        if (d > stopDist + tolerance)
            mc.Move(to.normalized * 0.7f);
        else if (d < stopDist - tolerance)
            mc.Move(-to.normalized * 0.5f);
        else
            mc.Move(Vector2.zero);
    }

    private void TrySupportHeal(BattleCharacter ally, float dist, float range)
    {
        if (dist > range) return;
        if (attackTimer > 0f) return;
        if (isAttacking) return;  // 이미 공격/힐 중이면 또 시작 X

        attackTimer = bc.stats.attackInterval;
        isAttacking = true;

        // 이동 멈추고 힐 모션
        mc.Move(Vector2.zero);
        bc.SetMoving(false);
        bc.PlayAttackAnim();   // 힐 모션 = 공격 모션 재사용

        int before = ally.currentHP;
        ally.Heal(Mathf.RoundToInt(bc.stats.attack * 0.8f));
        int realHeal = ally.currentHP - before;

        if (realHeal > 0 && enableDebugLogs)
        {
            string healerName = bc.data != null ? bc.data.characterName : bc.name;
            string allyName = ally.data != null ? ally.data.characterName : ally.name;
            Debug.Log($"[HEAL] {healerName} -> {allyName} heal={realHeal}, dist={dist:F2}, range={range:F2}");
        }

        // 힐은 애니와 상관없이 바로 끝내도 되므로 여기서 false
        isAttacking = false;
    }

    // ===============================
    // 우리 팀 중 HP% 가장 낮은 아군 찾기
    // ===============================
    private BattleCharacter GetLowestHpAlly()
    {
        BattleCharacter[] team =
            (bc.side == Side.Player)
            ? BattleManager._instance.playerCharactersInScene
            : BattleManager._instance.enemyCharactersInScene;

        BattleCharacter best = null;
        float bestRate = 1.1f;

        foreach (var m in team)
        {
            if (m == null || m.IsDead) continue;

            float r = m.GetHpPercent();
            if (r < bestRate)
            {
                bestRate = r;
                best = m;
            }
        }

        return best;
    }

    // ===============================
    // 사거리 디버그 기즈모
    // ===============================
    private void OnDrawGizmosSelected()
    {
        if (!debugRangeGizmos) return;

        if (bc == null)
            bc = GetComponent<BattleCharacter>();

        if (bc == null || bc.stats.maxHP <= 0) return;

        float range = Mathf.Max(minRange, bc.stats.attackRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
