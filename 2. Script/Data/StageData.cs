using UnityEngine;

[CreateAssetMenu(menuName = "Wishlist/StageData", fileName = "NewStageData")]
public class StageData : ScriptableObject
{
    public string stageName;

    [Tooltip("이 스테이지에서 등장할 적 캐릭터들 (최대 3명으로 사용)")]
    public CharacterData[] enemyCharacters;
}
