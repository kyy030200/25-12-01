using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public TextMeshProUGUI text;          // TMP 컴포넌트
    public float lifetime = 0.8f;     // 전체 지속 시간
    public float moveSpeed = 1.5f;    // 위로 올라가는 속도
    public float fadeStart = 0.4f;    // 이 시간부터 서서히 사라짐

    private float timer = 0f;
    private Color startColor;

    private void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<TextMeshProUGUI>();

        if (text != null)
            startColor = text.color;
    }

    public void Setup(string message, Color color)
    {
        if (text == null)
            text = GetComponentInChildren<TextMeshProUGUI>();

        text.text = message;
        startColor = color;
        text.color = color;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // 위로 이동
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        // 페이드 아웃
        if (timer > fadeStart && text != null)
        {
            float t = (timer - fadeStart) / (lifetime - fadeStart);
            float alpha = Mathf.Lerp(1f, 0f, t);
            Color c = startColor;
            c.a = alpha;
            text.color = c;
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
