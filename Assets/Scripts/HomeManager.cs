using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class HomeManager : MonoBehaviour
{
    public TMP_Text coinText;


    private void Start()
    {
        coinText.text = PlayerPrefs.GetInt("Saved_Coins").ToString();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Quit();
        }
    }
    public void Play()
    {
        int unlockedLevel = PlayerPrefs.GetInt("Unlocked_Level",1);
        SceneManager.LoadScene(unlockedLevel);
    }
    public void Level()
    {
        SceneManager.LoadScene("Level_Selection");
    }
    public void Restart()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
    }
    public void Quit()
    {
      Application.Quit();
    }
}
