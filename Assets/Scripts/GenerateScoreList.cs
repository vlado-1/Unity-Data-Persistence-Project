using TMPro;
using UnityEngine;
using UnityEngine.UI;
using User.ScoreData;

public class GenerateScoreList : MonoBehaviour
{
    ScoreData[] scoreList;
    public GameObject list;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string gap = "";
        scoreList = new ScoreData[1];
        scoreList[0] = UserData.Instance.data;

        list.GetComponent<TMP_Text>().text = "Player \t Score\n";
        foreach (ScoreData scoreData in scoreList)
        {
            for (int i = 0; i < 20 - scoreData.playerName.Length; i++)
            {
                gap += " ";
            }
            
            list.GetComponent<TMP_Text>().text += scoreData.playerName + gap + scoreData.highScore + "\n";
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
