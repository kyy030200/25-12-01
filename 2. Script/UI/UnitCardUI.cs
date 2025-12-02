using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnitCardUI : MonoBehaviour
{
    [Header("이 카드가 표시할 캐릭터")]
    public BattleCharacter target;

    [Header("UI 레퍼런스")]
    public Image charImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI atkText;   // "ATK xx"
    public TextMeshProUGUI defText;
    public Slider hpSlider;            // 초록바
    public Slider spSlider;            // 파란바 (없으면 비워둬도 됨)

    private Color aliveColor = Color.white;
    private Color deadColor = Color.gray;

    private bool isBound = false;

    /// <summary>
    /// 이 카드가 어느 BattleCharacter를 보여줄지 지정
    /// </summary>
    public void Bind(BattleCharacter bc)
    {
        // 기존 타겟이 있다면 이벤트 해제
        if (isBound && target != null)
        {
            target.OnHpChanged -= OnHpChanged;
            target.OnSpChanged -= OnSpChanged;
            target.OnDeath -= OnDeathHandler;
        }

        target = bc;
        isBound = false;

        if (target == null)
        {
            // 빈 슬롯 처리
            if (charImage) charImage.sprite = null;
            if (nameText) nameText.text = "-";
            if (atkText) atkText.text = "";
            if (defText) defText.text = "";
            if (hpSlider) { hpSlider.maxValue = 1; hpSlider.value = 0; }
            if (spSlider) { spSlider.maxValue = 1; spSlider.value = 0; }
            return;
        }

        if (charImage)
        {
            if (target.data != null && target.data.portrait != null)
            {
                charImage.sprite = target.data.portrait;
                charImage.enabled = true;
            }
            else
            {
                // 초상화 없으면 감추거나 기본 이미지 사용
                charImage.sprite = null;
                charImage.enabled = false;
            }
        }

        // ---------------- 이름 표시 ----------------
        if (nameText)
        {
            string displayName = null;

            // CharacterData 안의 실제 필드에 맞춰서 수정할 것!
            // 여기서는 characterName을 쓰는 걸로 가정
            if (target.data != null && !string.IsNullOrEmpty(target.data.characterName))
            {
                displayName = target.data.characterName;
            }
            else
            {
                // ScriptableObject 기본 name
                displayName = target.data != null ? target.data.name : target.name;
            }

            nameText.text = displayName;
        }

        // ---------------- ATK / DEF 표시 ----------------
        if (atkText)
        {
            // FinalStats 필드명에 맞게 defence/defense 확인해서 맞춰 넣기
            atkText.text = $"ATK {target.stats.attack}";
        }
        if (defText)
            defText.text = $"DEF {target.stats.defense}";

        // ---------------- HP / SP 초기값 ----------------
        if (hpSlider)
        {
            hpSlider.maxValue = target.stats.maxHP;
            hpSlider.value = target.currentHP;
        }

        if (spSlider)
        {
            spSlider.maxValue = target.maxSP;
            spSlider.value = target.currentSP;
        }

        // ---------------- 이벤트 구독 ----------------
        target.OnHpChanged += OnHpChanged;
        target.OnSpChanged += OnSpChanged;
        target.OnDeath += OnDeathHandler;
        isBound = true;
    }

    private void OnDestroy()
    {
        if (isBound && target != null)
        {
            target.OnHpChanged -= OnHpChanged;
            target.OnSpChanged -= OnSpChanged;
            target.OnDeath -= OnDeathHandler;
        }
    }

    private void OnHpChanged(int current, int max)
    {
        if (!hpSlider) return;
        hpSlider.maxValue = max;
        hpSlider.value = current;

        if (current <= 0)
            charImage.color = deadColor;
        else
            charImage.color = aliveColor;
    }

    private void OnSpChanged(float current, float max)
    {
        if (!spSlider) return;
        spSlider.maxValue = max;
        spSlider.value = current;
    }
    private void OnDeathHandler(BattleCharacter bc)
    {
        // 죽었을 때 초상화/이름 회색 처리
        if (charImage)
            charImage.color = deadColor;

        if (nameText)
            nameText.color = Color.red;
    }
}
