using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TitleScreenController : MonoBehaviour
{
    [Header("이동할 로비 씬 이름")]
    [SerializeField] private string lobbySceneName = "LobbyScene";

    [Header("페이드용 캔버스 그룹 (선택)")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;  // 검은 이미지 + CanvasGroup
    [SerializeField] private float fadeDuration = 0.7f;

    [Header("Game Start 텍스트 (선택)")]
    [SerializeField] private TextMeshProUGUI startText;
    [SerializeField] private float pulseSpeed = 2f;   // 깜빡이는 속도

    private bool isStarting = false;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 페이드 캔버스가 있다면 처음에는 투명
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
        }

        // Game Start 텍스트 깜빡이기
        if (startText != null)
        {
            StartCoroutine(Co_PulseStartText());
        }
    }

    private void Update()
    {
        if (isStarting) return;

        // 아무 키나 혹은 마우스 클릭으로 시작
        if (Input.anyKeyDown)
        {
            StartGame();
        }
    }

    // 버튼에 연결할 함수
    public void OnClick_StartButton()
    {
        StartGame();
    }

    private void StartGame()
    {
        if (isStarting) return;
        isStarting = true;
        StartCoroutine(Co_FadeAndLoad());
    }

    private IEnumerator Co_FadeAndLoad()
    {
        // 페이드 아웃
        if (fadeCanvasGroup != null && fadeDuration > 0f)
        {
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                float a = Mathf.Clamp01(t / fadeDuration);
                fadeCanvasGroup.alpha = a;
                yield return null;
            }
        }

        SceneManager.LoadScene(lobbySceneName);
    }

    private IEnumerator Co_PulseStartText()
    {
        // 알파를 0.5 ↔ 1.0 사이로 반복
        float baseAlpha = startText.color.a;
        while (!isStarting)
        {
            float a = 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed);
            var c = startText.color;
            c.a = baseAlpha * a;
            startText.color = c;
            yield return null;
        }
    }
}
