using UnityEngine;

public class EnterName : MonoBehaviour
{
    public void SetPlayerName(string name)
    {
        UserData.Instance.playerName = name;
        Debug.Log(name);
    }
}
