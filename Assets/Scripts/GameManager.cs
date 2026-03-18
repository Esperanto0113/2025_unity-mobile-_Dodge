using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject record, Restart, Quit;
    public TextMeshProUGUI RecordText;
    public TextMeshProUGUI TimeText;

    float survivalTime;
    bool isGameOver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isGameOver = false;
        survivalTime = 0f;
        Restart.SetActive(false);
        Quit.SetActive(false);
        record.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGameOver)
        {
            survivalTime += Time.deltaTime;
            TimeText.text = "Time: " + (int)survivalTime;
        }
        else
        {
            Restart.SetActive(true);
            Quit.SetActive(true);
            record.SetActive(true);
        }
    }

    public void EndGame()
    {
        isGameOver = true;

        float besttime = PlayerPrefs.GetFloat("BestTime", 0f);
        if (survivalTime > besttime)
        {
            besttime = survivalTime;
            PlayerPrefs.SetFloat("BestTime", besttime);
        }
        RecordText.text = "Best Time : " + (int)besttime;

    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene@");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
