using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class Level_Manager : MonoBehaviour
{
    public TMP_Text coinText;
    int coin;
    public TMP_Text levelNo;

    public Camera_Follow cameraFollow;
    public int nextSceneToLoad;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coin = 0;
        levelNo.text = "Level " + SceneManager.GetActiveScene().buildIndex;
        nextSceneToLoad = SceneManager.GetActiveScene().buildIndex + 1;
        
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }

    void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Water"))
        {
            cameraFollow.enabled = false;
            Invoke("Reload", .5f);
        }
        if(other.gameObject.CompareTag("FinishLine"))
        {
            
            if(nextSceneToLoad > PlayerPrefs.GetInt("Unlocked_Level"))
            {
                PlayerPrefs.SetInt("Unlocked_Level", nextSceneToLoad);
            }
            coin += PlayerPrefs.GetInt("Saved_Coins");
            PlayerPrefs.SetInt("Saved_Coins", coin);
            SceneManager.LoadScene(nextSceneToLoad);
        }
        if(other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            coin++;
            coinText.text = coin.ToString(); 
        }
    }
}
