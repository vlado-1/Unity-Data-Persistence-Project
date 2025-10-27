using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour
{   
    public void Start()
    {
        TMP_InputField inputName = GameObject.Find("InputName").GetComponent<TMP_InputField>();
        inputName.text = UserData.Instance.playerName;
    }
    public void StartGame()
    {
        
        SceneManager.LoadScene(1);
    }
    
}
