using System;
using TMPro;
using UnityEngine;
using User.ScoreData;

public class GenerateScoreList : MonoBehaviour
{
    ScoreData[] scoreArray;
    public GameObject nameList;
    public GameObject scoreList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreArray = UserData.Instance.dataList.ToArray();
        ScoreData scoreData;

        nameList.GetComponent<TMP_Text>().text = "Player\n";
        scoreList.GetComponent<TMP_Text>().text = "Score\n";
        for (int i = 0; i < Math.Min(scoreArray.Length, 5); i++)
        {
            scoreData = scoreArray[i];
            nameList.GetComponent<TMP_Text>().text += $"{i + 1}. "
                                                + scoreData.playerName
                                                + "\n";
            scoreList.GetComponent<TMP_Text>().text += scoreData.highScore + "\n";
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
