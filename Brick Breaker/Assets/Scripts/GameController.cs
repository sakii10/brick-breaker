using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameController : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI blockText;
    
    public static int levelNum = 1;

    public TextMeshProUGUI endText;
    public float restartTimer = 5;
    
    public GameObject ball;    

    void Update()
    {
        if (transform.childCount == 0)
        {
            if (SceneManager.GetActiveScene().name == "Level1")
            {
                levelNum++;
                SceneManager.LoadScene("Level2");
            }
            if (SceneManager.GetActiveScene().name == "Level2")
            {
                levelNum++;
                SceneManager.LoadScene("Level3");
            }
            if (SceneManager.GetActiveScene().name == "Level3")
            {
                if (restartTimer > 0)
                {
                    endText.gameObject.SetActive(true);
                    Destroy(ball.gameObject);
                    restartTimer -= Time.deltaTime;
                    endText.text = "Congratulation! You completed the game! Restart in: " + Mathf.Round(restartTimer);
                }
                else if (restartTimer < 0)
                {
                    endText.gameObject.SetActive(false);
                    levelNum = 1;
                    SceneManager.LoadScene("Level1");
                }
            }
        }
        levelText.text = "Level: " + levelNum;
        blockText.text = "Blocks Left: " + transform.childCount;
    }
}