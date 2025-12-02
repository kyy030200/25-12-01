using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class BattleResultPanel : MonoBehaviour
{
    [Header("Root Panel")]
    public GameObject root;                 // 결과창 전체 패널

    [Header("상단 승/패 텍스트")]
    public TextMeshProUGUI titleText;       // "승리!" / "패배" / "무승부"

    [Header("MVP 영역")]
    public TextMeshProUGUI mvpTitleText;    // "Mvp" 고정 텍스트(옵션)
    public Image mvpPortrait;               // MVP 초상화
    public TextMeshProUGUI mvpNameText;     // MVP 이름
    public TextMeshProUGUI mvpDetailText;   // "딜 xxx / 힐 xxx / 체력 yy%" 등

    [Header("그래프 영역 (옵션)")]
    public Image graphAreaImage;            // 중앙 큰 흰 박스 (지금은 안 쓰고 그냥 배경만)

    [Header("좌우 결과 슬롯 (3개 고정)")]
    public ResultEntryUI[] playerSlots;     // 왼쪽 3칸
    public ResultEntryUI[] enemySlots;      // 오른쪽 3칸

    [Header("보상")]
    public TextMeshProUGUI rewardGoldText;  // Reward 숫자

    [Header("버튼들")]
    public Button replayButton;             // ReGame → 픽씬
    public Button lobbyButton;              // Lobby → 로비씬
    public Button nextButton;               // Next Game → 다음전투(지금은 픽씬)

    [Header("씬 이름")]
    public string pickSceneName = "PickScene";
    public string lobbySceneName = "LobbyScene";

    private BattleRecord currentRecord;

    private void Awake()
    {
        if (root != null)
            root.SetActive(false);

        if (replayButton != null)
            replayButton.onClick.AddListener(OnClickReplay);

        if (lobbyButton != null)
            lobbyButton.onClick.AddListener(OnClickLobby);

        if (nextButton != null)
            nextButton.onClick.AddListener(OnClickNextGame);
    }

    public void Show(BattleRecord rec)
    {
        currentRecord = rec;

        if (root != null)
            root.SetActive(true);

        // ─── 승/패 텍스트 ───
        if (titleText != null)
        {
            if (rec.isPlayerWin)
            {
                titleText.text = "승리!";
                titleText.color = new Color(0.4f, 0.85f, 1f); // 파란 승리색
            }
            else
            {
                titleText.text = "패배";
                titleText.color = new Color(1f, 0.5f, 0.5f); // 붉은 패배색
            }
        }

        // ─── MVP 계산 및 표시 ───
        CharacterResult mvp = FindMVP(rec);

        if (mvp != null)
        {
            if (mvpPortrait != null)
            {
                mvpPortrait.sprite = mvp.portrait;
                mvpPortrait.enabled = (mvp.portrait != null);
            }

            if (mvpNameText != null)
                mvpNameText.text = mvp.name;

            if (mvpDetailText != null)
            {
                int hpRate = Mathf.RoundToInt(mvp.lastHpPercent * 100f);
                mvpDetailText.text =
                    $"딜 {mvp.totalDamage} / 힐 {mvp.totalHeal} / 남은 체력 {hpRate}%";
            }
        }

        // ─── 좌우 슬롯 채우기 ───
        FillSlots(playerSlots, rec.playerResults);
        FillSlots(enemySlots, rec.enemyResults);

        // ─── 보상 ───
        if (rewardGoldText != null)
            rewardGoldText.text = $"{rec.rewardGold:n0}";
    }

    // 리스트 → 고정 3슬롯 채우기
    private void FillSlots(ResultEntryUI[] slots, System.Collections.Generic.List<CharacterResult> results)
    {
        if (slots == null) return;

        // 1) 우선 전부 숨겨두기
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
                slots[i].Hide();
        }

        if (results == null) return;

        // 2) 존재하는 캐릭터 수만큼 순서대로 채우기
        int count = Mathf.Min(slots.Length, results.Count);
        for (int i = 0; i < count; i++)
        {
            if (slots[i] == null) continue;

            slots[i].Show();
            slots[i].Set(results[i]);
        }
    }

    // MVP 점수 계산 (딜 + 힐 + 남은체력 + Kill 가중치)
    private CharacterResult FindMVP(BattleRecord rec)
    {
        CharacterResult best = null;
        float bestScore = float.MinValue;

        void CheckList(System.Collections.Generic.List<CharacterResult> list, bool playerSide)
        {
            if (list == null) return;

            foreach (var r in list)
            {
                float score =
                    r.totalDamage +
                    r.totalHeal * 0.5f +
                    r.lastHpPercent * 100f +
                    r.kill * 50f;

                if (!playerSide) score *= 0.95f; // 적은 살짝 패널티

                if (score > bestScore)
                {
                    bestScore = score;
                    best = r;
                }
            }
        }

        CheckList(rec.playerResults, true);
        CheckList(rec.enemyResults, false);

        return best;
    }

    // ─── 버튼 콜백 ───

    private void OnClickReplay()
    {
        // 리게임: 같은 구조로 다시 픽씬으로
        SceneManager.LoadScene(pickSceneName);
    }

    private void OnClickLobby()
    {
        SceneManager.LoadScene(lobbySceneName);
    }

    private void OnClickNextGame()
    {
        // 실제로는 다음 스테이지 선택 후 픽씬으로 가는 등 로직 확장 가능
        SceneManager.LoadScene(pickSceneName);
    }
}
