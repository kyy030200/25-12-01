using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GameBattleDefine;
using TMPro;

public class PickSceneManager : MonoBehaviour
{
    [Header("Player Roster")]
    public CharacterData[] ownedCharacters;

    [Header("Stage")]
    public StageData stageData;
    public string battleSceneName = "BattleScene";

    [Header("Char List UI")]
    public Button[] charListButtons;
    public Image[] charListImages;
    public TextMeshProUGUI[] charListNames;

    [Header("MyTeam Slots")]
    public Image[] slotPortraits;
    public Text[] slotNames;

    [Header("Detail Panel")]
    public Image detailPortrait;
    public Text detailName;
    public Text hpText;
    public Text atkText;
    public Text defText;
    public Text hitText;
    public Text evaText;
    public Text spdText;
    public Text movText;
    public Text rngText;

    [Header("Stage Enemy UI")]
    public Image[] enemyPortraits;
    public Text[] enemyNames;

    [Header("Strategy UI")]
    [SerializeField] private TMP_Dropdown[] slotStrategyDropdowns;   // 슬롯별 전략 드롭다운 3개

    // 내부 상태
    private CharacterData[] selectedSlots = new CharacterData[3];
    private Strategy[] selectedStrategies = new Strategy[3];

    private CharacterData currentSelectedCandidate;
    private Dictionary<CharacterData, Image> buttonImgDict = new Dictionary<CharacterData, Image>();

    private bool isReadyToStart = false;

    private void Start()
    {
        InitCharacterListUI();
        RefreshSlotsUI();
        RefreshEnemyUI();
        ClearDetailPanel();

        InitStrategyDropdowns();
    }

    // ================================
    // 전략 드롭다운 초기화
    // ================================
    private void InitStrategyDropdowns()
    {
        if (slotStrategyDropdowns == null) return;

        for (int i = 0; i < slotStrategyDropdowns.Length; i++)
        {
            int slotIndex = i;
            TMP_Dropdown dd = slotStrategyDropdowns[i];
            if (dd == null) continue;

            dd.onValueChanged.RemoveAllListeners();
            dd.onValueChanged.AddListener(value =>
            {
                OnSlotStrategyChanged(slotIndex, value);
            });

            dd.interactable = false;
        }
    }

    private void OnSlotStrategyChanged(int slotIndex, int optionIndex)
    {
        selectedStrategies[slotIndex] = (Strategy)optionIndex;
        Debug.Log($"Slot {slotIndex} 전략 변경 → {selectedStrategies[slotIndex]}");
    }

    // ================================
    // 캐릭터 목록 초기화
    // ================================
    private void InitCharacterListUI()
    {
        buttonImgDict.Clear();

        int count = Mathf.Min(ownedCharacters.Length, charListButtons.Length);

        for (int i = 0; i < charListButtons.Length; i++)
        {
            bool valid = (i < count);
            charListButtons[i].gameObject.SetActive(valid);

            if (!valid) continue;

            CharacterData ch = ownedCharacters[i];
            Button btn = charListButtons[i];
            Image img = charListImages[i];
            TextMeshProUGUI nameLabel = charListNames[i];

            nameLabel.text = ch.characterName;
            img.sprite = ch.portrait;

            buttonImgDict[ch] = img;

            btn.onClick.RemoveAllListeners();
            CharacterData captured = ch;
            btn.onClick.AddListener(() => OnClickCharacterButton(captured));
        }
    }

    public void OnClickCharacterButton(CharacterData ch)
    {
        currentSelectedCandidate = ch;
        UpdateDetailPanel(ch);
    }

    // ================================
    // SELECT 버튼 → 팀 슬롯에 추가
    // ================================
    public void OnClickAddToTeam()
    {
        if (currentSelectedCandidate == null)
        {
            Debug.LogWarning("[PickUI] 선택된 캐릭터 없음");
            return;
        }

        CharacterData ch = currentSelectedCandidate;

        // 이미 선택된 경우 → 제거
        for (int i = 0; i < 3; i++)
        {
            if (selectedSlots[i] == ch)
            {
                selectedSlots[i] = null;
                selectedStrategies[i] = Strategy.Default;

                if (buttonImgDict.TryGetValue(ch, out var img))
                    img.color = Color.white;

                RefreshSlotsUI();
                RefreshStrategyUI();
                return;
            }
        }

        // 빈 슬롯에 추가
        for (int i = 0; i < 3; i++)
        {
            if (selectedSlots[i] == null)
            {
                selectedSlots[i] = ch;
                selectedStrategies[i] = Strategy.Default;

                if (buttonImgDict.TryGetValue(ch, out var img))
                    img.color = Color.gray;

                RefreshSlotsUI();
                RefreshStrategyUI();
                return;
            }
        }

        Debug.Log("모든 슬롯이 가득 찼습니다.");
    }

    // ================================
    // 슬롯 UI 갱신
    // ================================
    private void RefreshSlotsUI()
    {
        for (int i = 0; i < 3; i++)
        {
            CharacterData ch = selectedSlots[i];
            Image img = slotPortraits[i];

            if (ch != null)
            {
                img.enabled = true;
                img.sprite = ch.portrait;
                img.color = Color.white;
                slotNames[i].text = ch.characterName;
            }
            else
            {
                img.enabled = true;
                img.sprite = null;
                img.color = new Color(1, 1, 1, 0.2f);
                slotNames[i].text = "Unknown";
            }
        }

        // 버튼 색상 갱신
        foreach (var kvp in buttonImgDict)
        {
            kvp.Value.color = IsPicked(kvp.Key) ? Color.gray : Color.white;
        }
    }

    private bool IsPicked(CharacterData ch)
    {
        for (int i = 0; i < 3; i++)
            if (selectedSlots[i] == ch) return true;
        return false;
    }

    // ================================
    // 전략 드롭다운 UI 갱신
    // ================================
    private void RefreshStrategyUI()
    {
        for (int i = 0; i < 3; i++)
        {
            TMP_Dropdown dd = slotStrategyDropdowns[i];
            if (dd == null) continue;

            bool isFilled = selectedSlots[i] != null;
            dd.interactable = isFilled;

            dd.value = (int)selectedStrategies[i];
        }
    }

    // ================================
    // Detail 패널
    // ================================
    private void ClearDetailPanel()
    {
        detailPortrait.enabled = false;
        detailPortrait.sprite = null;
        detailName.text = "";

        hpText.text = "Hp:";
        atkText.text = "Atk:";
        defText.text = "Def:";
        hitText.text = "Hit:";
        evaText.text = "Eva:";
        spdText.text = "Spd:";
        movText.text = "Mov:";
        rngText.text = "Rng:";
    }

    private void UpdateDetailPanel(CharacterData ch)
    {
        detailPortrait.enabled = true;
        detailPortrait.sprite = ch.portrait;
        detailName.text = ch.characterName;

        FinalStats stats = StatBuilder.Build(ch);

        hpText.text = $"Hp:  {stats.maxHP}";
        atkText.text = $"Atk: {stats.attack}";
        defText.text = $"Def: {stats.defense}";       
        movText.text = $"Mov: {stats.moveSpeed}";
        rngText.text = $"Rng: {stats.attackRange}";
    }

    // ================================
    // 스테이지 적 표시
    // ================================
    private void RefreshEnemyUI()
    {
        if (stageData == null) return;

        CharacterData[] enemies = stageData.enemyCharacters;

        for (int i = 0; i < enemyPortraits.Length; i++)
        {
            CharacterData ch = (i < enemies.Length) ? enemies[i] : null;

            enemyPortraits[i].sprite = ch != null ? ch.portrait : null;
            enemyNames[i].text = ch != null ? ch.characterName : "Unknown";
        }
    }

    // ================================
    // READY → 데이터 확정
    // ================================
    public void OnClickReady()
    {
        // 1) 내 팀 3명 다 채웠는지 확인
        for (int i = 0; i < selectedSlots.Length; i++)
        {
            if (selectedSlots[i] == null)
            {
                Debug.LogWarning("캐릭터 3명을 모두 선택해야 합니다.");
                return;
            }
        }

        // ───── 내 팀 확정 ─────
        CharacterData[] playerTeam = (CharacterData[])selectedSlots.Clone();
        BattlePickContext.playerCharacters = playerTeam;
        BattlePickContext.playerStrategies = (Strategy[])selectedStrategies.Clone();

        // ───── 남은 캐릭 후보 풀 (내가 고른 3명 제외) ─────
        List<CharacterData> candidateList = new List<CharacterData>();

        if (ownedCharacters != null)
        {
            foreach (var ch in ownedCharacters)
            {
                if (ch == null) continue;

                bool isPicked = false;
                for (int i = 0; i < selectedSlots.Length; i++)
                {
                    if (selectedSlots[i] == ch)
                    {
                        isPicked = true;
                        break;
                    }
                }

                if (!isPicked)
                    candidateList.Add(ch);
            }
        }

        // ───── 적 팀 랜덤 구성 ─────
        CharacterData[] enemyTeam = new CharacterData[3];

        if (candidateList.Count >= 3)
        {
            for (int i = 0; i < enemyTeam.Length; i++)
            {
                int idx = Random.Range(0, candidateList.Count);
                enemyTeam[i] = candidateList[idx];
                candidateList.RemoveAt(idx);  // 중복 방지
            }
        }
        else
        {
            // 후보가 3명보다 적으면 전체 ownedCharacters에서 랜덤 뽑기 (중복 허용)
            Debug.LogWarning($"적 팀 후보 부족({candidateList.Count}) → ownedCharacters 전체에서 랜덤 선택");

            if (ownedCharacters == null || ownedCharacters.Length == 0)
            {
                Debug.LogError("ownedCharacters가 비어있어 적 팀을 구성할 수 없습니다.");
                return;
            }

            for (int i = 0; i < enemyTeam.Length; i++)
            {
                int idx = Random.Range(0, ownedCharacters.Length);
                enemyTeam[i] = ownedCharacters[idx];
            }
        }

        // BattlePickContext에 저장
        BattlePickContext.enemyCharacters = enemyTeam;

        // 오른쪽 Stage Enemy UI에 바로 표시
        ShowEnemyTeam(enemyTeam);

        isReadyToStart = true;
        Debug.Log("[PickUI] 적 팀 랜덤 확정 완료. 이제 전투 시작 버튼으로 넘어갈 수 있음.");
    }

    private void ShowEnemyTeam(CharacterData[] enemies)
    {
        if (enemyPortraits == null || enemyNames == null) return;

        for (int i = 0; i < enemyPortraits.Length; i++)
        {
            CharacterData ch = (enemies != null && i < enemies.Length) ? enemies[i] : null;

            if (enemyPortraits[i] != null)
            {
                if (ch != null && ch.portrait != null)
                {
                    enemyPortraits[i].enabled = true;
                    enemyPortraits[i].sprite = ch.portrait;
                    enemyPortraits[i].color = Color.white;
                }
                else
                {
                    enemyPortraits[i].enabled = true;
                    enemyPortraits[i].sprite = null;
                    enemyPortraits[i].color = new Color(1, 1, 1, 0.2f);
                }
            }

            if (enemyNames != null && i < enemyNames.Length && enemyNames[i] != null)
            {
                enemyNames[i].text = ch != null ? ch.characterName : "Unknown";
            }
        }
    }

    public void OnClickStartBattle()
    {
        if (!isReadyToStart)
        {
            Debug.LogWarning("먼저 준비완료를 눌러주세요.");
            return;
        }

        SceneManager.LoadScene(battleSceneName);
    }

    public void OnClick_Return()
    {
        SceneManager.LoadScene("LobbyScene");
    }
}
