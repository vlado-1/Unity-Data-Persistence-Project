using System.IO;
using UnityEngine;
using User.ScoreData;
using System.Collections.Generic;
using System.Collections;

public class UserData : MonoBehaviour
{
    public static UserData Instance;
    public ScoreData data;
    public List<ScoreData> dataList = new List<ScoreData>();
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
        ScoreDataList scoreDataList;

        if (newScore <= data.highScore)
        {
            return;
        }

        data.highScore = newScore;
        dataList.Add(data);
        dataList.Sort(CompareScores);
        scoreDataList = new ScoreDataList();
        scoreDataList.scoreDataArray = dataList.ToArray();

        string json = JsonUtility.ToJson(scoreDataList);
        File.WriteAllText(Application.persistentDataPath + "/userdata.json", json);
    }

    public void LoadHighScore()
    {
        ScoreDataList scoreDataList;
        string path = Application.persistentDataPath + "/userdata.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            scoreDataList = JsonUtility.FromJson<ScoreDataList>(json);
            dataList = new List<ScoreData>(scoreDataList.scoreDataArray);
            // Sort list so first score is highest
            dataList.Sort(CompareScores);

            if (dataList.Count > 0)
            {
                data = dataList[0];
            }
        }
        else
        {
            dataList = new List<ScoreData>();
            data = new ScoreData();
        }
    }

    private static int CompareScores(ScoreData a, ScoreData b)
    {
        return b.highScore.CompareTo(a.highScore);
    }
}
