using System.Collections;
using UnityEngine;

public class BattleCameraController : MonoBehaviour
{
    public static BattleCameraController Instance { get; private set; }

    public Camera cam;

    [Header("기본 카메라 세팅")]
    public float normalSize = 5f;          // 평상시 사이즈
    public float zoomSize = 3f;            // 막타 연출용 줌 크기
    public float moveDuration = 1f;     // 줌인/이동에 걸리는 시간
    public float zoomDuration = 1f;

    private Vector3 _defaultPosition;
    private bool _isZooming = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (cam == null)
            cam = GetComponent<Camera>();

        if (cam == null)
            cam = Camera.main;

        _defaultPosition = transform.position;
        if (cam != null)
            normalSize = cam.orthographicSize;
    }

    /// <summary>
    /// 막타 연출용: 타겟 위치로 카메라 이동 + 줌인
    /// </summary>
    public void FocusOnTarget(Transform target)
    {
        if (cam == null || target == null) return;
        if (!_isZooming)
            StartCoroutine(FocusRoutine(target));
    }

    /// <summary>
    /// 막타 연출 후 원래 위치/사이즈로 돌아갈 때 사용 (필요하면 사용)
    /// </summary>
    public void ResetToDefault()
    {
        if (cam == null) return;
        StartCoroutine(ResetRoutine());
    }

    private IEnumerator FocusRoutine(Transform target)
    {
        _isZooming = true;

        Vector3 startPos = transform.position;
        Vector3 targetPos = new Vector3(target.position.x, target.position.y, startPos.z);

        float startSize = cam.orthographicSize;

        float t = 0f;
        float duration = Mathf.Max(moveDuration, zoomDuration);

        // 슬로우 모션과 상관없이 부드럽게 움직이도록 unscaledDeltaTime 사용
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float lerp = t / duration;

            transform.position = Vector3.Lerp(startPos, targetPos, lerp);
            cam.orthographicSize = Mathf.Lerp(startSize, zoomSize, lerp);

            yield return null;
        }

        transform.position = targetPos;
        cam.orthographicSize = zoomSize;

        _isZooming = false;
    }

    private IEnumerator ResetRoutine()
    {
        Vector3 startPos = transform.position;
        float startSize = cam.orthographicSize;

        float t = 0f;
        float duration = Mathf.Max(moveDuration, zoomDuration);

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float lerp = t / duration;

            transform.position = Vector3.Lerp(startPos, _defaultPosition, lerp);
            cam.orthographicSize = Mathf.Lerp(startSize, normalSize, lerp);

            yield return null;
        }

        transform.position = _defaultPosition;
        cam.orthographicSize = normalSize;
    }
}
