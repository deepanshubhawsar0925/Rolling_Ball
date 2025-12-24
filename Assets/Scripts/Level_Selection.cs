using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level_Selection : MonoBehaviour
{
    public int levelNo;


    private void Start()
    {
        if(levelNo <= PlayerPrefs.GetInt("Unlocked_Level", 1))
        {
            gameObject.GetComponent<Button>().interactable = true;
        }
        else
        {
            gameObject.GetComponent<Button>().interactable = false;
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }
    public void LoadLevel()
    {
        SceneManager.LoadScene(levelNo);
    }
}
