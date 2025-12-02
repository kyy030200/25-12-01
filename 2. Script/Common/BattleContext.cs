using GameBattleDefine;
using UnityEngine;
using UnityEngine.UI;

public class BattleContext : MonoBehaviour
{
    public static BattleContext _instance { get; private set; }
   
    public CharacterData[] selectedPlayerCharacters = new CharacterData[3];
    public CharacterData[] selectedEnemyCharacters = new CharacterData[3];

    // ?? 추가: 슬롯별 전략
    public Strategy[] selectedPlayerStrategies = new Strategy[3];


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetPlayerSelection(CharacterData[] chars)
    {
        for (int i = 0; i < selectedPlayerCharacters.Length; i++)
            selectedPlayerCharacters[i] = (i < chars.Length) ? chars[i] : null;
    }

    public void SetEnemySelection(CharacterData[] chars)
    {
        for (int i = 0; i < selectedEnemyCharacters.Length; i++)
            selectedEnemyCharacters[i] = (i < chars.Length) ? chars[i] : null;
    }

    // ?? 전략 설정 함수
    public void SetPlayerStrategies(Strategy[] strategies)
    {
        for (int i = 0; i < selectedPlayerStrategies.Length; i++)
            selectedPlayerStrategies[i] = (i < strategies.Length) ? strategies[i] : Strategy.Default;
    }

    public bool HasValidSelection()
    {
        int cnt = 0;
        foreach (var c in selectedPlayerCharacters)
        {
            if (c != null) cnt++;
        }
        return cnt > 0;
    }
}
