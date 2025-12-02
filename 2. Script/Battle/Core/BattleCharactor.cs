using GameBattleDefine;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BattleCharacter : MonoBehaviour
{
    [Header("기본 데이터")]
    public CharacterData data;          // 원본 데이터(ScriptableObject)
    public Side side;                   // Player / Enemy

    [Header("전투 스탯(최종)")]
    public FinalStats stats;            // StatBuilder로 계산된 값

    [Header("현재 상태")]
    public int currentHP;
    public float currentSP;
    public float maxSP = 100f;

    // HP 기반으로 죽음 여부 조회 (외부에 공개)
    public bool IsDead => currentHP <= 0;
    public Animator anim;

    // 한 번만 죽음 처리하기 위한 내부 플래그
    private bool _isDeadHandled = false;

    [Header("이벤트")]
    public System.Action<BattleCharacter> OnDeath;
    public System.Action<int, int> OnHpChanged;        // (현재 HP, 최대 HP)
    public System.Action<float, float> OnSpChanged;    // (현재 SP, 최대 SP)

    [Header("플로팅 텍스트 위치")]
    public float floatingTextOffsetY = 0.7f;           // 머리 위 높이 조절용
    public Vector3 GetFloatingTextPosition()
        => transform.position + Vector3.up * floatingTextOffsetY;

    [Header("전략/포지션")]
    public Position Position => data != null ? data.position : Position.Front;
    public Strategy overrideTactic = Strategy.Default;

    public Strategy CurrentTactic
    {
        get
        {
            if (overrideTactic != Strategy.Default)
                return overrideTactic;
            if (data != null)
                return data.defaultTactic;
            return Strategy.Default;
        }
    }

    [Header("전적/누적 수치")]
    public int totalDamageDealt = 0;
    public int totalHealDone = 0;
    public int kill = 0;

    private BattleCharacter lastAttacker;

    // ========================= 초기화 =========================

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void Init(CharacterData characterData, Side side)
    {
        this.data = characterData;
        this.side = side;

        if (data == null)
        {
            Debug.LogError($"{name} : Init() 호출했는데 CharacterData가 null입니다.");
            return;
        }

        stats = StatBuilder.Build(data);
        currentHP = stats.maxHP;
        currentSP = maxSP;
        _isDeadHandled = false;

        Debug.Log($"[BC] {name} Init HP={currentHP}, ATK={stats.attack}, " +
                  $"Range(raw={data.attackRange}, final={stats.attackRange})");

        OnHpChanged?.Invoke(currentHP, stats.maxHP);
        OnSpChanged?.Invoke(currentSP, maxSP);
    }

    private void Start()
    {
        // 에디터에서 씬에 직접 올려놓고 Init 안 불렀을 때 대비
        if (data != null && stats.maxHP <= 0)
        {
            stats = StatBuilder.Build(data);
            currentHP = stats.maxHP;
            currentSP = maxSP;
            _isDeadHandled = false;

            Debug.LogWarning($"[BC] {name} Start에서 강제 Init 수행");

            OnHpChanged?.Invoke(currentHP, stats.maxHP);
            OnSpChanged?.Invoke(currentSP, maxSP);
        }
    }

    // ========================= 상태 조회 =========================

    public float GetHpPercent()
    {
        return stats.maxHP > 0 ? (float)currentHP / stats.maxHP : 0f;
    }

    // ========================= 데미지 / 힐 / SP =========================

    public void TakeDamage(int amount, BattleCharacter from = null)
    {
        // 이미 죽음 처리된 애면 더 이상 맞지 않음
        if (_isDeadHandled) return;

        int dmg = Mathf.Max(1, amount);

        // 누적 딜/킬용 기록
        if (from != null)
        {
            from.totalDamageDealt += dmg;
            lastAttacker = from;
        }

        currentHP = Mathf.Max(0, currentHP - dmg);

        // 머리 위 데미지 텍스트
        if (FloatingTextManager.Instance != null)
        {
            FloatingTextManager.Instance.ShowDamage(dmg, GetFloatingTextPosition());
        }

        OnHpChanged?.Invoke(currentHP, stats.maxHP);

        if (currentHP <= 0)
        {
            HandleDeath();
        }
    }

    public void Heal(int amount)
    {
        if (_isDeadHandled) return;

        int heal = Mathf.Max(1, amount);
        int before = currentHP;
        currentHP = Mathf.Min(stats.maxHP, currentHP + heal);
        int realHeal = currentHP - before;

        if (realHeal > 0)
        {
            totalHealDone += realHeal;

            // 머리 위 힐 숫자
            if (FloatingTextManager.Instance != null)
            {
                FloatingTextManager.Instance.ShowHeal(realHeal, GetFloatingTextPosition());
            }

            OnHpChanged?.Invoke(currentHP, stats.maxHP);
        }
    }

    public void SpendSP(float amount)
    {
        currentSP = Mathf.Max(0f, currentSP - amount);
        OnSpChanged?.Invoke(currentSP, maxSP);
    }

    public void GainSP(float amount)
    {
        currentSP = Mathf.Min(maxSP, currentSP + amount);
        OnSpChanged?.Invoke(currentSP, maxSP);
    }

    // ========================= 사망 처리 =========================

    private void HandleDeath()
    {
        if (_isDeadHandled) return;
        _isDeadHandled = true;

        currentHP = 0;

        Debug.Log($"[BC] {name} DIED (HP 0)");

        if (lastAttacker != null)
            lastAttacker.kill++;

        OnDeath?.Invoke(this);

        if (BattleManager._instance != null)
            BattleManager._instance.OnCharacterDied(this);

        PlayDeadAnim();

        // 콜라이더 비활성
        var col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        // 리지드바디 정지
        var rb = GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    // 필요하면 외부에서 직접 Die() 호출할 수 있게 래핑 (미사용이면 지워도 됨)
    private void Die()
    {
        HandleDeath();
    }

    // ========================= 애니메이션 제어 =========================

    public void SetMoving(bool moving)
    {
        if (anim == null || _isDeadHandled) return;

        anim.SetBool("isMoving", moving);
        anim.SetBool("isDead", false);

        // AniState 사용 시: 0=Idle, 1=Run
        anim.SetInteger("AniState", moving ? 1 : 0);
    }

    public void PlayAttackAnim()
    {
        if (anim == null || _isDeadHandled) return;
        
        anim.SetBool("isMoving", false);
        anim.SetBool("isDead", false);
        anim.ResetTrigger("attack");
        anim.SetTrigger("attack");       
        anim.SetInteger("AniState", 2);
    }

    public void PlayDeadAnim()
    {
        if (anim == null) return;

        // Dead 상태 고정
        anim.SetBool("isMoving", false);
        anim.SetBool("isDead", true);
        anim.ResetTrigger("attack");

        // AniState 3 = Dead (사용 중이면)
        anim.SetInteger("AniState", 3);
    }

    /// <summary>
    /// 결과창 뜨기 전에, 살아있는 캐릭터를 전부 Idle 자세로 정리할 때 호출
    /// </summary>
    public void ForceIdleEndPose()
    {
        if (anim == null) return;
        if (_isDeadHandled) return;   // 죽은 애는 건드리지 않음

        // 트리거 정리
        anim.ResetTrigger("attack");

        // 이동/사망 상태 해제
        anim.SetBool("isMoving", false);
        anim.SetBool("isDead", false);

        // AniState 0 = Idle
        anim.SetInteger("AniState", 0);
        // 상태머신 조건에 따라 Idle로 자연스럽게 복귀
    }
}
