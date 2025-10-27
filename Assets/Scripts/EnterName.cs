using UnityEngine;

public class EnterName : MonoBehaviour
{
    public void SetPlayerName(string name)
    {
        if (!name.Equals(UserData.Instance.playerName))
        {
            UserData.Instance.highScore = 0;
        }
        
        UserData.Instance.playerName = name;
    }
}
