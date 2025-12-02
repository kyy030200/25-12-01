using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance { get; private set; }

    public Canvas canvas;           // BattleWnd 또는 FloatingCanvas 드래그
    public FloatingText prefab;     // FloatingText 프리팹 드래그

    private Camera mainCam;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        mainCam = Camera.main;
    }

    public void ShowDamage(int amount, Vector3 worldPos, bool isCritical = false)
    {
        if (canvas == null || prefab == null || mainCam == null) return;

        // 월드 → 스크린 좌표로 변환
        Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);

        // 반드시 캔버스 자식으로 생성
        FloatingText ft = Instantiate(prefab, canvas.transform);
        ft.transform.position = screenPos;

        Color color = isCritical ? Color.yellow : Color.white;
        ft.Setup(amount.ToString(), color);
    }

    public void ShowHeal(int amount, Vector3 worldPos)
    {
        if (canvas == null || prefab == null || mainCam == null) return;

        Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);

        FloatingText ft = Instantiate(prefab, canvas.transform);
        ft.transform.position = screenPos;

        Color color = Color.green;
        ft.Setup("+" + amount.ToString(), color);
    }
}
