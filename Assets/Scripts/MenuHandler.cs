using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuHandler : MonoBehaviour
{   
    public void Start()
    {
        if (GameObject.Find("InputName"))
        {
            TMP_InputField inputName = GameObject.Find("InputName").GetComponent<TMP_InputField>();
            inputName.text = UserData.Instance.data.playerName;
        }
    }
    public void StartGame()
    {
        
        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }
    
    public void ViewHighScores()
    {
        SceneManager.LoadScene(2);
    }
}
