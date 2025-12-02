using GameBattleDefine;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public static BattleManager _instance { get; private set; }

    [Header("씬에 배치된 전투 캐릭터들")]
    public BattleCharacter[] playerCharactersInScene;
    public BattleCharacter[] enemyCharactersInScene;

    [Header("스폰 포인트 (씬에 직접 배치)")]
    public Transform[] playerSpawnPoints;   // 왼쪽 3칸
    public Transform[] enemySpawnPoints;    // 오른쪽 3칸

    [Header("좌우 UI 카드 슬롯")]
    public UnitCardUI[] playerCards; // 왼쪽 3칸
    public UnitCardUI[] enemyCards;  // 오른쪽 3칸

    [Header("팀 배치 설정")]
    [SerializeField] private float teamXOffset = 8f;   // 좌/우 거리
    [SerializeField] private float rowGap = 3f;        // 위/아래 간격

    [Header("UI")]
    public TextMeshProUGUI battleLogText;     // 작은 로그
    public TextMeshProUGUI battleResultText;  // 승/패 크게 표시

    [Header("결과패널")]
    public BattleResultPanel resultPanel;

    private BattleCharacter _lastDeadCharacter;

    [Header("우세 그래프 샘플링")]
    public float advantageSampleInterval = 1f;
    private float advantageSampleTimer = 0f;
    private List<float> advantageTimeline = new List<float>();

    private bool _isFinishingSequence = false;  // 막타 연출 중
    private bool _isBattleEnded = false;        // 결과창까지 끝

    private readonly System.Collections.Generic.Queue<string> _logQueue =
    new System.Collections.Generic.Queue<string>();
    public int maxLogLines = 6;



    public BattleState State { get; private set; } = BattleState.Ready;

    private void Awake()
    {
        Debug.Log("[BM] Awake 호출");
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        BattleHistory.Load();
    }

    private void Start()
    {
        Debug.Log("[BM] Start() 호출");

        // 1) 픽씬에서 넘어온 데이터가 있으면 그걸로 스폰
        if (BattlePickContext.playerCharacters != null &&
            BattlePickContext.playerCharacters.Length > 0)
        {
            Debug.Log("[BM] BattlePickContext에서 팀 생성");
            SpawnFromPickContext();
        }
        else
        {
            // 2) 없으면, 씬에 미리 배치된 BattleCharacter들로 팀 구성 (에디터 테스트용)
            Debug.Log("[BM] 씬에 있는 BattleCharacter로 팀 생성 (에디터 테스트)");
            BuildTeamsFromScene();
        }

        BindAllCards();

        LogTeam("[BM] PlayerTeam", playerCharactersInScene);
        LogTeam("[BM] EnemyTeam", enemyCharactersInScene);

        if (battleLogText != null)
            battleLogText.text = "Battle Start!";

        if (battleResultText != null)
            battleResultText.text = "";
       

        StartBattle();
    }

    private void Update()
    {
        if (State != BattleState.Fighting) return;
        if (_isFinishingSequence || _isBattleEnded) return;

        CheckBattleEnd();
    }

   
    private void UpdateAdvantageTimeline()
    {
        advantageSampleTimer += Time.deltaTime;
        if (advantageSampleTimer < advantageSampleInterval) return;
        advantageSampleTimer = 0f;

        float playerHp = 0f;
        float enemyHp = 0f;

        if (playerCharactersInScene != null)
        {
            foreach (var bc in playerCharactersInScene)
                if (bc != null && !bc.IsDead)
                    playerHp += bc.currentHP;
        }

        if (enemyCharactersInScene != null)
        {
            foreach (var bc in enemyCharactersInScene)
                if (bc != null && !bc.IsDead)
                    enemyHp += bc.currentHP;
        }

        float total = playerHp + enemyHp;
        float advantage = (total > 0f) ? (playerHp / total) : 0.5f;

        advantageTimeline.Add(advantage);
    }


    // 캐릭터 스폰/배치가 끝난 뒤 UI랑 묶어줄 함수
    public void BindAllCards()
    {
        // 플레이어
        for (int i = 0; i < playerCards.Length; i++)
        {
            BattleCharacter bc = null;
            if (playerCharactersInScene != null &&
                i < playerCharactersInScene.Length)
            {
                bc = playerCharactersInScene[i];
            }

            if (playerCards[i] != null)
                playerCards[i].Bind(bc);
        }

        // 적
        for (int i = 0; i < enemyCards.Length; i++)
        {
            BattleCharacter bc = null;
            if (enemyCharactersInScene != null &&
                i < enemyCharactersInScene.Length)
            {
                bc = enemyCharactersInScene[i];
            }

            if (enemyCards[i] != null)
                enemyCards[i].Bind(bc);
        }
    }

    // ───────────────── 팀 구성 관련 ─────────────────

    private void LogTeam(string label, BattleCharacter[] team)
    {
        if (team == null)
        {
            Debug.Log($"{label} = null");
            return;
        }

        string msg = $"{label} ({team.Length}) : ";
        for (int i = 0; i < team.Length; i++)
        {
            msg += team[i] ? team[i].name + ", " : "null, ";
        }
        Debug.Log(msg);
    }

    /// <summary>
    /// PickScene에서 넘긴 BattlePickContext 기반으로 양 팀 스폰
    /// </summary>
    private void SpawnFromPickContext()
    {
        var playerList = new List<BattleCharacter>();
        var enemyList = new List<BattleCharacter>();

        // 플레이어 팀
        if (BattlePickContext.playerCharacters != null)
        {
            int idx = 0;
            foreach (var cd in BattlePickContext.playerCharacters)
            {
                if (cd == null) continue;
                var bc = SpawnOne(cd, Side.Player, idx);
                ApplyStrategyToBattleCharacter(bc, Side.Player, idx); // 나중에 전략 쓰고 싶으면 여기
                playerList.Add(bc);
                idx++;
            }

            BindAllCards();
        }

        // 적 팀
        if (BattlePickContext.enemyCharacters != null)
        {
            int idx = 0;
            foreach (var cd in BattlePickContext.enemyCharacters)
            {
                if (cd == null) continue;
                var bc = SpawnOne(cd, Side.Enemy, idx);
                // 적도 전략 쓸 거면 여기서 ApplyStrategyToBattleCharacter 호출하면 됨
                enemyList.Add(bc);
                idx++;
            }
        }

        playerCharactersInScene = playerList.ToArray();
        enemyCharactersInScene = enemyList.ToArray();

        Debug.Log($"[BM] SpawnFromPickContext 완료  Player:{playerCharactersInScene.Length}, Enemy:{enemyCharactersInScene.Length}");
    }

    /// <summary>
    /// 캐릭터 1명을 프리팹으로 생성해서 BattleCharacter 반환
    /// </summary>
    private BattleCharacter SpawnOne(CharacterData data, Side side, int index)
    {
        if (data == null) return null;

        BattleCharacter prefabToUse = data.battlePrefab;
        if (prefabToUse == null)
        {
            Debug.LogError($"[BM] {data.name} 의 battlePrefab 이 비어있음!");
            return null;
        }

        // 1) 스폰 포인트가 있으면 그 위치 사용
        Vector3 spawnPos;

        if (side == Side.Player &&
            playerSpawnPoints != null &&
            index < playerSpawnPoints.Length &&
            playerSpawnPoints[index] != null)
        {
            spawnPos = playerSpawnPoints[index].position;
        }
        else if (side == Side.Enemy &&
                 enemySpawnPoints != null &&
                 index < enemySpawnPoints.Length &&
                 enemySpawnPoints[index] != null)
        {
            spawnPos = enemySpawnPoints[index].position;
        }
        else
        {
            // 2) 없으면 예전 방식(GetSpawnPosition)으로 계산
            spawnPos = GetSpawnPosition(side, index);
        }

        // StageMap 있으면 한번 더 클램프
        if (StageMap._instance != null)
            spawnPos = StageMap._instance.ClampPosition(spawnPos);

        BattleCharacter bc = Instantiate(prefabToUse, spawnPos, Quaternion.identity);
        bc.Init(data, side);

        var t = bc.transform;
        var scale = t.localScale;

        if (side == Side.Player)
        {
            // 플레이어는 오른쪽(또는 왼쪽)으로 고정
            scale.x = Mathf.Abs(scale.x);      // 예: 오른쪽 보게
        }
        else if (side == Side.Enemy)
        {
            // 적은 플레이어의 반대 방향을 보게
            scale.x = -Mathf.Abs(scale.x);     // 예: 왼쪽 보게
        }

        t.localScale = scale;


        Debug.Log($"[BM] Spawn {side} idx{index} {data.characterName} at {spawnPos}");

        return bc;
    }


    /// <summary>
    /// 진영과 인덱스(0~2)에 따라 고정 위치 계산
    /// </summary>
    private Vector3 GetSpawnPosition(Side side, int index)
    {
        float centerY = 0f;
        float y = centerY;

        if (index == 0) y = centerY + rowGap;      // 위
        else if (index == 1) y = centerY;          // 가운데
        else if (index == 2) y = centerY - rowGap; // 아래

        float x = (side == Side.Player) ? -teamXOffset : teamXOffset;
        return new Vector3(x, y, 0f);
    }

    /// <summary>
    /// 에디터에서 씬에 직접 배치된 BattleCharacter들을 이용해 팀 구성 (디버그용)
    /// </summary>
    private void BuildTeamsFromScene()
    {
        var all = FindObjectsByType<BattleCharacter>(FindObjectsSortMode.None);

        List<BattleCharacter> players = new List<BattleCharacter>();
        List<BattleCharacter> enemies = new List<BattleCharacter>();

        foreach (var bc in all)
        {
            if (bc == null || bc.IsDead) continue;

            if (bc.side == Side.Player) players.Add(bc);
            else if (bc.side == Side.Enemy) enemies.Add(bc);
        }

        playerCharactersInScene = players.ToArray();
        enemyCharactersInScene = enemies.ToArray();

        Debug.Log($"[BM] BuildTeamsFromScene 완료  Player:{playerCharactersInScene.Length}, Enemy:{enemyCharactersInScene.Length}");
    }

    /// <summary>
    /// 슬롯별 Strategy를 BattleCharacter에 반영하고 싶을 때 이 함수 안에서 처리
    /// (지금은 비어 있음 – BattleCharacter에 strategy 필드/함수 생기면 여기에서 세팅)
    /// </summary>
    private void ApplyStrategyToBattleCharacter(BattleCharacter bc, Side side, int slotIndex)
    {
        if (bc == null) return;

        if (side == Side.Player &&
            BattlePickContext.playerStrategies != null &&
            slotIndex < BattlePickContext.playerStrategies.Length)
        {
            // 예시:
            // Strategy s = BattlePickContext.playerStrategies[slotIndex];
            // bc.strategy = s;          // BattleCharacter에 strategy 필드가 있다면
            // 또는 bc.SetStrategy(s);  // 메서드를 만들어서 호출
        }
    }

    // ───────────────── 전투 상태/승패 ─────────────────

    public void StartBattle()
    {
        State = BattleState.Fighting;
        Debug.Log("[BM] Battle Started");
    }

    /// <summary>
    /// BattleCharacter에서 죽을 때 호출해주면 배열에서 참조 제거
    /// </summary>
    public void OnCharacterDied(BattleCharacter bc)
    {
        if (bc == null) return;

        // ★ 마지막으로 죽은 캐릭터 저장
        _lastDeadCharacter = bc;
    }
    public void CheckBattleEnd()
    {
        bool playerAlive = false;
        bool enemyAlive = false;

        if (playerCharactersInScene != null)
        {
            foreach (var bc in playerCharactersInScene)
            {
                if (bc != null && !bc.IsDead)
                {
                    playerAlive = true;
                    break;
                }
            }
        }

        if (enemyCharactersInScene != null)
        {
            foreach (var bc in enemyCharactersInScene)
            {
                if (bc != null && !bc.IsDead)
                {
                    enemyAlive = true;
                    break;
                }
            }
        }

        // 둘 다 살아있으면 아직 끝 아님
        if (playerAlive && enemyAlive)
            return;

        // 여기 왔다는 건 한 쪽은 전멸한 상태
        if (_isFinishingSequence || _isBattleEnded)
            return;

        string title;
        string detail;

        if (playerAlive && !enemyAlive)
        {
            title = "PLAYER WIN";
            detail = "적을 전부 처치했습니다.";
        }
        else if (!playerAlive && enemyAlive)
        {
            title = "ENEMY WIN";
            detail = "아군 전원이 전투불능입니다.";
        }
        else
        {
            title = "DRAW";
            detail = "양측 모두 전원 전투불능.";
        }

        // 바로 EndBattle() 말고 마무리 연출 코루틴으로 넘김
        StartCoroutine(FinishingBlowSequence(title, detail, playerAlive, enemyAlive));
    }


    private IEnumerator FinishingBlowSequence(string title, string detail, bool playerAlive, bool enemyAlive)
    {
        _isFinishingSequence = true;
        Debug.Log("[BM] FinishingBlowSequence 시작");

        // 1) 더 이상 AI가 공격/이동 안 하도록 멈추기
        StopAllAIs();

        // 2) 카메라 연출: 마지막으로 죽은 캐릭터에게 줌
        if (BattleCameraController.Instance != null && _lastDeadCharacter != null)
        {
            BattleCameraController.Instance.FocusOnTarget(_lastDeadCharacter.transform);
        }

        // 3) 슬로우 모션 (막타 + 데드 모션을 느리게 보여주기)
        float originalTimeScale = Time.timeScale;
        Time.timeScale = 10f;  // 0.2배 느리게

        float slowDuration = 1.0f;  // 실제 시간 기준 1초 정도
        float t = 0f;
        while (t < slowDuration)
        {
            t += Time.unscaledDeltaTime;  // timeScale 영향을 안 받는 델타
            yield return null;
        }

        Time.timeScale = originalTimeScale;

        // 4) 데드모션 마지막 포즈가 좀 더 확실히 보이게 살짝 대기
        yield return new WaitForSeconds(0.3f);

        // 5) 아직 살아있는 애들은 전부 Idle 포즈로 정리
        ForceAllAliveToIdle();

        // 6) Idle 포즈가 눈에 보이도록 조금 더 대기
        yield return new WaitForSeconds(0.3f);

        // 7) 이제 진짜 배틀 종료 + 결과창
        EndBattle(title, detail, playerAlive, enemyAlive);
        _isBattleEnded = true;

        Debug.Log("[BM] FinishingBlowSequence 종료");
    }

    private void StopAllAIs()
    {
        if (playerCharactersInScene != null)
        {
            foreach (var bc in playerCharactersInScene)
            {
                if (bc == null) continue;

                var ai = bc.GetComponent<BattleAIController>();
                var mc = bc.GetComponent<MovementController>();

                if (ai != null) ai.enabled = false;
                if (mc != null) mc.StopMove();  // ↓ 아래에 만들 메서드
            }
        }

        if (enemyCharactersInScene != null)
        {
            foreach (var bc in enemyCharactersInScene)
            {
                if (bc == null) continue;

                var ai = bc.GetComponent<BattleAIController>();
                var mc = bc.GetComponent<MovementController>();

                if (ai != null) ai.enabled = false;
                if (mc != null) mc.StopMove();
            }
        }
    }

    private void ForceAllAliveToIdle()
    {
        if (playerCharactersInScene != null)
        {
            foreach (var bc in playerCharactersInScene)
            {
                if (bc == null || bc.IsDead) continue;
                bc.ForceIdleEndPose();   // ↓ BattleCharacter에 만들 메서드
            }
        }

        if (enemyCharactersInScene != null)
        {
            foreach (var bc in enemyCharactersInScene)
            {
                if (bc == null || bc.IsDead) continue;
                bc.ForceIdleEndPose();
            }
        }
    }



    private void EndBattle(string title, string detail, bool playerAlive, bool enemyAlive)
    {
        State = BattleState.Finished;

        Debug.Log($"[BM] ★★★ {title} ★★★  {detail}");

        if (battleResultText != null)
            battleResultText.text = title;

        if (battleLogText != null)
            battleLogText.text = detail;

        // BattleRecord 생성
        BattleRecord rec = BuildBattleRecord(playerAlive, enemyAlive);

        // 전적 저장
        BattleHistory.Save(rec);

        // 결과창 표시
        if (resultPanel != null)
            resultPanel.Show(rec);
    }
    private BattleRecord BuildBattleRecord(bool playerAlive, bool enemyAlive)
    {
        var rec = new BattleRecord();

        rec.isPlayerWin = playerAlive && !enemyAlive;
        rec.timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        rec.stageId = "Stage_01"; // 필요시 교체

        // 플레이어 결과
        if (playerCharactersInScene != null)
        {
            foreach (var bc in playerCharactersInScene)
            {
                if (bc == null) continue;

                var r = new CharacterResult();
                r.name = bc.data != null ? bc.data.characterName : bc.name;
                r.portrait = bc.data != null ? bc.data.portrait : null;

                r.kill = bc.kill;

                r.totalDamage = bc.totalDamageDealt;
                r.totalHeal = bc.totalHealDone;

                r.isAlive = !bc.IsDead;
                r.lastHpPercent = bc.stats.maxHP > 0
                    ? (float)bc.currentHP / bc.stats.maxHP
                    : 0f;

                rec.playerResults.Add(r);
            }
        }

        // 적 결과
        if (enemyCharactersInScene != null)
        {
            foreach (var bc in enemyCharactersInScene)
            {
                if (bc == null) continue;

                var r = new CharacterResult();
                r.name = bc.data != null ? bc.data.characterName : bc.name;
                r.portrait = bc.data != null ? bc.data.portrait : null;

                r.kill = bc.kill;
                r.totalDamage = bc.totalDamageDealt;
                r.totalHeal = bc.totalHealDone;

                r.isAlive = !bc.IsDead;
                r.lastHpPercent = bc.stats.maxHP > 0
                    ? (float)bc.currentHP / bc.stats.maxHP
                    : 0f;

                rec.enemyResults.Add(r);
            }
        }
    
    // 우세 그래프 복사
    rec.advantageTimeline = new List<float>(advantageTimeline);

        // 보상 (예시)
        rec.rewardGold = rec.isPlayerWin? 120 : 60;
        rec.rewardExp  = rec.isPlayerWin? 20  : 10;

        return rec;
    }
    public void AddBattleLog(string msg)
    {
        if (battleLogText == null) return;

        // 시간 태그는 빼고 싶으면 생략해도 됨
        string timeTag = System.DateTime.Now.ToString("HH:mm:ss");
        _logQueue.Enqueue($"[{timeTag}] {msg}");

        while (_logQueue.Count > maxLogLines)
            _logQueue.Dequeue();

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (var line in _logQueue)
            sb.AppendLine(line);

        battleLogText.text = sb.ToString();
    }



    // ───────────────── AI용 유틸 ─────────────────

    /// <summary>
    /// requester 기준으로 가장 가까운 적 찾기 (BattleCharacter의 AI에서 사용)
    /// </summary>
    public BattleCharacter GetClosestEnemy(BattleCharacter requester)
    {
        if (requester == null) return null;

        BattleCharacter[] list =
            requester.side == Side.Player ? enemyCharactersInScene : playerCharactersInScene;

        if (list == null || list.Length == 0) return null;

        BattleCharacter best = null;
        float bestDist = float.MaxValue;

        Vector2 pos = requester.transform.position;

        foreach (var bc in list)
        {
            if (bc == null || bc.IsDead) continue;

            float d = Vector2.Distance(pos, bc.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = bc;
            }
        }

        return best;
    }

}
