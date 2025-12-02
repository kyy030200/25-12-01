using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LobbyManager : MonoBehaviour
{
    [System.Serializable]
    public class LobbyCharacterInfo
    {
        public string name;
        public Sprite sprite;

        [TextArea(2, 5)]
        public string[] lines;   // 고유 대사들
    }

    [Header("전투 씬 이름")]
    [SerializeField] private string battleSceneName = "BattleScene";

    [Header("캐릭터 데이터")]
    [SerializeField] private LobbyCharacterInfo[] characters;

    [Header("로비 표시용 UI")]
    [SerializeField] private Image lobbyCharacterImage;
    [SerializeField] private TextMeshProUGUI lobbyCharText;
    [SerializeField] private TextMeshProUGUI dialogueText;   // 대사 출력 Text

    [Header("패널 & 버튼")]
    [SerializeField] private GameObject charListPanel;
    [SerializeField] private Button battleButton;
    [SerializeField] private Button changeCharButton;

    private int currentIndex = 0;

    private void Start()
    {
        if (characters != null && characters.Length > 0)
        {
            currentIndex = 0;
            ApplyCharacter();
        }

        if (charListPanel != null)
            charListPanel.SetActive(false);

        if (battleButton != null) battleButton.interactable = true;
        if (changeCharButton != null) changeCharButton.interactable = true;

        // 처음에는 대사 비워두기
        if (dialogueText != null)
            dialogueText.text = "";
    }

    // Change Char 버튼
    public void OnClick_OpenCharList()
    {
        if (charListPanel != null)
            charListPanel.SetActive(true);
    }

    // CharList에서 캐릭 선택
    public void OnClick_SelectCharacter(int index)
    {
        if (characters == null || characters.Length == 0) return;
        if (index < 0 || index >= characters.Length) return;

        currentIndex = index;
        ApplyCharacter();

        if (charListPanel != null)
            charListPanel.SetActive(false);
    }

    // 로비 캐릭터 이미지 클릭 시 대사 출력
    public void OnClick_LobbyCharacter()
    {
        if (dialogueText == null) return;
        if (characters == null || characters.Length == 0) return;

        var info = characters[currentIndex];
        if (info.lines == null || info.lines.Length == 0) return;

        // 랜덤 한 줄 선택
        int rand = Random.Range(0, info.lines.Length);
        dialogueText.text = info.lines[rand];
    }

    public void OnClick_Battle()
    {
        SceneManager.LoadScene(battleSceneName);
    }

    private void ApplyCharacter()
    {
        var info = characters[currentIndex];

        if (lobbyCharacterImage != null)
            lobbyCharacterImage.sprite = info.sprite;

        if (lobbyCharText != null)
            lobbyCharText.text = $"LobbiChar: {info.name}";

        // 캐릭터 바꿀 때 대사는 지우거나 기본 문구로
        if (dialogueText != null)
            dialogueText.text = "";
    }
}
