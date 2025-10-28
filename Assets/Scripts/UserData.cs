using System.IO;
using UnityEngine;
using User.ScoreData;

public class UserData : MonoBehaviour
{
    public static UserData Instance;
    public ScoreData data;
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
    public void SaveHighScore(int newScore)
    {
        if (newScore <= data.highScore)
        {
            return;
        }

        data.highScore = newScore;
        
        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/userdata.json", json);
    }
    
    public void LoadHighScore()
    {
        string path = Application.persistentDataPath + "/userdata.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<ScoreData>(json);
        }
        else
        {
            data = new ScoreData();
        }
    }
}
