using UnityEngine;
using UnityEngine.UI;

public class CharSelectButton : MonoBehaviour
{
    [SerializeField] private int charIndex;          // 이 버튼이 대표하는 캐릭터 번호
    [SerializeField] private LobbyManager lobbyManager;

    // 버튼의 OnClick 이벤트에 이 함수 연결
    public void OnClick_Select()
    {
        if (lobbyManager != null)
        {
            lobbyManager.OnClick_SelectCharacter(charIndex);
        }
    }
}
