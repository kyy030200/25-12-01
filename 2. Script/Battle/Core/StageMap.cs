using UnityEngine;

public class StageMap : MonoBehaviour
{
    public static StageMap _instance;

    [Header("전투 가능한 영역(월드 좌표)")]
    public float minX = -4.7f;
    public float maxX = 4.7f;
    public float minY = -2f;
    public float maxY = 2f;

    private void Awake()
    {
        _instance = this;
    }

    public Vector2 ClampPosition(Vector2 pos)
    {
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        return pos;
    }
}
