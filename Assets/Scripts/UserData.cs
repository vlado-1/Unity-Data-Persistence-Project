using UnityEngine;

public class UserData : MonoBehaviour
{
    public static UserData Instance;
    public string playerName;

    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
