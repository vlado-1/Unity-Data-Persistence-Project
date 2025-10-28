using UnityEngine;

public class EnterName : MonoBehaviour
{
    public void SetPlayerName(string name)
    {
        if (!name.Equals(UserData.Instance.data.playerName))
        {
            UserData.Instance.data.highScore = 0;
        }
        
        UserData.Instance.data.playerName = name;
    }
}
