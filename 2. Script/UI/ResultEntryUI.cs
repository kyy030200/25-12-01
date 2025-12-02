using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultEntryUI : MonoBehaviour
{
    [Header("UI 레퍼런스")]
    public Image portraitImage;          // 슬롯 왼쪽 흰 박스 (초상화)
    public TextMeshProUGUI nameText;     // Name
    public TextMeshProUGUI statLabelText; // "K / 딜 / 힐"
    public TextMeshProUGUI statValueText; // "1 / 12345 / 6789" 같은 값

    [Header("상태 표시용")]
    public Image backgroundImage;        // 슬롯 전체 배경(있으면 사망/생존 색 바꾸기용)

    // 내부 원본 색 저장
    private Color _aliveNameColor;
    private Color _aliveBgColor;
    private bool _cachedColors = false;

    private void CacheColors()
    {
        if (_cachedColors) return;
        _cachedColors = true;

        if (nameText != null)
            _aliveNameColor = nameText.color;

        if (backgroundImage != null)
            _aliveBgColor = backgroundImage.color;
    }

    /// <summary>
    /// CharacterResult 데이터를 UI 슬롯에 채운다.
    /// </summary>
    public void Set(CharacterResult r)
    {
        CacheColors();

        // 이름
        if (nameText != null)
            nameText.text = r.name;

        // 초상화
        if (portraitImage != null)
        {
            portraitImage.sprite = r.portrait;
            portraitImage.enabled = (r.portrait != null);
        }

        // 라벨 고정 텍스트
        if (statLabelText != null)
            statLabelText.text = "K / 딜 / 힐";

        // 여기 핵심: 킬 / 딜 / 힐 표시
        if (statValueText != null)
            statValueText.text = $"{r.kill} / {r.totalDamage} / {r.totalHeal}";

        // 죽었으면 회색 처리
        bool dead = !r.isAlive;

        if (nameText != null)
            nameText.color = dead ? new Color(0.6f, 0.6f, 0.6f, 1f) : _aliveNameColor;

        if (backgroundImage != null)
        {
            if (dead)
                backgroundImage.color = new Color(_aliveBgColor.r, _aliveBgColor.g, _aliveBgColor.b, 0.5f);
            else
                backgroundImage.color = _aliveBgColor;
        }
    }

    /// <summary>
    /// 해당 슬롯을 숨길 때 사용 (캐릭터 수 < 3인 경우)
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }
}
