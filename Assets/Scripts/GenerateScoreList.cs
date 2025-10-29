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
        int position = 0;
        string gap = "";
        scoreList = UserData.Instance.dataList.ToArray();

        list.GetComponent<TMP_Text>().text = "Player \t Score\n";
        foreach (ScoreData scoreData in scoreList)
        {
            if (position > 5)
            {
                break;
            }
            gap = "";
            for (int i = 0; i < 20 - scoreData.playerName.Length; i++)
            {
                gap += " ";
            }
            position += 1;
            list.GetComponent<TMP_Text>().text += $"{position}. " 
                                                + scoreData.playerName 
                                                + gap 
                                                + scoreData.highScore 
                                                + "\n";
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
