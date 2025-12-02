using UnityEngine;

public class MovementController : MonoBehaviour
{
    private BattleCharacter bc;

    [Header("겹침 방지 (아군끼리만)")]
    public float separationRadius = 0.8f;
    public float separationForce = 1.5f;

    public bool isMoving { get; private set; }

    [Header("애니메이션용 이동 속도 임계값")]
    public float animMoveSpeedThreshold = 2f;   // 너무 작으면 슬라이드처럼 보일 수 있음

    private float _baseScaleX;   // 스폰 시 기준 방향(플레이어/적 구분)

    private void Awake()
    {
        bc = GetComponent<BattleCharacter>();
        _baseScaleX = transform.localScale.x;
    }

    public void Move(Vector2 dir)
    {
        Vector2 beforePos = transform.position;
        Vector2 pos = beforePos;

        // 1) AI 이동 (목표 방향 이동)
        if (dir.sqrMagnitude > 0.001f)
        {
            dir.Normalize();
            pos += dir * bc.stats.moveSpeed * Time.deltaTime;
        }

        // 2) 아군끼리만 Separation (밀어내기)
        Vector2 sep = GetSeparationOffset(pos);
        pos += sep * Time.deltaTime;

        // 3) 맵 범위 제한
        if (StageMap._instance != null)
            pos = StageMap._instance.ClampPosition(pos);

        // 4) 최종 위치 적용
        transform.position = pos;

        // 5) 실제 이동 거리 기반으로 isMoving 계산
        Vector2 delta = (Vector2)transform.position - beforePos;
        float speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);

        bool movingNow = speed > animMoveSpeedThreshold;

        isMoving = movingNow;
        bc.SetMoving(movingNow);

        // 6) ★ 이동 방향에 따라 좌우 반전
        //    - _baseScaleX는 스폰 시 세팅된 기본 방향(플레이어/적) 유지
        if (dir.x > 0.05f)
        {
            var s = transform.localScale;
            s.x = Mathf.Abs(_baseScaleX);   // 오른쪽
            transform.localScale = s;
        }
        else if (dir.x < -0.05f)
        {
            var s = transform.localScale;
            s.x = -Mathf.Abs(_baseScaleX);  // 왼쪽
            transform.localScale = s;
        }
    }

    private Vector2 GetSeparationOffset(Vector2 currentPos)
    {
        Vector2 force = Vector2.zero;
        var all = FindObjectsByType<BattleCharacter>(FindObjectsSortMode.None);

        foreach (var other in all)
        {
            if (other == bc) continue;
            if (other.side != bc.side) continue; // 아군끼리만

            Vector2 diff = currentPos - (Vector2)other.transform.position;
            float dist = diff.magnitude;
            if (dist > separationRadius) continue;

            Vector2 dir = (dist < 0.001f)
                ? Random.insideUnitCircle.normalized
                : diff.normalized;

            float push = (separationRadius - dist) / separationRadius;
            force += dir * push * separationForce;
        }

        return force;
    }

    public void StopMove()
    {
        isMoving = false;
        // 애니메이션도 확실히 정지
        if (bc != null)
            bc.SetMoving(false);
    }
}
