using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenuManager : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_Text HighScoreText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHighScores();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        DataManager.Instance.playerName = nameField.text;

        SceneManager.LoadScene("main");
    }

    public void UpdateHighScores()
    {
        string leaderboardText = "";

        string[] places = { "1st", "2nd", "3rd", "4th", "5th" };

        for (int i = 0; i < 5; i++)
        {
            leaderboardText += places[i];

            if (i < DataManager.Instance.highScores.Count)
            {
                leaderboardText += $"  {DataManager.Instance.highScores[i].playerName}  {DataManager.Instance.highScores[i].score}";
            }
            leaderboardText += "\n";
        }
        HighScoreText.text = leaderboardText;
    }
    
}
