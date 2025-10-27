using System.IO;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class UserData : MonoBehaviour
{
    public static UserData Instance;
    public string playerName;
    public int highScore;
    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadHighScore();
        DontDestroyOnLoad(gameObject);
    }

    [System.Serializable]
    public class ScoreData
    {
        public int highScore;
        public string playerName;
    }

    public void SaveHighScore(int newScore)
    {
        if (newScore <= highScore)
        {
            return;
        }

        ScoreData data = new ScoreData();
        highScore = newScore;
        data.highScore = highScore;
        data.playerName = playerName;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/userdata.json", json);
    }
    
    public void LoadHighScore()
    {
        string path = Application.persistentDataPath + "/userdata.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            ScoreData data = JsonUtility.FromJson<ScoreData>(json);

            highScore = data.highScore;
            playerName = data.playerName;
        }
    }
}
