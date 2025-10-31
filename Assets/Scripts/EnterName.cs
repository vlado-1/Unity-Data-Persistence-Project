using UnityEngine;
using User.ScoreData;

public class EnterName : MonoBehaviour
{
    public void SetPlayerName(string name)
    {
        if (!name.Equals(UserData.Instance.data.playerName))
        {
            UserData.Instance.data = new ScoreData();
            UserData.Instance.data.playerName = name;
        }

        UserData.Instance.data.playerName = name;
    }
}
